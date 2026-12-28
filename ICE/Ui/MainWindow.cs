using Dalamud.Interface;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility.Raii;
using ECommons.GameHelpers;
using ICE.Ui.MainUi;
using ICE.Ui.MainUi.HelpFolder;
using ICE.Ui.MainUi.ModeSelect_Modes;
using ICE.Ui.MainUi.Settings;
using ICE.Ui.MainUi.Settings.Settings_Misc;
using ICE.Ui.MainUi.Settings.Settings_Table;
using System.Collections.Generic;
using System.Reflection;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ICE.Ui
{
    internal class MainWindow : Window
    {
        public MainWindow() :
#if DEBUG
        base($"Ice's Cosmic Exploration {P.GetType().Assembly.GetName().Version} [Debug Build] ###ICEMainWindow2")
#else
        base($"Ice's Cosmic Exploration {P.GetType().Assembly.GetName().Version} ###ICEMainWindow2")
#endif
        {
            Flags = ImGuiWindowFlags.NoScrollbar;
            SizeConstraints = new()
            {
                MinimumSize = new Vector2(500, 500),
                MaximumSize = new Vector2(4000, 4000),
            };
            TitleBarButtons.Add(new() { ShowTooltip = () => ImGui.SetTooltip("♥ Ko-fi (아이스 커피 한 잔 사기)"), Icon = FontAwesomeIcon.Heart, IconOffset = new(1, 1), Click = _ => GenericHelpers.ShellStart("https://ko-fi.com/ice643269") });

            P.windowSystem.AddWindow(this);

            AllowPinning = true;
            AllowClickthrough = true;
        }

        public void Dispose()
        {
            P.windowSystem.RemoveWindow(this);
        }

        public override void Draw()
        {
            using var style = ImRaii.PushStyle(ImGuiStyleVar.ChildRounding, 10).Push(ImGuiStyleVar.ChildBorderSize, 1);

            SelectableSidebar.Draw();

            ImGui.SameLine(0, 5);

            var windowSizeRemaining = ImGui.GetContentRegionAvail();
            using (var mainBody = ImRaii.Child("mainBody_WindowV3", windowSizeRemaining, true))
            {
                if (!mainBody.Success) return;
                MainBody();
            }
        }

        private static readonly Dictionary<WindowSelection, Action> SelectedView = new()
        {
            // Cosmic Helper
            [WindowSelection.MissionSetup] = () =>  Mission_Setup.Draw(),
            [WindowSelection.CosmicAgenda] = () => Cosmic_Agenda.Draw(),
            [WindowSelection.ExpeditionLogs] = () => Expedition_Log.Draw(),

            // Settings
            [WindowSelection.StopWhen] = () => StopWhen.Draw(),
            [WindowSelection.GatheringProfiles] = () => GatherSettings.Draw(),
            [WindowSelection.MissionPriority] = () => Priority_Settings.Draw(),
            [WindowSelection.CharacterSettings] = () => Character_Settings.Draw(),
            [WindowSelection.MiscSettings] = () => SettingsUi.Draw(),
            [WindowSelection.TravelSettings] = () => TravelSettings.Draw(),

            // Hub Activities
            [WindowSelection.CreditShopping] = () => Shop_Credits.Draw(),
            [WindowSelection.GambaShopping] = () => GambaWheel.Draw(),
            [WindowSelection.DroneShopping] = () => Shop_Dronebit.Draw(),
            [WindowSelection.MountShopping] = () => Shop_Tokens.Draw(),

            // Help Section
            [WindowSelection.Plugin_Install] = () => helpSelect_Required.Draw(),
            [WindowSelection.Plugin_Logs] = () => helpSelect_Logs.Draw_Helper(),
            [WindowSelection.Plugin_Tips] = () => helpSelect_Tips.Draw(),
        };

        private static void MainBody()
        {
            var selectedWindow = C.SelectedTab;

            if (SelectedView.TryGetValue(selectedWindow, out var drawAction))
            {
                drawAction();
            }
            else
            {
                ImGui.Text("히히");
            }
        }

        public static void ModeSelection()
        {
            bool standard = C.SelectedMode == ModeSelect.Standard;
            bool relicMode = C.SelectedMode == ModeSelect.RelicMode;
            bool xpLeveling = C.SelectedMode == ModeSelect.LevelMode;
            bool goldMode = C.SelectedMode == ModeSelect.MissionGoldMode;
            bool agendaMode = C.SelectedMode == ModeSelect.AgendaMode;

            ImGui.Text("모드 선택");
            ImGui.Separator();

            if (ImGui.RadioButton("표준", standard))
            {
                C.SelectedMode = ModeSelect.Standard;
                C.Save();
            }
            ImGuiEx.HelpMarker(HelpInfoText(ModeSelect.Standard));
            if (ImGui.RadioButton("우주 도구 강화", relicMode))
            {
                C.SelectedMode = ModeSelect.RelicMode;
                C.Save();
            }
            ImGuiEx.HelpMarker(HelpInfoText(ModeSelect.RelicMode));

            if (ImGui.RadioButton("레벨업 반복", xpLeveling))
            {
                C.SelectedMode = ModeSelect.LevelMode;
                C.Save();
            }
            ImGuiEx.HelpMarker(HelpInfoText(ModeSelect.LevelMode));
            if (ImGui.RadioButton("골드 등급 달성 반복", goldMode))
            {
                C.SelectedMode = ModeSelect.MissionGoldMode;
                C.Save();
            }
            ImGuiEx.HelpMarker(HelpInfoText(ModeSelect.MissionGoldMode));
            if (ImGui.RadioButton("일정 모드", agendaMode))
            {
                C.SelectedMode = ModeSelect.AgendaMode;
                C.Save();
            }
            ImGuiEx.HelpMarker(HelpInfoText(ModeSelect.AgendaMode));
        }
        public static string HelpInfoText(ModeSelect mode)
        {
            return mode switch
            {
                ModeSelect.Standard =>
                    "일반 모드\n" +
                    "-> 반복할 임무를 선택하는 데 사용됩니다. 기본적으로 다음 순서로 우선순위가 정해집니다:\n" +
                    "-> 긴급 -> 임시 [연속/시간 제한/날씨] -> 일반 [A->D] -> 숙련 (해당 시)\n" +
                    "-> 수행할 임무를 선택하고 시작하세요.\n" +
                    "-> 우선순위를 변경하려면 설정 -> 임무 우선순위에서 설정하세요",
                ModeSelect.LevelMode =>
                    "레벨업 반복\n" +
                    "-> 현재 레벨 구간에 따라 현재 직업에 가장 적합한 레벨업 임무를 자동으로 선택합니다\n" +
                    "-> 이는 제가 직접 선정한 것으로, 완료에 걸리는 시간 기준으로 결정되었습니다\n" +
                    "-> 제작자의 경우, 가장 적은 작업량을 요구하는 임무를 선택합니다." +
                    "-> 채집직의 경우 최소한의 스킬로 가장 수월하게 수행할 수 있는 임무입니다\n" +
                    "**이 모드들은 임시로 설정을 자동으로 적용합니다**",
                ModeSelect.RelicMode =>
                    "우주 도구 강화\n" +
                    "-> 우주 도구 완성에 가장 적합한 임무를 자동으로 선택합니다\n" +
                    "-> 도구의 다음 단계 완성에 필요한 사항에 따라 가중치가 적용됩니다\n" +
                    "-> 특정 임무만 수행하려면 옵션을 활성화하고 원하는 임무를 선택하세요",
                ModeSelect.AgendaMode =>
                    "이 모드는 특정 순서로 일련의 작업을 수행할 때 유용합니다. 예를 들어, 모든 직업의 우주 도구를 연속으로 강화할 때\n" +
                    "또는 재봉사(WVR)로 우주 도구를 강화한 뒤, 원예가(BTN)로 점수를 모으고, 대장장이(BSM)로 화폐를 모으는 방식입니다\n" +
                    "정말 \"이 순서로 하고 싶다\"는 경우에 적합합니다.\n" +
                    "참고. 이 기능을 켜둔 채로 밴을 당하면 책임지지 않습니다. 저는 PC에 장치를 두는 것을 좋아하지 않지만, 항상 감시받고 있습니다. 이 점을 명심하세요",
                ModeSelect.MissionGoldMode =>
                    "골드 등급 달성 모드\n" +
                    "-> 현재 골드 등급이 아닌 모든 임무를, 그리고 오직 그 임무들만 자동으로 선택합니다.\n" +
                    "-> 연속 체인의 일부인 경우, 완성을 위해 이전에 필요한 임무와 필요 시 이후의 임무도 함께 가져옵니다\n" +
                    "-> 재굴림할 임무가 없으면 임무가 사용 가능해질 때까지(임시 또는 긴급을 통해) 탭을 계속 전환합니다\n" +
                    "**활성화 시, 임시 및 긴급 임무를 위한 직업 전환 옵션도 존중합니다.",
                _ => "???? 어째서인지 이 항목이 누락되었습니다. I에게 보고해 주세요"
            };
        }
    }
}
