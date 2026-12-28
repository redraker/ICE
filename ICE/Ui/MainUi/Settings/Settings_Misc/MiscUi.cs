using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using ICE.Utilities.ImGuiTools;
using static ICE.ConfigFiles.Config;

namespace ICE.Ui.MainUi.Settings.Settings_Misc;

public static partial class SettingsUi
{
    private const string AutoUseCategory = "자동 사용";
    private const string PostMissionCategory = "임무 후 설정";
    private const string RecordCategory = "기록 설정";
    private const string PostCommandsCategory = "임무 후 명령어";
    private const string FunCategory = "개발자 즐겨찾기";
    private const string NotificationCategory = "알림 마스터";

    #region Auto Use

    private static readonly SettingEntry AutoUse_RemoveStellar = new()
    {
        Label = "최우수 공헌자 효과 자동 제거",
        Category = AutoUseCategory,
        Keywords = new[] { "Stellar", "Status", "Remove", "Star Contributor", "Glow", "Buff" },
        Draw = () =>
        {
            var removeStellar = C.RemoveStellarStatus;
            if (ImGui.Checkbox("최우수 공헌자 효과 자동 제거", ref removeStellar))
            {
                C.RemoveStellarStatus = removeStellar;
                C.Save();
            }

            ImGui.SameLine();
            ImGuiEx.IconWithTooltip(FontAwesomeIcon.InfoCircle,
                "최우수 공헌자 광채를 자동으로 제거합니다.\n" +
                "해당 구역에 다시 진입하면 시각 효과가 복원됩니다.");
        }
    };

