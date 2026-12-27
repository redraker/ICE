using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using ECommons.GameHelpers;
using ICE.Utilities.Cosmic_Helper;
using ICE.Utilities.ImGuiTools;
using Newtonsoft.Json;
using SharpDX.Direct2D1.Effects;
using System;
using System.Collections.Generic;
using System.Text;
using static ICE.ConfigFiles.Config;

namespace ICE.Ui.MainUi.ModeSelect_Modes
{
    internal class Cosmic_Agenda
    {
        public static List<uint> JobOptions = new() { 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18 };

        public static List<PlaylistOptions> PlaylistOptionsOrder { get; } = BuildPlaylistOptionsOrder();

        private static List<PlaylistOptions> BuildPlaylistOptionsOrder()
        {
            var order = new List<PlaylistOptions> { PlaylistOptions.None };
            order.AddRange(CosmicMoonRegistry.MaxRelicPlaylistOptions);
            order.Add(PlaylistOptions.ToolMaxExp);
            order.Add(PlaylistOptions.MasteryScore);
            order.Add(PlaylistOptions.SelectedRelicLv);
            order.Add(PlaylistOptions.CreditAmount);
            order.Add(PlaylistOptions.PlanetAmount);
            order.Add(PlaylistOptions.DronebitAmount);
            order.Add(PlaylistOptions.ClassLevel);
            return order;
        }

        public static uint SelectedJob = 8;
        public static PlaylistOptions SelectedOption = PlaylistOptions.None;

        public static AgendaProfileInfo SelectedAgenda = new();
        public static string profileName = "";
        public static string profileDescription = "";
        private static string _importBuffer = "";

        public static void Draw()
        {
            if (ImGui.BeginTabBar("Agenda Mode: Tabs"))
            {
                if (ImGui.BeginTabItem("현재 일정"))
                {
                    float scale = ImGuiHelpers.GlobalScale;

                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 10 * scale);
                    ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 5 * scale);

                    string modeType = string.Empty;
                    FontAwesomeIcon modeIcon = FontAwesomeIcon.List;

                    bool standard = C.SelectedMode == ModeSelect.Standard;
                    bool relicMode = C.SelectedMode == ModeSelect.RelicMode;
                    bool xpLeveling = C.SelectedMode == ModeSelect.LevelMode;
                    bool goldMode = C.SelectedMode == ModeSelect.MissionGoldMode;
                    bool agendaMode = C.SelectedMode == ModeSelect.AgendaMode;


                    if (standard)
                        modeType = "표준";
                    else if (relicMode)
                    {
                        modeType = "도구 강화 반복";
                        modeIcon = FontAwesomeIcon.ArrowUpRightDots;
                    }
                    else if (xpLeveling)
                    {
                        modeType = "레벨업 반복";
                        modeIcon = FontAwesomeIcon.Leaf;
                    }
                    else if (goldMode)
                    {
                        modeType = "골드 완료 반복";
                        modeIcon = FontAwesomeIcon.Trophy;
                    }
                    else if (agendaMode)
                    {
                        modeType = "코스믹 어젠다";
                        modeIcon = FontAwesomeIcon.ClipboardList;
                    }

                    ImGuiEx.IconWithText(modeIcon, $"{modeType} 모드");

                    ImGui.SameLine(0, 10 * scale);

                    // Adjust the Y position to center the button vertically with the text
                    float textHeight = ImGui.GetTextLineHeight();
                    float buttonHeight = ImGui.GetFrameHeight();
                    float yOffset = (textHeight - buttonHeight) / 2f;
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() + yOffset);

                    if (ImGuiEx.IconButtonWithText(FontAwesomeIcon.Play, "모드 선택"))
                    {
                        ImGui.OpenPopup("Mode Select | Select Mode Window");
                    }
                    if (ImGui.BeginPopup("Mode Select | Select Mode Window"))
                    {
                        MainWindow.ModeSelection();

                        ImGui.EndPopup();
                    }

