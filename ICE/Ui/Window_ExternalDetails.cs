using Dalamud.Interface;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using ICE.Utilities.Cosmic_Helper;
using ICE.Utilities.GatheringHelper;
using ICE.Utilities.ImGuiTools;
using System.Collections.Generic;
using System.Reflection;
using static ICE.ConfigFiles.Config.MissionSettings;

namespace ICE.Ui
{
    internal class Window_ExternalDetails : Window
    {
        public static uint SelectedMission = 0;

        public static List<string> JokeList = new()
        {
            "해적의 가장 좋아하는 글자는 무엇일까요?\n" +
            "R이라고 생각할 수 있지만, 첫사랑은 C였죠\n" +
            "(해적처럼 소리 내어 말하면 도움이 됩니다)",

            "요즘 중력 반전이라는 책을 읽고 있는데,\n" +
            "솔직히 손에서 놓기 어렵네요",

            "왜 테니스 프로들은 항상 서로 안을까요?\n" +
            "그들은 경기를 '러브 올'로 시작하니까요",

            "유령은 왜 아이를 가질 수 없을까요?\n" +
            "그들은 할로윈니(hallow-eenies)가 있으니까요",

            "물에 빠진 해적을 어떻게 구할까요?\n" +
            "그에게 Cprrrrrr를 주면 됩니다",

            "골격체의 가장 좋아하는 간식은 무엇일까요?\n" +
            "갈비! 스페어 리브!",

            "솔직히, 제 플러그인을 사용해 주셔서 감사하다고 전하고 싶었습니다. 감사합니다 <3",

            "똑똑\n" +
            "[여기서 누가 있는지 말해야 합니다]\n" +
            "레터스\n" +
            "[레터스 누구]\n" +
            "레터스 인",

            "한쪽 눈만 있는 공룡을 뭐라고 부를까요?" +
            "\"도유씽크히즈미아\"",

            "그러니까... 새우가 이 밥을 볶았다는 건가요?",

            "이 모든 것을 가능하게 해준 모든 분께 감사합니다.\n" +
            "Strife에게 특별히 감사드립니다. 제가 원하지 않았던 낚시를 해 주셔서\n" +
            "(큰 물고기 낚시를 시작하게 해서 죄송합니다 #NotSorry#MuchLove)\n" +
            "Wah, UI를 만들어 주셔서 감사합니다. 항상처럼 정말 아름답네요\n" +
            "Puni.sh에게도 감사합니다. 제 멍청한 질문들에 대한 도움에 대해"
        };
        public static int jokeId = 0;

        public Window_ExternalDetails() : base($"Ice's Cosmic Exploration | Mission Details")
        {
            Flags = ImGuiWindowFlags.None;
            SizeConstraints = new()
            {
                MinimumSize = new Vector2(500, 500)
            };
            P.windowSystem.AddWindow(this);
        }

        public void Dispose()
        {
            P.windowSystem.RemoveWindow(this);
        }

        public override void OnOpen()
        {
            Collapsed = false;
            BringToFront();
            CollapsedCondition = ImGuiCond.Appearing;
        }

        private bool _openStatsTab = false;
        public void OpenToStatsTab(uint missionId)
        {
            SelectedMission = missionId;
            P.externalDetails.IsOpen = true;
            _openStatsTab = true;
        }