    private static readonly SettingEntry AutoUse_StartOnMoon = new()
    {
        Label = "우주 개척 구역 진입 시 자동 시작",
        Category = AutoUseCategory,
        Keywords = new[] { "Auto", "Start", "Enter", "Moon", "Cosmic Exploration", "Zone" },
        Draw = () =>
        {
            var startOnMoon = C.StartUponEnterMoon;
            if (ImGui.Checkbox("우주 개척 구역 진입 시 자동 시작", ref startOnMoon))
            {
                C.StartUponEnterMoon = startOnMoon;
                C.Save();
            }

            ImGui.SameLine();
            ImGuiEx.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "달에 처음 진입할 때 채집/제작 직업인지 확인합니다.\n" +
                "해당 직업이면 시작 버튼을 누른 것처럼 자동으로 시작합니다\n" +
                "자동 접속 도구를 사용하거나 달에 진입만 하고 바로 진행할 때 매우 유용합니다\n" +
                "처음 진입할 때만 실행됩니다.");
        }
    };

    #endregion

    #region Post Mission Settings

    private static readonly SettingEntry Post_GoldRemover = new()
    {
        Label = "골드 등급 달성 시 임무 제거",
        Category = PostMissionCategory,
        Keywords = new[] { "Remove", "Mission", "Gold", "Completion", "A Rank", "Keep" },
        Draw = () =>
        {
            var removeGold = C.RemoveAfterGold;
            if (ImGui.Checkbox("골드 등급 달성 시 임무 제거", ref removeGold))
            {
                C.RemoveAfterGold = removeGold;
                C.Save();
            }

            using (ImRaii.Disabled(!removeGold))
            {
                var keepARanks = C.KeepARanks;
                if (ImGui.Checkbox("\"A 등급\" 임무 이하 유지", ref keepARanks))
                {
                    C.KeepARanks = keepARanks;
                    C.Save();
                }
            }
        }
    };

    #endregion

    #region Record Settings

    private static readonly SettingEntry Record_TimeHistory = new()
    {
        Label = "평균 시간 기록 유지 기간",
        Category = RecordCategory,
        Keywords = new[] { "Time", "History", "Average", "Records", "Logs", "Limit" },
        Draw = () =>
        {
            var timeHistory = C.TimeHistoryLimit;
            ImGui.SetNextItemWidth(100);
            if (ImGui.InputInt("평균 시간 기록 유지 기간", ref timeHistory))
            {
                C.TimeHistoryLimit = timeHistory;
                C.Save();
            }

            ImGui.SameLine();
            ImGui.TextDisabled("?");
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("0 미만이면 모든 기록 유지\n" +
                                 "0 초과이면 설정한 한도까지 유지");
            }
        }
    };

    #endregion

    #region Post Mission Commands

    private static readonly SettingEntry Post_Commands = new()
    {
        Label = "임무 후 명령어",
        Category = PostCommandsCategory,
        Keywords = new[] { "Post", "Mission", "Commands", "Script", "Delay", "SND", "Macro" },
        Draw = DrawPostMissionCommands
    };

    private static void DrawPostMissionCommands()
    {
        ImGui.TextWrapped("실행 완료 후 실행할 명령어 목록을 입력하세요. \n" +
                          "플러그인에 포함되지 않은 다른 작업 순서를 설정하는 방식입니다. \n" +
                          "더 복잡한 기능이 필요하면 SND 스크립트를 만들어 실행 후 실행하도록 설정하세요.");

        if (ImGui.Button("새 명령어 추가"))
        {
            C.PostMissionCommands.Add(new MissionCommand
            {
                command = "",
                Delay = 0,
            });
            C.Save();
        }

        if (!ImGui.BeginTable("Mission Commands", 3, ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders))
            return;

        ImGui.TableSetupColumn("명령어");
        ImGui.TableSetupColumn("지연");
        ImGui.TableSetupColumn("제거");
        ImGui.TableHeadersRow();

        MissionCommand? toRemove = null;
        var entryCounter = 0;

        foreach (var entry in C.PostMissionCommands)
        {
            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);
            ImGui.SetNextItemWidth(200);

            ImGui.PushID($"{entryCounter}_MissionCommand");

            var command = entry.command;
            if (ImGui.InputText("##Command", ref command))
            {
                entry.command = command;
                C.SaveDebounced();
            }

            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(100);
            var delay = entry.Delay;
            if (ImGui.InputInt("###Delay", ref delay))
            {
                entry.Delay = delay;
                C.SaveDebounced();
            }

            ImGui.TableNextColumn();
            if (ImGuiEx.IconButton(FontAwesomeIcon.Trash, $"remove{entryCounter}"))
                toRemove = entry;

            ImGui.PopID();
            entryCounter++;
        }

        if (toRemove != null)
        {
            C.PostMissionCommands.Remove(toRemove);
            C.Save();
        }

        ImGui.EndTable();
    }

    #endregion

    #region Dev Favorites

    private static readonly SettingEntry Fun_CrazyTaxi = Toggle(
        "내비메시 이동 시 크레이지 택시 화살표 표시", FunCategory,
        new[] { "Crazy Taxi", "Arrow", "Navmesh", "Fun" },
        () => C.CrazyTaxiArrow,
        v => C.CrazyTaxiArrow = v);

    private static readonly SettingEntry Fun_Placebo = new()
    {
        Label = "채집 및 제작 속도 증가",
        Category = FunCategory,
        Keywords = new[] { "Gathering", "Crafting", "Speed", "Placebo", "Fun" },
        Draw = () =>
        {
            var placebo = C.PlaceboCheckbox;
            if (ImGui.Checkbox("채집 및 제작 속도 증가", ref placebo))
            {
                C.PlaceboCheckbox = placebo;
                C.Save();
            }

            ImGui.SameLine();
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "아무 효과도 없습니다\n" +
                "읽지 않고 켜는 사람이 있을 테니 장난입니다. tehe.\n" +
                "플러그인 사용 감사합니다, 정말 기쁩니다 <3", false);
        }
    };

    private static readonly SettingEntry Fun_FakeFisher = new()
    {
        Label = "낚시 속도 증가",
        Category = FunCategory,
        Keywords = new[] { "Fishing", "Speed", "Clown", "Glamourer", "Fun", "Joke" },
        Draw = () =>
        {
            var fakeFishing = C.FakeIncreaseFisher;
            if (ImGui.Checkbox("낚시 속도 증가", ref fakeFishing))
            {
                C.FakeIncreaseFisher = fakeFishing;
                C.SaveDebounced();
            }

            ImGui.SameLine();
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "경고입니다. 글래머에서 약 1분마다 광대 머리를 적용합니다.\n" +
                "100% 장난 설정입니다. 진지하게 생각하지 마세요. 기술적으로 불가능합니다", false);
        }
    };

    #endregion

    #region Notification Master IPC

    private static readonly SettingEntry Notification_Foreground = new()
    {
        Label = "알림 마스터: 전경",
        Category = NotificationCategory,
        Keywords = new[] { "Notification", "Master", "Notification Master", "Foreground" },
        Draw = () =>
        {
            var v = C.Notification_Foreground;
            if (ImGui.Checkbox("게임을 전면에 표시", ref v))
            {
                C.Notification_Foreground = v;
                C.Save();
            }
            if (!P.NotificationIPC.Installed)
            {
                ImGui.SameLine();
                ImGui_Ice.IconWithTooltip(FontAwesomeIcon.ExclamationTriangle, "Notification Master 설치 필요", false);
            }
        }
    };

    private static readonly SettingEntry Notification_Toast = new()
    {
        Label = "알림 마스터: 토스트",
        Category = NotificationCategory,
        Keywords = new[] { "Notification", "Master", "Notification Master", "Toast", "Notification" },
        Draw = () =>
        {
            var v = C.Notification_Toast;
            if (ImGui.Checkbox("중단 시 토스트 메시지 전송", ref v))
            {
                C.Notification_Toast = v;
                C.Save();
            }
            if (!P.NotificationIPC.Installed)
            {
                ImGui.SameLine();
                ImGui_Ice.IconWithTooltip(FontAwesomeIcon.ExclamationTriangle, "Notification Master 설치 필요", false);
            }
        }
    };

    private static readonly SettingEntry Notification_Flash = new()
    {
        Label = "알림 마스터: 플래시",
        Category = NotificationCategory,
        Keywords = new[] { "Notification", "Master", "Notification Master", "Flash", "Notification" },
        Draw = () =>
        {
            var v = C.Notification_FlashTaskbar;
            if (ImGui.Checkbox("바의 아이콘 깜빡임", ref v))
            {
                C.Notification_FlashTaskbar = v;
                C.Save();
            }
            if (!P.NotificationIPC.Installed)
            {
                ImGui.SameLine();
                ImGui_Ice.IconWithTooltip(FontAwesomeIcon.ExclamationTriangle, "Notification Master 설치 필요", false);
            }
        }
    };

    #endregion
}