                    ImGui.Dummy(new(0, 5));

                    var selectedJobIcon = CosmicHelper.ClassInfoDict[SelectedJob].JobIcon;
                    var selectedJobName = CosmicHelper.ClassInfoDict[SelectedJob].JobName;

                    ImGui.Image(selectedJobIcon.GetWrapOrEmpty().Handle, new Vector2(20, 20));
                    ImGui.SameLine();
                    ImGui.SetNextItemWidth(200);

                    if (ImGui.BeginCombo("##JobCombo", selectedJobName))
                    {
                        using (var table = ImRaii.Table("JobSelectionTable", 2, ImGuiTableFlags.BordersInnerV))
                        {
                            if (table)
                            {
                                ImGui.TableSetupColumn("아이콘", ImGuiTableColumnFlags.WidthFixed, 24);
                                ImGui.TableSetupColumn("이름", ImGuiTableColumnFlags.WidthStretch);

                                foreach (var jobId in JobOptions)
                                {
                                    var classInfo = CosmicHelper.ClassInfoDict[jobId];
                                    var jobIcon = classInfo.JobIcon;
                                    var jobName = classInfo.JobName;
                                    bool isSelected = jobId == SelectedJob;

                                    ImGui.TableNextRow();
                                    ImGui.TableNextColumn();

                                    // Icon column
                                    ImGui.Image(jobIcon.GetWrapOrEmpty().Handle, new Vector2(20, 20));

                                    ImGui.TableNextColumn();

                                    // Name column with selectable
                                    if (ImGui.Selectable($"{jobName}##{jobName}_{jobId}", isSelected, ImGuiSelectableFlags.SpanAllColumns))
                                    {
                                        SelectedJob = jobId;
                                    }

                                    if (isSelected)
                                    {
                                        ImGui.SetItemDefaultFocus();
                                    }
                                }
                            }
                        }

                        ImGui.EndCombo();
                    }

                    ImGui.SameLine();
                    var optionName = CosmicHelper.PlaylistOptionString(SelectedOption);

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.BeginCombo("##Playlist Options", optionName))
                    {
                        foreach (PlaylistOptions option in PlaylistOptionsOrder)
                        {
                            if (option == PlaylistOptions.GoldClassMissions)
                                continue;

                            var displayName = CosmicHelper.PlaylistOptionString(option);
                            bool isSelected = SelectedOption == option;

                            if (ImGui.Selectable($"{displayName}##{option}", isSelected))
                            {
                                SelectedOption = option;
                            }

                            if (isSelected)
                            {
                                ImGui.SetItemDefaultFocus();
                            }
                        }

                        ImGui.EndCombo();
                    }

                    ImGui.SameLine();
                    using (ImRaii.Disabled(SelectedOption == PlaylistOptions.None))
                    {
                        if (ImGui.Button("코스믹 어젠다에 추가"))
                        {
                            var mode = ModeSelect.Standard;
                            if (SelectedOption is PlaylistOptions.SelectedRelicLv
                                || CosmicMoonRegistry.IsMaxRelicPlaylistGoal(SelectedOption))
                            {
                                mode = ModeSelect.RelicMode;
                            }
                            else if (SelectedOption is PlaylistOptions.ClassLevel)
                            {
                                mode = ModeSelect.LevelMode;
                            }

                            var newAgenda = new AgendaInfo()
                            {
                                SelectedOption = SelectedOption,
                                SelectedJob = SelectedJob,
                                SelectedMode = mode
                            };

                            C.Cosmic_Agenda.Add(newAgenda);
                            C.SaveDebounced();
                        }
                    }

