using System;
using System.Collections.Generic;
using System.Linq;
using ExileCore;
using Vector4N = System.Numerics.Vector4;

namespace EndgameBossMods;

/// <summary>
/// Settings window: pick an encounter, see everything the database knows about it (abilities, damage multipliers,
/// phases, hp triggers, monster ids), toggle Uber / per-encounter activation, force an encounter in the current area,
/// and see live data of the running fight.
/// </summary>
public partial class EndgameBossMods
{
    private int _viewIdx = -1;

    // Text that may contain '%' (hp thresholds, "50% less damage"...) must never go through printf-style ImGui.Text:
    // a stray "% x" reads garbage varargs and takes the whole HUD down. TextUnformatted is always safe.
    private static void T(string s) => ImGui.TextUnformatted(s ?? "");
    private static void TW(string s) { ImGui.PushTextWrapPos(0f); ImGui.TextUnformatted(s ?? ""); ImGui.PopTextWrapPos(); }
    private static void TC(Vector4N c, string s) { ImGui.PushStyleColor(ImGuiCol.Text, c); ImGui.TextUnformatted(s ?? ""); ImGui.PopStyleColor(); }
    private static void TD(string s) { ImGui.PushStyleColor(ImGuiCol.Text, new Vector4N(0.6f, 0.6f, 0.6f, 1f)); ImGui.TextUnformatted(s ?? ""); ImGui.PopStyleColor(); }
    private static void BT(string s) { ImGui.Bullet(); ImGui.SameLine(); ImGui.TextUnformatted(s ?? ""); }


    public override void DrawSettings()
    {
        base.DrawSettings();
        try { DrawEncounterGui(); }
        catch (Exception ex) { LogError($"[EndgameBossMods] settings GUI: {ex.Message}"); }
    }