        public override void Draw()
        {
            if (CosmicHelper.SheetMissionDict.TryGetValue(SelectedMission, out var sheetInfo))
            {
                ImGui.Text($"미션:");
                ImGui.SameLine(0, 5);
                ImGui.TextDisabled($"[{SelectedMission}]");
                ImGui.SameLine(0, 5);
                ImGui.Text($"{sheetInfo.Name}");

                if (ImGui.BeginTabBar("Mission Details Master Tabs"))
                {
                    if (ImGui.BeginTabItem("상세 정보"))
                    {
                        MissionDetails(sheetInfo);
                        ImGui.EndTabItem();
                    }

                    if (CosmicHelper.CrafterJobList.ContainsAny(sheetInfo.Jobs))
                    {
                        if (ImGui.BeginTabItem("제작 상세 정보"))
                        {
                            CraftDetails(sheetInfo);
                            ImGui.EndTabItem();
                        }
                    }

                    var statsFlag = _openStatsTab ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None;
                    _openStatsTab = false;

                    if (ImGui.BeginTabItem("완료 통계", statsFlag))
                    {
                        StatInfo(sheetInfo);
                        ImGui.EndTabItem();
                    }
                    ImGui.EndTabBar();
                }
            }
        }
        private static IDalamudTextureWrap TrophyIcon(TurninState state)
        {
            string resource = state switch
            {
                TurninState.Bronze => "ICE.Resources.TrophyIcons.bronze_trophy.png",
                TurninState.Silver => "ICE.Resources.TrophyIcons.silver_trophy.png",
                TurninState.Gold => "ICE.Resources.TrophyIcons.gold_trophy.png",
                _ => "ICE.Resources.TrophyIcons.bronze_trophy.png",
            };

            var texture = Svc.Texture.GetFromManifestResource(Assembly.GetExecutingAssembly(), resource).GetWrapOrEmpty();
            return texture;
        }
        private static void MissionDetails(CosmicHelper.CosmicInfo mission)
        {
            float scale = ImGuiHelpers.GlobalScale;
            Vector2 size = new Vector2(24 * scale, 24 * scale);

            void ItemInfo(uint itemId, uint amount)
            {
                if (amount != 0)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    if (ExcelHelper.ItemSheet.TryGetRow(itemId, out var itemSheet))
                    {
                        var iconId = (int)itemSheet.Icon;
                        if (Svc.Texture.TryGetFromGameIcon(iconId, out var iconTexture))
                        {
                            ImGui_Ice.ImageButtonWithText(iconTexture.GetWrapOrEmpty(), $"{itemSheet.Name}", $"{itemSheet.Name}", size);
                        }
                    }

                    ImGui.TableNextColumn();
                    ImGui.AlignTextToFramePadding();
                    ImGui.Text($"{amount:N0}");
                }
            }

            void ScoreInfo(TurninState state, string label, uint score)
            {
                var texture = TrophyIcon(state);
                if (score != 0)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui_Ice.ImageButtonWithText(texture, label, label, size);

                    ImGui.TableNextColumn();
                    ImGui.AlignTextToFramePadding();
                    ImGui.Text($"{score:N0}");
                }
            }