                    ImGui.SameLine();
                    var validAgenda = C.Cosmic_Agenda.Count() > 0;
                    using (ImRaii.Disabled(!validAgenda))
                    {
                        if (ImGui.Button("즐겨찾기에 저장"))
                        {
                            ImGui.OpenPopup("Agenda Info: Profile Save");
                        }
                    }
                    if (ImGui.BeginPopup("Agenda Info: Profile Save"))
                    {
                        ImGui.InputText("이름", ref profileName);
                        ImGui.InputTextMultiline("Description", ref profileDescription);
                        using (ImRaii.Disabled(profileName == string.Empty))
                        {
                            if (ImGui.Button("저장"))
                            {
                                AgendaProfileInfo newProfile = new()
                                {
                                    Name = profileName,
                                    Description = profileDescription,
                                    MissionList = C.Cosmic_Agenda.Select(a => a.Clone()).ToList()
                                };

                                C.Agenda_Profiles.Add(newProfile);
                                C.Save();

                                profileName = "";
                                profileDescription = "";
                                ImGui.CloseCurrentPopup();
                            }
                        }

                        ImGui.EndPopup();
                    }

                    CosmicAgendaTable();

                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("저장된 아젠다"))
                {
                    List<AgendaProfileInfo> listToRemove = new();

                    // Export button — copies to clipboard
                    if (ImGui.Button("클립보드에 내보내기"))
                    {
                        ImGui.SetClipboardText(ExportProfile(SelectedAgenda));
                    }

                    ImGui.SameLine();

                    // Import
                    ImGui.SetNextItemWidth(300);
                    ImGui.InputText("##ImportBox", ref _importBuffer, 5028);
                    ImGui.SameLine();
                    if (ImGui.Button("가져오기"))
                    {
                        if (TryImportProfile(_importBuffer, out var imported))
                        {
                            // Avoid duplicate names
                            imported.MissionList = new List<AgendaInfo>(imported.MissionList);
                            C.Agenda_Profiles.Add(imported);
                            C.Save();
                            _importBuffer = "";
                        }
                        else
                        {
                            // Optional: show an error notification
                            Notify.Error("Invalid import string.");
                        }
                    }

                    if (C.Agenda_Profiles.Count > 0)
                    {
                        float spacing = 10f;
                        float leftPanelWidth = 200f;
                        float rightPanelWidth = ImGui.GetContentRegionAvail().X - leftPanelWidth - spacing;
                        float childHeight = ImGui.GetContentRegionAvail().Y;

                        if (ImGui.BeginChild("Agenda List Viewer", new Vector2(leftPanelWidth, childHeight), true))
                        {
                            for (int i = 0; i < C.Agenda_Profiles.Count; i++)
                            {
                                var agenda = C.Agenda_Profiles[i];

                                ImGui.PushID($"{agenda.Name}_{i}");

                                bool isSeleced = SelectedAgenda == agenda;
                                string label = isSeleced ? $"→ {agenda.Name}" : $"{agenda.Name}";

                                if (ImGui.Selectable(label, isSeleced))
                                {
                                    SelectedAgenda = agenda;
                                }

                                ImGui.PopID();
                            }
                        }
                        ImGui.EndChild();

                        ImGui.SameLine(0, spacing);
                        if (ImGui.BeginChild("Agenda Viewer: Details", new(rightPanelWidth, childHeight), true))
                        {
                            var agenda = SelectedAgenda;
                            ImGui.Text($"프로필 이름: {agenda.Name}");
                            ImGui.TextWrapped($"설명: {agenda.Description}");

                            bool held = ImGui.IsKeyDown(ImGuiKey.LeftShift) || ImGui.IsKeyDown(ImGuiKey.RightShift);
                            using (ImRaii.Disabled(!held))
                            {
                                if (ImGui.Button("아젠다에 적용"))
                                {
                                    C.Cosmic_Agenda = agenda.MissionList.Select(a => a.Clone()).ToList();
                                    C.Save();
                                }
                            }
                            if (!held && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                            {
                                ImGui.SetTooltip("Shift 키를 길게 눌러 적용 허용");
                            }

                            ImGui.SameLine();
                            bool cntrlHeld = ImGui.IsKeyDown(ImGuiKey.LeftCtrl) || ImGui.IsKeyDown(ImGuiKey.RightCtrl);
                            using (ImRaii.Disabled(!cntrlHeld))
                            {
                                if (ImGui.Button("프로필 삭제"))
                                    listToRemove.Add(SelectedAgenda);
                            }
                            if (!cntrlHeld && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                            {
                                ImGui.SetTooltip("Control 키를 길게 눌러 프로필 삭제");
                            }

                            if (ImGui.BeginTable("Agenda Missions Table: Favorites Info", 4, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingFixedFit))
                            {
                                ImGui.TableSetupColumn("직업");
                                ImGui.TableSetupColumn("아젠다");
                                ImGui.TableSetupColumn("실행할 때까지..");
                                ImGui.TableSetupColumn("모드 선택");

                                for (int i = 0; i < agenda.MissionList.Count; i++)
                                {
                                    var agendaInfo = agenda.MissionList[i];
                                    var selectedOption = agendaInfo.SelectedOption;

                                    ImGui.TableNextRow();

                                    ImGui.TableSetColumnIndex(0);
                                    var jobImage = CosmicHelper.ClassInfoDict[agendaInfo.SelectedJob].JobIcon;
                                    float zoom = 0.15f;

                                    ImGui.Image(jobImage.GetWrapOrEmpty().Handle, new Vector2(20, 20), new Vector2(zoom, zoom), new Vector2(1 - zoom, 1 - zoom));

                                    ImGui.TableNextColumn();
                                    ImGui.SetNextItemWidth(200);
                                    var optionName = CosmicHelper.PlaylistOptionString(selectedOption);
                                    ImGui.Text(optionName);

                                    ImGui.TableNextColumn();
                                    string optionText = selectedOption switch
                                    {
                                        PlaylistOptions.MasteryScore => $"{agendaInfo.ClassScore}",
                                        PlaylistOptions.SelectedRelicLv => $"{agendaInfo.SelectedRelicLevel}",
                                        PlaylistOptions.CreditAmount => $"{agendaInfo.CreditAmount}",
                                        PlaylistOptions.PlanetAmount => $"{agendaInfo.PlanetAmount}",
                                        PlaylistOptions.DronebitAmount => $"{agendaInfo.DronebitAmount}",
                                        PlaylistOptions.ClassLevel => $"{agendaInfo.ClassLevel}",
                                        PlaylistOptions.ClassScore => $"{agendaInfo.ClassScore}",
                                        _ => ""
                                    };
                                    ImGui.Text(optionText);

                                    ImGui.TableNextColumn();
                                    ImGui.Text($"{ModeSelectString(agendaInfo.SelectedMode)}");
                                }

                                ImGui.EndTable();
                            }

                            if (listToRemove.Count > 0)
                            {
                                C.Agenda_Profiles.Remove(SelectedAgenda);
                                SelectedAgenda = new();
                                C.Save();
                            }
                        }
                        ImGui.EndChild();
                    }
                    else
                    {
                        ImGui.TextWrapped("저장된 프로필이 없습니다! 하나를 만들어 저장하거나 가져오기를 통해 목록을 채우세요");
                    }

                    ImGui.EndTabItem();
                }

                ImGui.EndTabBar();
            }
        }

        private static string ModeSelectString(ModeSelect mode)
        {
            return mode switch
            {
                ModeSelect.Standard => "표준",
                ModeSelect.RelicMode => "도구 강화 반복 모드",
                ModeSelect.LevelMode => "레벨업 모드",
                // ModeSelect.ScoreMode => "Scoring Mode",
                ModeSelect.MissionGoldMode => "골드 완료 모드",
                ModeSelect.AgendaMode => "코스믹 어젠다 모드",
                _ => $"??? {mode}"
            };
        }

        private static ImGuiEx.RealtimeDragDrop<AgendaInfo>? _dragDrop;
        private static void CosmicAgendaTable()
        {
            // Initialize drag/drop if it doesn't exist
            _dragDrop ??= new ImGuiEx.RealtimeDragDrop<AgendaInfo>(
                "CosmicAgendaDragDrop",
                (info) => $"{info.SelectedJob}_{info.SelectedOption}_{info.GetHashCode()}", // Unique ID generator
                smallButton: false
            );

            _dragDrop.Begin(); // Step 1: Begin drag/drop tracking

            using (var PlaylistTable = ImRaii.Table("Cosmic Agenda Table", 7, ImGuiTableFlags.Borders | ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.RowBg))
            {
                if (PlaylistTable)
                {
                    ImGui.TableSetupColumn("##Reorder");
                    ImGui.TableSetupColumn("직업");
                    ImGui.TableSetupColumn("아젠다");
                    ImGui.TableSetupColumn("실행할 때까지..");
                    ImGui.TableSetupColumn("모드 선택");
                    ImGui.TableSetupColumn("제거");
                    ImGui.TableSetupColumn("진행 상황", ImGuiTableColumnFlags.WidthStretch);

                    ImGui.TableHeadersRow();

                    for (int i = 0; i < C.Cosmic_Agenda.Count; i++)
                    {
                        ImGui.PushID(i);

                        var agendaInfo = C.Cosmic_Agenda[i];
                        var selectedOption = agendaInfo.SelectedOption;

                        ImGui.TableNextRow();
                        _dragDrop.NextRow(); // Step 2: Mark new row
                        _dragDrop.SetRowColor(agendaInfo); // Optional: Highlight dragged row

                        ImGui.TableSetColumnIndex(0);
                        // Step 3: Draw the drag/drop button
                        _dragDrop.DrawButtonDummy(agendaInfo, C.Cosmic_Agenda, i);

                        ImGui.TableNextColumn();
                        var jobImage = CosmicHelper.ClassInfoDict[agendaInfo.SelectedJob].JobIcon;
                        float zoom = 0.15f;

                        if (ImGui.ImageButton(jobImage.GetWrapOrEmpty().Handle,new Vector2(20, 20), new Vector2(zoom, zoom), new Vector2(1 - zoom, 1 - zoom)))
                        {
                            ImGui.OpenPopup("Job Selection");
                        }
                        if (ImGui.BeginPopup("Job Selection"))
                        {
                            if (ImGui.BeginTable("JobTable", 2, ImGuiTableFlags.BordersInnerV))
                            {
                                ImGui.TableSetupColumn("아이콘", ImGuiTableColumnFlags.WidthFixed, 24);
                                ImGui.TableSetupColumn("이름", ImGuiTableColumnFlags.WidthStretch);

                                foreach (var jobId in JobOptions)
                                {
                                    var jobIcon = CosmicHelper.ClassInfoDict[jobId].JobIcon;
                                    var jobName = CosmicHelper.ClassInfoDict[jobId].JobName;
                                    bool isSelected = jobId == SelectedJob;

                                    ImGui.TableNextRow();
                                    ImGui.TableNextColumn();

                                    ImGui.Image(jobIcon.GetWrapOrEmpty().Handle, new Vector2(20, 20));

                                    ImGui.TableNextColumn();

                                    if (ImGui.Selectable($"{jobName}##{jobName}_{jobId}", isSelected, ImGuiSelectableFlags.SpanAllColumns))
                                    {
                                        agendaInfo.SelectedJob = jobId;
                                        C.Save();
                                    }

                                    if (isSelected)
                                    {
                                        ImGui.SetItemDefaultFocus();
                                    }
                                }

                                ImGui.EndTable();
                            }

                            ImGui.EndPopup();
                        }

                        ImGui.TableNextColumn();
                        ImGui.SetNextItemWidth(200);
                        var optionName = CosmicHelper.PlaylistOptionString(selectedOption);
                        if (ImGui.BeginCombo("##Playlist Options", optionName))
                        {
                            foreach (PlaylistOptions option in Enum.GetValues<PlaylistOptions>())
                            {
                                var displayName = CosmicHelper.PlaylistOptionString(option);
                                bool isSelected = agendaInfo.SelectedOption == option;

                                if (ImGui.Selectable($"{displayName}##{option}", isSelected))
                                {
                                    agendaInfo.SelectedOption = option;
                                    C.Save();
                                }

                                if (isSelected)
                                {
                                    ImGui.SetItemDefaultFocus();
                                }
                            }

                            ImGui.EndCombo();
                        }

                        ImGui.TableNextColumn();
                        ImGui.SetNextItemWidth(150);
                        if (selectedOption == PlaylistOptions.SelectedRelicLv)
                        {
                            var level = agendaInfo.SelectedRelicLevel;
                            if (ImGui.InputInt("##Relic Level", ref level))
                            {
                                agendaInfo.SelectedRelicLevel = level;
                                C.SaveDebounced();
                            }
                        }
                        else if (selectedOption == PlaylistOptions.CreditAmount)
                        {
                            var creditAmount = agendaInfo.CreditAmount;
                            if (ImGui.DragInt("##Credit Amount", ref creditAmount, 200f, 0, 30_000))
                            {
                                agendaInfo.CreditAmount = creditAmount;
                                C.SaveDebounced();
                            }
                        }
                        else if (selectedOption == PlaylistOptions.PlanetAmount)
                        {
                            var planetCredit = agendaInfo.PlanetAmount;
                            if (ImGui.DragInt("##Planet Amount", ref planetCredit, 500f, 0, 10_000))
                            {
                                agendaInfo.PlanetAmount = planetCredit;
                                C.SaveDebounced();
                            }
                        }
                        else if (selectedOption == PlaylistOptions.DronebitAmount)
                        {
                            var dronebitAmount = agendaInfo.DronebitAmount;
                            if (ImGui.DragInt("##Dronebit Amount", ref dronebitAmount, 200, 0, 5_000))
                            {
                                agendaInfo.DronebitAmount = dronebitAmount;
                                C.SaveDebounced();
                            }
                        }
                        else if (selectedOption == PlaylistOptions.ClassLevel)
                        {
                            var classLevel = agendaInfo.ClassLevel;
                            if (ImGui.InputInt("##ClassLevel", ref classLevel))
                            {
                                agendaInfo.ClassLevel = classLevel;
                                C.SaveDebounced();
                            }
                        }
                        else if (selectedOption == PlaylistOptions.ClassScore)
                        {
                            var score = agendaInfo.ClassScore;
                            if (ImGui.SliderInt("##ClassScore", ref score, 0, 500_000))
                            {
                                agendaInfo.ClassScore = score;
                                C.SaveDebounced();
                            }
                            if (ImGui.IsItemHovered())
                            {
                                var classScore = CosmicHelper.Cosmic_ClassInfo();
                                if (classScore.TryGetValue(agendaInfo.SelectedJob, out var job))
                                {
                                    ImGui.SetTooltip($"현재 점수: {job.Score:N0}");
                                }
                                else
                                {
                                    ImGui.SetTooltip($"점수를 불러올 수 없습니다");
                                }
                            }
                        }
                        else if (selectedOption == PlaylistOptions.MasteryScore)
                        {
                            var score = agendaInfo.ClassScore;
                            if (ImGui.SliderInt("##MasteryScore", ref score, 0, 500_000))
                            {
                                agendaInfo.ClassScore = score;
                                C.SaveDebounced();
                            }
                            if (ImGui.IsItemHovered())
                            {
                                var masteryScore = CosmicHelper.Cosmic_ClassInfo();
                                if (masteryScore.TryGetValue(agendaInfo.SelectedJob, out var job))
                                {
                                    ImGui.SetTooltip($"현재 숙련도: {job.Mastery:N0}");
                                }
                                else
                                {
                                    ImGui.SetTooltip("숙련도 정보를 불러올 수 없습니다");
                                }
                            }
                        }

                        ImGui.TableNextColumn();
                        var currentMode = agendaInfo.SelectedMode;
                        ImGui.SetNextItemWidth(200);
                        if (ImGui.BeginCombo("##Mode Selection", ModeSelectString(currentMode)))
                        {
                            foreach (ModeSelect option in Enum.GetValues(typeof(ModeSelect)))
                            {
                                if (option == ModeSelect.AgendaMode || option == ModeSelect.MissionGoldMode)
                                    continue;
                                else
                                {
                                    var displayName = ModeSelectString(option);
                                    bool isSelected = agendaInfo.SelectedMode == option;

                                    if (ImGui.Selectable($"{displayName}##{option}", isSelected))
                                    {
                                        agendaInfo.SelectedMode = option;
                                        C.Save();
                                    }
                                    ImGuiEx.HelpMarker(MainWindow.HelpInfoText(option));

                                    if (isSelected)
                                    {
                                        ImGui.SetItemDefaultFocus();
                                    }
                                }
                            }

                            ImGui.EndCombo();
                        }
                        // Same standard-mission check for every hub — driven by CosmicMoonRegistry, not per-moon copy/paste
                        if (currentMode == ModeSelect.Standard && PlayerHelper.IsInCosmicZone())
                        {
                            var currentMoon = CosmicMoonRegistry.GetMoonForTerritory(Player.Territory.RowId);
                            if (currentMoon != null)
                            {
                                var standardCount = CosmicMoonRegistry.CountEnabledStandardMissions(currentMoon.TerritoryId, agendaInfo.SelectedJob);

                                if (standardCount == 0)
                                {
                                    var tooltip = "어! 현재 있는 행성/위성에 활성화된 표준 미션이 없습니다. \n" +
                                        "시간 제한/날씨 미션이 없을 때 진행이 멈추는 것을 원하지 않는다면 이 직업에 대해 반드시 설정해 주세요. \n" +
                                        $"현재 {currentMoon.DisplayName}에서 활성화됨: {standardCount}";

                                    ImGui.SameLine();
                                    ImGui.AlignTextToFramePadding();
                                    ImGui_Ice.IconWithTooltip(Dalamud.Interface.FontAwesomeIcon.ExclamationTriangle, tooltip, false);
                                }
                            }
                        }

                        ImGui.TableNextColumn();
                        if (ImGuiEx.IconButton(Dalamud.Interface.FontAwesomeIcon.Trash))
                        {
                            C.Cosmic_Agenda.Remove(agendaInfo);
                            C.Save();
                        }

                        ImGui.TableNextColumn();
                        if (PlayerHelper.IsInCosmicZone() && Player.Available)
                        {
                            int current = 0;
                            int goal = 0;

                            var job = agendaInfo.SelectedJob;
                            var territory = Player.Territory.RowId;

                            if (CosmicMoonRegistry.IsMaxRelicPlaylistGoal(selectedOption)
                                || selectedOption is PlaylistOptions.SelectedRelicLv
                                || selectedOption is PlaylistOptions.ToolMaxExp)
                            {
                                var ScoreInfo = CosmicHelper.Cosmic_ClassInfo();

                                var jobInfo = ScoreInfo[job];
                                current = MaxToolProgress(job);
                                goal = selectedOption switch
                                {
                                    PlaylistOptions.ToolMaxExp => MaxToolProgress(job, false),
                                    PlaylistOptions.SelectedRelicLv => agendaInfo.SelectedRelicLevel,
                                    _ => CosmicMoonRegistry.GetMaxRelicGoal(selectedOption),
                                };
                            }
                            else if (selectedOption is PlaylistOptions.ClassLevel)
                            {
                                current = Player.GetLevel((Job)job);
                                goal = agendaInfo.ClassLevel;
                            }
                            else if (selectedOption is PlaylistOptions.CreditAmount)
                            {
                                if (PlayerHelper.GetItemCount(CosmicHelper.CosmoCreditItemId, out var creditAmount))
                                {
                                    current = creditAmount;
                                    goal = agendaInfo.CreditAmount;
                                }
                            }
                            else if (selectedOption is PlaylistOptions.PlanetAmount)
                            {
                                if (CosmicMoonRegistry.TryGetPlanetCreditItemId(territory, out var gambaCredits) && PlayerHelper.GetItemCount(gambaCredits, out var gambaAmount))
                                {
                                    current = gambaAmount;
                                    goal = agendaInfo.PlanetAmount;
                                }
                            }
                            else if (selectedOption is PlaylistOptions.DronebitAmount)
                            {
                                if (CosmicMoonRegistry.TryGetDronebit(territory, out var dronebitAmount))
                                {
                                    PlayerHelper.GetItemCount(dronebitAmount.creditId, out var count);

                                    current = count;
                                    goal = agendaInfo.DronebitAmount;
                                }
                            }
                            else if (selectedOption is PlaylistOptions.ClassScore or PlaylistOptions.MasteryScore)
                            {
                                var ScoreInfo = CosmicHelper.Cosmic_ClassInfo();
                                current = selectedOption == PlaylistOptions.ClassScore ? ScoreInfo[job].Score : ScoreInfo[job].Mastery;
                                goal = agendaInfo.ClassScore;
                            }
                            else if (selectedOption is PlaylistOptions.GoldClassMissions)
                            {
                                var planet = Player.Territory.RowId;

                                var sheetInfo = CosmicHelper.SheetMissionDict
                                    .Where(x => x.Value.Jobs.Contains(agendaInfo.SelectedJob))
                                    .Where(x => x.Value.TerritoryId == planet);

                                current = sheetInfo.Where(x => x.Value.CompletionStatus is CosmicHelper.Status.Gold).ToList().Count();
                                goal = sheetInfo.Count();
                            }

                            var rowY = ImGui.GetCursorScreenPos().Y;
                            var rowHeight = ImGui.GetTextLineHeightWithSpacing();
                            var barHeight = ImGui.GetTextLineHeight();
                            ImGui.SetCursorPosY(ImGui.GetCursorPosY() + (rowHeight - barHeight) / 2f);

                            ImGui_Ice.Draw_XPBar(current, goal, goal, size: new Vector2(ImGui.GetContentRegionAvail().X, barHeight));
                            if (ImGui.IsItemHovered())
                            {
                                ImGui.BeginTooltip();
                                ImGui.Text($"현재: {current:N0}");
                                ImGui.Text($"목표: {goal:N0}");
                                ImGui.EndTooltip();
                            }
                        }

                        ImGui.PopID();
                    }
                }
            }

            _dragDrop.End(); // Step 4: Process drag/drop outside the table
        }
        private static int MaxToolProgress(uint job, bool getCurrent = true)
        {
            var max = 17;

            var ScoreInfo = CosmicHelper.Cosmic_ClassInfo();
            var jobInfo = ScoreInfo[job];
            if (jobInfo.Stage_Current != jobInfo.Stage_Next && getCurrent)
                return jobInfo.Stage_Current;

            if (getCurrent)
            {
                foreach (var exp in jobInfo.CurrentExp)
                {
                    if (exp.Value.Current == exp.Value.Max)
                        max += 1;
                }
                return max;
            }
            else
            {
                foreach (var exp in CosmicHelper.ExpDictionary)
                    max += 1;

                return max;
            }
        }
        public static string ExportProfile(AgendaProfileInfo profile)
        {
            var json = JsonConvert.SerializeObject(profile);
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
        }
        public static bool TryImportProfile(string base64, out AgendaProfileInfo profile)
        {
            profile = new();
            try
            {
                var json = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
                profile = JsonConvert.DeserializeObject<AgendaProfileInfo>(json) ?? new();
                return profile.Name != string.Empty;
            }
            catch
            {
                return false;
            }
        }
    }
}