    private void DrawEncounterGui()
    {   // default node-based settings (toggles, sliders, colours, hotkey)
        EnsureSettingNodes();
        MarkPreview();
        ImGui.Separator();
        if (ImGui.Button(_manualScan ? "STOP boss scan" : "START boss scan (any area)")) ToggleManualScan();
        ImGui.SameLine(); TD($"hotkey: {Settings.ScanKey.Value}");
        if (ImGui.Button(_testMode ? "STOP test indicators" : "START test indicators (fake fight, like /dbm test)")) ToggleTestMode();
        ImGui.SameLine(); TD($"hotkey: {Settings.TestKey.Value}");
        TD("Test mode shows title, ATTACK line, centre alert and looping timer bars so you can set BarsX/BarsY, BarWidth/BarHeight and HudX/HudY. The real HUD is hidden meanwhile.");
        ImGui.Separator();
        TC(new Vector4N(1f, 0.85f, 0.2f, 1f), "Encounters");

        var encs = _db.Encounters;
        if (encs.Count == 0) { TW("Data/bosses.json not loaded."); return; }

        if (_viewIdx < 0)
            _viewIdx = Math.Max(0, encs.FindIndex(e => e.Id == Settings.ViewedEncounterId.Value));
        if (_viewIdx >= encs.Count) _viewIdx = 0;

        var names = encs.Select(e => e.Name).ToArray();
        if (ImGui.Combo("Boss / encounter", ref _viewIdx, names, names.Length))
            Settings.ViewedEncounterId.Value = encs[_viewIdx].Id;
        var enc = encs[_viewIdx];

        // ---- Uber / activation ----
        var mode = Settings.UberMode.Value;
        var uberAuto = mode == 0; var uberOn = mode == 2;
        if (ImGui.RadioButton("Uber: auto", uberAuto)) Settings.UberMode.Value = 0;
        ImGui.SameLine();
        if (ImGui.RadioButton("Normal", mode == 1)) Settings.UberMode.Value = 1;
        ImGui.SameLine();
        if (ImGui.RadioButton("Uber", uberOn)) Settings.UberMode.Value = 2;
        ImGui.SameLine();
        TD("(applies to the active fight)");

        var disabled = Settings.DisabledEncounters.Value.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        var enabled = !disabled.Contains(enc.Id);
        if (ImGui.Checkbox($"Enable '{enc.Name}'", ref enabled))
        {
            if (enabled) disabled.Remove(enc.Id); else if (!disabled.Contains(enc.Id)) disabled.Add(enc.Id);
            Settings.DisabledEncounters.Value = string.Join(",", disabled);
        }

        var forced = Settings.ForceEncounterId.Value == enc.Id;
        if (ImGui.Checkbox("Force this encounter in ANY area (use if auto-detect fails)", ref forced))
            Settings.ForceEncounterId.Value = forced ? enc.Id : "";
        TD("Takes effect on the next area change.");

        // ---- what is drawn for THIS boss ----
        ImGui.Separator();
        TC(new Vector4N(1f, 0.85f, 0.2f, 1f), $"Display for '{enc.Name}'");
        void Opt2(string label, string token)
        {
            var on = Opt(enc.Id, token);
            if (ImGui.Checkbox(label + "##opt_" + token, ref on)) SetOpt(enc.Id, token, on);
        }
        Opt2("Timer bars", "bars"); ImGui.SameLine(); Opt2("Immune countdown", "immune"); ImGui.SameLine(); Opt2("HP trigger bars", "hp");
        Opt2("Centre alerts", "callouts"); ImGui.SameLine(); Opt2("Lines to boss", "lines"); ImGui.SameLine(); Opt2("Soak lines", "soak");
        Opt2("Danger circles", "danger"); ImGui.SameLine(); Opt2("Stage line", "stage"); ImGui.SameLine(); Opt2("Fight-start bar", "intro");
        if (enc.DangerPaths.Count > 0)
        {
            TD("Danger objects (each can be hidden separately):");
            foreach (var dp in enc.DangerPaths) { ImGui.Indent(); Opt2(dp, "dpath:" + dp); ImGui.Unindent(); }
        }
        TD("Per ability: tab 'Abilities' -> column Show.");

        ImGui.Separator();
        var live = _enc?.Id == enc.Id;
        T($"Status: {(live ? $"ACTIVE{(_uber ? " (UBER)" : " (normal)")}" : "inactive")}   current area: {_areaId} (lvl {_areaLevel})");
        if (_rec.IsOpen) TW($"Recording: {_rec.FilePath}  [{_rec.T:F0}s]");

        if (!ImGui.BeginTabBar("##encTabs")) return;

        if (ImGui.BeginTabItem("Overview"))
        {
            TW($"Arena: {enc.Arena}");
            TW($"Area ids: {string.Join(", ", enc.AreaIds)}");
            if (enc.UberAreaIds.Count > 0) TW($"Uber area ids: {string.Join(", ", enc.UberAreaIds)}");
            if (enc.UberAreaLevel.HasValue) TW($"Uber when area level >= {enc.UberAreaLevel}");
            ImGui.Separator();
            T("Phases");
            foreach (var ph in enc.Phases)
                BT($"{ph.Name}   [{ph.Enter} -> {ph.Exit}]");
            if (enc.HpTriggers.Count > 0)
            {
                ImGui.Separator();
                T("HP triggers");
                foreach (var tr in enc.HpTriggers)
                    BT($"@{(tr.UberHp.HasValue ? $"{tr.Hp:F0}% (uber {tr.UberHp:F0}%)" : $"{tr.Hp:F0}%")}  {tr.What}");
            }
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem($"Abilities ({enc.Skills.Count})"))
        {
            var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY;
            if (ImGui.BeginTable("##skills", 7, flags, new System.Numerics.Vector2(0, 420)))
            {
                ImGui.TableSetupColumn("Show"); ImGui.TableSetupColumn("Ability"); ImGui.TableSetupColumn("Kind"); ImGui.TableSetupColumn("Voice line");
                ImGui.TableSetupColumn("CD / cast (s)"); ImGui.TableSetupColumn("Measured"); ImGui.TableSetupColumn("What to do" + (_uber ? " (uber note)" : ""));
                ImGui.TableHeadersRow();
                foreach (var sk in enc.Skills)
                {
                    ImGui.TableNextRow();
                    ImGui.TableNextColumn();
                    { var on = Opt(enc.Id, "skill:" + sk.Key); if (ImGui.Checkbox("##show_" + sk.Key, ref on)) SetOpt(enc.Id, "skill:" + sk.Key, on); }
                    ImGui.TableNextColumn(); TW(sk.Name ?? sk.Key);
                    ImGui.TableNextColumn(); T(sk.Kind ?? "");
                    ImGui.TableNextColumn(); TW(sk.Voice ?? "-");
                    ImGui.TableNextColumn(); T($"{(sk.CooldownSec?.ToString("F0") ?? "?")} / {(sk.CastSec?.ToString("F0") ?? "?")}");
                    ImGui.TableNextColumn(); T(sk.Measured ? "yes" : "no");
                    ImGui.TableNextColumn();
                    TW(sk.Instruction ?? "");
                    if (_uber && !string.IsNullOrEmpty(sk.Uber)) TC(new Vector4N(1f, 0.5f, 0.3f, 1f), "UBER: " + sk.Uber);
                    if (ImGui.IsItemHovered() && !string.IsNullOrEmpty(sk.SkillIdHint)) { ImGui.BeginTooltip(); ImGui.TextUnformatted($"skill id: {sk.SkillIdHint}"); ImGui.EndTooltip(); }
                }
                ImGui.EndTable();
            }
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("Monsters / damage"))
        {
            if (_db.Monsters.TryGetValue(enc.Id, out var mons))
            {
                foreach (var m in mons)
                {
                    var dmg = m.DmgMult.HasValue ? $"dmg x{m.DmgMult:0.##}" : "dmg ?";
                    var hp = m.HpMult.HasValue ? $"life x{m.HpMult:0.##}" : "life ?";
                    if (ImGui.TreeNode($"{m.Meta}  -  {m.Role}  ({dmg}, {hp})###{m.Meta}"))
                    {
                        TW(string.Join(", ", m.Skills));
                        ImGui.TreePop();
                    }
                }
            }
            else TD("No monster data.");
            TD("Per-skill damage numbers: see BOSSES.md (wiki values; live measurement comes from the Recorder).");
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("Live"))
        {
            if (!live) TD("This encounter is not active.");
            else
            {
                T($"Bosses tracked: {_bosses.Count}   focus: {(_attackNowLabel == "" ? "-" : _attackNowLabel)}   next: {(_attackNextLabel == "" ? "-" : _attackNextLabel)}");
                foreach (var b in _bossInfo)
                    BT($"{b.Boss.Substring(b.Boss.LastIndexOf('/') + 1)}  skill='{b.Skill}'  hp={b.Hp * 100:F0}%");
                ImGui.Separator();
                T("Skills seen this fight (known to DB):");
                foreach (var kv in _stats.Where(k => k.Value.Count > 0))
                {
                    var avg = kv.Value.Count > 1 ? $"{kv.Value.IntervalSum / (kv.Value.Count - 1):F1}s" : "-";
                    BT($"{kv.Key}: x{kv.Value.Count}, avg gap {avg}");
                }
            }
            ImGui.EndTabItem();
        }
        ImGui.EndTabBar();
    }
}