            void RelicInfo()
            {
                var exps = mission.RelicXpInfo
                    .Where(x => x.Value != 0)
                    .OrderBy(x => x.Key)
                    .ToList();

                if (exps.Count != 0)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui.Text($"미션 경험치");

                    ImGui.TableNextColumn();
                    for (int i = 0; i < exps.Count; i++)
                    {
                        var (tier, value) = (exps[i].Key, exps[i].Value);

                        Vector4 pillColor = tier switch
                        {
                            1 => new Vector4(0.9f, 0.8f, 0.1f, 0.8f), // I   - Yellow
                            2 => new Vector4(0.9f, 0.5f, 0.1f, 0.8f), // II  - Orange
                            3 => new Vector4(0.8f, 0.2f, 0.2f, 0.8f), // III - Red
                            4 => new Vector4(0.6f, 0.2f, 0.8f, 0.8f), // IV  - Purple
                            5 => new Vector4(0.2f, 0.4f, 0.9f, 0.8f), // V   - Blue
                            6 => new Vector4(0.4f, 0.8f, 1.0f, 0.8f), // VI  - Light Blue
                            7 => new Vector4(0.2f, 0.8f, 0.3f, 0.8f), // VII - Green
                            _ => new Vector4(0.5f, 0.5f, 0.5f, 0.8f),
                        };

                        string roman = tier switch
                        {
                            1 => "I",
                            2 => "II",
                            3 => "III",
                            4 => "IV",
                            5 => "V",
                            6 => "VI",
                            7 => "VII",
                            _ => "?"
                        };


                        using (ImRaii.PushColor(ImGuiCol.Button, pillColor)
                                     .Push(ImGuiCol.ButtonHovered, pillColor with { W = 1.0f })
                                     .Push(ImGuiCol.ButtonActive, pillColor))
                        {
                            ImGui.SmallButton($"{roman}:{value}##exp{tier}");
                        }

                        if (i < exps.Count - 1)
                            ImGui.SameLine();
                    }
                }
            }

            if (ImGui.BeginTable("Detailed Mission Info", 2, ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders))
            {
                ImGui.TableSetupColumn("이름");
                ImGui.TableSetupColumn("정보");

                // Cosmocredits
                ItemInfo(45690, mission.CosmoCredit);

                // Planetary Credit
                if (CosmicMoonRegistry.TryGetPlanetCreditItemId(mission.TerritoryId, out var planetCreditId))
                {
                    ItemInfo(planetCreditId, mission.LunarCredit);
                }

                if (CosmicMoonRegistry.TryGetDronebit(mission.TerritoryId, out var dronebitId))
                {
                    ItemInfo(dronebitId.creditId, mission.DronebitReward);
                }

                if (CosmicMoonRegistry.TokenIds.TryGetValue(mission.TerritoryId, out var tokenId))
                {
                    ItemInfo(tokenId.tokenId, mission.TokenItemAmount);
                }

                RelicInfo();

                ScoreInfo(TurninState.Gold, "클래스 점수", mission.ClassScore);

                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.AlignTextToFramePadding();
                ImGui.Text($"직업");

                ImGui.TableNextColumn();
                ImGui_Ice.DrawJobIconButton("직업", mission.Jobs);

                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.AlignTextToFramePadding();
                ImGui.Text($"완료:");

                ImGui.TableNextColumn();
                ImGui_Ice.CompletionStatusIcon(mission);

                ScoreInfo(TurninState.Bronze, "브론즈 요건", mission.BronzeScore);
                ScoreInfo(TurninState.Silver, "실버 요건", mission.SilverScore);
                ScoreInfo(TurninState.Gold, "골드 요건", mission.GoldScore);

                if (mission.MarkerId != 0)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui.Text("채집 구역");

                    ImGui.TableNextColumn();

                    ImGui.PushFont(UiBuilder.IconFont);
                    ImGui.Text(FontAwesomeIcon.Flag.ToIconString());
                    ImGui.PopFont();
                    if (ImGui.IsItemClicked())
                    {
                        Utils.SetGatheringRing(mission.TerritoryId, (int)mission.MapPosition.X, (int)mission.MapPosition.Y, mission.Radius, mission.Name);
                    }
                }

                if (GatheringUtil.CriticalSpots.TryGetValue(mission.Critical_MapKey, out var criticalInfo))
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui.Text("크리티컬 지역");

                    ImGui.TableNextColumn();
                    ImGuiEx.Icon(FontAwesomeIcon.Flag);
                    if (ImGui.IsItemClicked())
                    {
                        Utils.SetFlagForNPC(mission.TerritoryId, criticalInfo.X, criticalInfo.Y);
                    }
                }

                if (mission.TemporaryAction.ActionId != 0)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui.Text("미션 스킬");

                    ImGui.TableNextColumn();
                    ImGui_Ice.ImageButtonWithText(mission.TemporaryAction.Icon.GetWrapOrEmpty(), $"{mission.TemporaryAction.Name}", "tempAction", size);
                    if (ImGui.IsItemHovered() && mission.TemporaryAction.UseAmount != 0)
                    {
                        ImGui.SetTooltip($"최대 사용: {mission.TemporaryAction.UseAmount}");
                    }
                }

                if (mission.Supplies.Count > 0)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui.AlignTextToFramePadding();
                    ImGui.Text("공급 아이템");

                    ImGui.TableNextColumn();
                    for (int i = 0; i < mission.Supplies.Count(); i++)
                    {
                        var supply = mission.Supplies[i];
                        ImGui_Ice.ImageButtonWithText(supply.Icon.GetWrapOrEmpty(), $"{supply.Count:N0}", "Supplyitem", size);
                        if (ImGui.IsItemHovered())
                        {
                            ImGui.BeginTooltip();
                            ImGui.Text($"아이템 ID: {supply.ItemId}");
                            ImGui.Text($"이름: {supply.Name}");
                            ImGui.EndTooltip();
                        }
                        if (i+1 < mission.Supplies.Count())
                        {
                            ImGui.SameLine();
                            ImGui.Text(" | ");
                            ImGui.SameLine();
                        }
                    }
                }

                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.AlignTextToFramePadding();
                ImGui.Text($"메모 [호버하여 보기]");

                ImGui.TableNextColumn();
                var HasSPM = mission.BestSPM.SPM > 0;
                var HasSequence = mission.SequenceMissions_Next.Count() > 0 || mission.SequenceMissions_Previous.Count() > 0;
                var HasUnlockable = mission.MissionUnlock.Count() > 0;

                if (HasSPM)
                {
                    ImGuiEx.IconButton(FontAwesomeIcon.Trophy);
                    if (ImGui.IsItemHovered())
                    {
                        ImGui.BeginTooltip();
                        ImGui.Text($"평균 SPM: {mission.BestSPM.SPM:N2}");
                        ImGui.Text($"{mission.BestSPM.NoteInfo}");
                        ImGui.EndTooltip();
                    }
                }
                if (HasSequence)
                {
                    if (HasSPM)
                        ImGui.SameLine();

                    ImGuiEx.IconButton(FontAwesomeIcon.ListOl);
                    if (ImGui.IsItemHovered())
                    {
                        ImGui.BeginTooltip();
                        if (mission.SequenceMissions_Next.Count() > 0)
                        {
                            ImGui.Text("다음 시퀀스:");
                            foreach (var missionSeq in mission.SequenceMissions_Next)
                            {
                                var seqInfo = CosmicHelper.SheetMissionDict[missionSeq];
                                ImGui.Text($"[{missionSeq}] {seqInfo.Name}");
                            }
                        }
                        if (mission.SequenceMissions_Previous.Count() > 0)
                        {
                            ImGui.Text("이전 시퀀스:");
                            foreach (var missionSeq in mission.SequenceMissions_Previous)
                            {
                                var seqInfo = CosmicHelper.SheetMissionDict[missionSeq];
                                ImGui.Text($"[{missionSeq}] {seqInfo.Name}");
                            }
                        }
                        ImGui.EndTooltip();
                    }
                }
                if (HasUnlockable)
                {
                    if (HasSPM || HasSequence)
                    {
                        ImGui.SameLine();
                    }
                    if (Svc.Texture.GetFromGame("ui/uld/WKSMission_hr1.tex") is { } tex)
                    {
                        var frameHeight = ImGui.GetFrameHeight();
                        if (tex.TryGetWrap(out var wrap, out var exc))
                        {
                            ImGui.ImageButton(wrap.Handle, size, new Vector2(0.2347f, 0.3500f), new Vector2(0.2959f, 0.6500f));
                        }
                    }
                    if (ImGui.IsItemHovered())
                    {
                        ImGui.BeginTooltip();
                        ImGui.Text("이 미션을 수행하려면 다음 미션에서 골드 등급을 획득해야 합니다");
                        foreach (var missionUnlock in mission.MissionUnlock)
                        {
                            ImGui_Ice.CompletionStatusIcon(CosmicHelper.SheetMissionDict[missionUnlock]);
                            ImGui.SameLine();
                            ImGui.Text($"[{mission}] - {CosmicHelper.SheetMissionDict[missionUnlock].Name}");
                        }
                        ImGui.EndTooltip();
                    }
                }
                if (CosmicMissionLists.QuickLevelList.Contains(SelectedMission))
                {
                    ImGuiEx.IconButton(FontAwesomeIcon.Leaf);
                    if (ImGui.IsItemHovered())
                    {
                        ImGui.SetTooltip("레벨업 모드 미션");
                    }
                }

                ImGui.EndTable();
            }

            if (mission.ExpModifier_3 != 0)
            {
                if (ImGui.BeginTable("Exp Rewards", 2, ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders))
                {
                    ImGui.TableSetupColumn("직업 경험치");
                    ImGui.TableSetupColumn("레벨 %");

                    ImGui.TableHeadersRow();

                    if (mission.ExpModifier_1 != 0)
                    {
                        ImGui.TableNextRow();
                        ImGui.TableSetColumnIndex(0);
                        ImGui.Text("Lv. 10-49");

                        ImGui.TableNextColumn();
                        ImGui.Text($"{mission.ExpModifier_1}%");
                    }

                    if (mission.ExpModifier_2 != 0)
                    {
                        ImGui.TableNextRow();
                        ImGui.TableSetColumnIndex(0);
                        ImGui.Text("Lv. 50-89");

                        ImGui.TableNextColumn();
                        ImGui.Text($"{mission.ExpModifier_2}%");
                    }

                    if (mission.ExpModifier_3 != 0)
                    {
                        ImGui.TableNextRow();
                        ImGui.TableSetColumnIndex(0);
                        ImGui.Text("Lv. 90-99");

                        ImGui.TableNextColumn();
                        ImGui.Text($"{mission.ExpModifier_3}%");
                    }

                    ImGui.EndTable();
                }
            }

            ImGui.Text("미션 속성");
            if (mission.Attributes == MissionAttributes.None)
            {
                ImGui.Text("없음");
                return;
            }
            else
            {
                foreach (MissionAttributes flag in Enum.GetValues<MissionAttributes>())
                {
                    if (flag != MissionAttributes.None && mission.Attributes.HasFlag(flag))
                    {
                        ImGui.Text($"{EnumNameConverter(flag)}");
                    }
                }
            }
        }
        private static void CraftDetails(CosmicHelper.CosmicInfo mission)
        {
            if (mission.Crafts_Main.Count > 0)
            {
                CosmicHelper.CrafterManagement(mission, SelectedMission);
            }
        }
        private static void StatInfo(CosmicHelper.CosmicInfo missionInfo)
        {
            if (C.MissionConfig.TryGetValue(SelectedMission, out var config))
            {
                bool allowDelete = (ImGui.IsKeyDown(ImGuiKey.LeftShift) || ImGui.IsKeyDown(ImGuiKey.RightShift)) && (ImGui.IsKeyDown(ImGuiKey.LeftCtrl) || ImGui.IsKeyDown(ImGuiKey.RightCtrl));

                using (ImRaii.Disabled(!allowDelete))
                {
                    if (ImGui.Button("통계 초기화"))
                    {
                        P.MissionTimer.ResetTimers(SelectedMission);
                    }
                }
                if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                {
                    ImGui.BeginTooltip();
                    ImGui.Text("Shift + Control 유지");
                    ImGui.EndTooltip();
                }

                if (config.TurninRecords.Count > 0)
                {
                    ImGui.Text($"최고 기록: {TimeSpan.FromSeconds(config.BestTimeOverall()):mm\\:ss\\.ff}");
                    ImGui.Text($"평균 기록: {TimeSpan.FromSeconds(config.AverageTime()):mm\\:ss\\.ff}");
                }
                else
                {
                    ImGui.Text("최고 기록: --:--:--");
                    ImGui.Text("평균 기록: --:--:--");
                }

                ImGui.Text($"완료 횟수: {config.TotalCompletions}");
                ImGui.Text($"시도 횟수: {config.TotalAttempts}");

                var baseScore = missionInfo.ClassScore;
                var comsoCredit = missionInfo.CosmoCredit;
                var planetCredit = missionInfo.LunarCredit;

                ImGui.Separator();
                ImGui.Text("시간당 예상 점수:");
                ImGui.SameLine();
                ImGui.TextDisabled("?");
                if (ImGui.IsItemHovered())
                {
                    ImGui.BeginTooltip();
                    ImGui.Text("다음 사항을 가정합니다:");
                    ImGui.Text("1: 항상 원하는 미션을 받을 수 있는 완벽한 운");
                    ImGui.Text("2: 매번 기준 시간을 충족");
                    ImGui.Text("이것은 평균 기록에 기반합니다.\n" +
                               "따라서 타이밍을 익히기 위해 몇 번 실행해 보세요");
                    ImGui.EndTooltip();
                }
                if (ImGui.BeginTable("Score Info: External Details", 5, ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.RowBg | ImGuiTableFlags.Borders))
                {
                    foreach (var entry in missionInfo.ScoreInfo().Where(x => x.Value.Score != 0))
                    {
                        ImGui.TableNextRow();
                        ImGui.TableSetColumnIndex(0);
                        ImGui.Text($"{entry.Key} [{entry.Value.Completions:N0}]");

                        ImGui.TableNextColumn();
                        ImGui.Text($"{entry.Value.Score:N2}");

                        ImGui.TableNextColumn();
                        ImGui.Text($"{entry.Value.Cosmocredit:N2}");

                        ImGui.TableNextColumn();
                        ImGui.Text($"{entry.Value.PlanetCredits:N2}");

                        ImGui.TableNextColumn();
                        string tokens = entry.Value.Tokens > 0 ? $"{entry.Value.Tokens:N2}" : "-";
                        ImGui.Text(tokens);
                    }

                    ImGui.EndTable();
                }
                if (config.TotalCompletions != 0)
                {
                    if (ImGui.BeginChild("Mission Timers", ImGui.GetContentRegionAvail()))
                    {
                        // Group records by state, preserving enum order
                        var recordsByState = config.TurninRecords
                            .GroupBy(r => r.State)
                            .OrderBy(g => (int)g.Key)
                            .ToList();

                        if (ImGui.BeginTabBar("Completion Stats"))
                        {
                            // "All" tab always shown if there are any records
                            if (ImGui.BeginTabItem("전체"))
                            {
                                DrawTurninTable(config.TurninRecords);
                                ImGui.EndTabItem();
                            }

                            // One tab per state that has at least one record
                            foreach (var group in recordsByState)
                            {
                                var label = group.Key.ToString();
                                if (ImGui.BeginTabItem(label))
                                {
                                    DrawTurninTable(group.ToList());
                                    ImGui.EndTabItem();
                                }
                            }

                            ImGui.EndTabBar();
                        }
                    }
                    ImGui.EndChild();
                }
            }
        }
        public static string EnumNameConverter(MissionAttributes attribute)
        {
            return attribute switch
            {
                MissionAttributes.Craft => "Crafting",
                MissionAttributes.Gather => "Gathering",
                MissionAttributes.Fish => "낚시",
                MissionAttributes.Limited => "제한된 공급품",
                MissionAttributes.Collectables => "수집품",
                MissionAttributes.ReducedItems => "감소 가능한 아이템",
                MissionAttributes.ExpertCraft => "전문 제작",
                MissionAttributes.Score_TimeRemaining => "시간 제한 점수",
                MissionAttributes.Score_Chain => "연쇄 채집 점수",
                MissionAttributes.Score_Boon => "채집 보너스 점수",
                MissionAttributes.Score_LargestSize => "최대 물고기 점수",
                MissionAttributes.Score_Variety => "필요 물고기 종류",
                MissionAttributes.Score_MinimumScore => "필요 미션 점수",
                MissionAttributes.Critical => "중요 미션",
                MissionAttributes.ProvisionalTimed => "필요 시간",
                MissionAttributes.ProvisionalWeather => "필요 날씨",
                MissionAttributes.ProvisionalSequential => "연속 미션 필요",
                _ => attribute.ToString()
            };
        }
        private  static void DrawTurninTable(List<TurninData> records)
        {
            if (!ImGui.BeginTable("TurninTable", 2, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingFixedFit)) 
                return;

            ImGui.TableSetupScrollFreeze(0, 1);
            ImGui.TableSetupColumn("시간");
            ImGui.TableSetupColumn("상태", ImGuiTableColumnFlags.WidthStretch, 100f);
            ImGui.TableHeadersRow();

            foreach (var record in records)
            {
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.TextUnformatted($"{TimeSpan.FromSeconds(record.Time):mm\\:ss\\.ff}");
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(record.State.ToString());
            }

            ImGui.EndTable();
        }
    }
}
