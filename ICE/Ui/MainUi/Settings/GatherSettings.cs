using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using ICE.Utilities.Cosmic_Helper;
using ICE.Utilities.GatheringHelper;
using ICE.Utilities.ImGuiTools;
using Lumina.Excel.Sheets;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static ICE.ConfigFiles.Config;

namespace ICE.Ui.MainUi.Settings
{
    internal class GatherSettings
    {
        public enum MissionKinds
        {
            LimitedNodes,
            GatherX,
            TimeAttack,
            Chain_Scoring,
            Boon_Scoring,
            Chain_Boon,
            DualClass,
            GreaterReach_GatherX,
            GreaterReach_Boon,
            GreaterReach_Chain,
            GreaterReach_Boon_Chain,
        }

        private static string newProfileName = "";
        private static string[] MissionTypes = 
        [
            "제한 노드",
            "채집 x 수량",
            "타임 어택",
            "체인 스코어링",
            "추가 획득 점수",
            "체인 + 추가 획득 점수",
            "듀얼 클래스",
            "그레이트 리치 [채집 X]",
            "확장 범위 [추가 획득]",
            "그레이트 리치 [체인]",
            "확장 범위 [추가 획득 + 체인]",
        ];
        private static readonly string[] RankLabels = ["전체 미션", "D 이상", "C 이상", "B 이상", "A 이상", "EX 이상", "EX+ 전용"];
        private static MissionKinds _selectedMission = MissionKinds.LimitedNodes;

        private static readonly string PROFILE_PREFIX = "IceGatherProfile_";

        public static string ExportGatherProfile(int profileId)
        {
            if (!C.GatherProfiles.TryGetValue(profileId, out var profile))
                return string.Empty;

            var json = JsonSerializer.Serialize(profile, new JsonSerializerOptions
            {
                WriteIndented = false
            });

            var bytes = Encoding.UTF8.GetBytes(json);
            var base64 = Convert.ToBase64String(bytes);

            return PROFILE_PREFIX + base64;
        }
        public static bool ImportGatherProfile(string importString, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                // Check for and remove the prefix
                if (!importString.StartsWith(PROFILE_PREFIX))
                {
                    errorMessage = "잘못된 가져오기 문자열: 접두사 누락";
                    return false;
                }

                var base64String = importString.Substring(PROFILE_PREFIX.Length);

                var bytes = Convert.FromBase64String(base64String);
                var json = Encoding.UTF8.GetString(bytes);

                var profile = JsonSerializer.Deserialize<GatherProfile>(json);
                if (profile == null)
                {
                    errorMessage = "프로파일 역직렬화 실패";
                    return false;
                }

                // Get the next available ID
                int nextId = C.GatherProfiles.Keys.Count > 0
                    ? C.GatherProfiles.Keys.Max() + 1
                    : 0;

                profile.Id = nextId;
                C.GatherProfiles[nextId] = profile;

                // Save the configuration
                C.Save();

                return true;
            }
            catch (FormatException)
            {
                errorMessage = "잘못된 가져오기 문자열: 유효하지 않은 base64";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"가져오기 실패: {ex.Message}";
                return false;
            }
        }
        public static bool InitialSetupProfile(string importString, MissionKinds type, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                if (!importString.StartsWith(PROFILE_PREFIX))
                {
                    errorMessage = "잘못된 가져오기 문자열: 접두사 누락";
                    return false;
                }

                var base64String = importString.Substring(PROFILE_PREFIX.Length);
                var bytes = Convert.FromBase64String(base64String);
                var json = Encoding.UTF8.GetString(bytes);

                var profile = JsonSerializer.Deserialize<GatherProfile>(json);
                if (profile == null)
                {
                    errorMessage = "프로파일 역직렬화 실패";
                    return false;
                }

                int nextId = C.GatherProfiles.Keys.Count > 0
                    ? C.GatherProfiles.Keys.Max() + 1
                    : 0;

                profile.Id = nextId;
                C.GatherProfiles[nextId] = profile;

                foreach (var mission in C.MissionConfig)
                {
                    if (!CosmicHelper.SheetMissionDict.TryGetValue(mission.Key, out var missionDict))
                        continue;

                    var attrs = missionDict.Attributes;
                    if (!attrs.HasFlag(MissionAttributes.Gather))
                        continue;
                    if (attrs.HasFlag(MissionAttributes.Collectables) || attrs.HasFlag(MissionAttributes.ReducedItems))
                        continue;

                    if (GetMissionKind(attrs) == type)
                        mission.Value.GProfileId = nextId;
                }

                return true;
            }
            catch (FormatException)
            {
                errorMessage = "잘못된 가져오기 문자열: 유효하지 않은 base64";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"가져오기 실패: {ex.Message}";
                return false;
            }
        }
        private static Dictionary<uint, string> Foods = new();

        public static void Draw()
        {
            int maxGp = 1200;

            bool SelfSpiritbondGather = C.SelfSpiritbondGather;
            if (ImGui.Checkbox("채집 시 영혼결합 추출", ref SelfSpiritbondGather))
            {
                if (C.SelfSpiritbondGather != SelfSpiritbondGather)
                {
                    C.SelfSpiritbondGather = SelfSpiritbondGather;
                    C.Save();
                }
            }
            ImGuiEx.HelpMarker("이 기능을 활성화하면 판도라의 코디알 기능이 자동 일시정지되지 않습니다.");

            bool AutoCordial = C.AutoCordial;
            if (ImGui.Checkbox("자동 코디알", ref AutoCordial))
            {
                C.AutoCordial = AutoCordial;
                C.Save();
            }
            ImGuiEx.HelpMarker("ICE 사용 중에만 작동하며 수동 모드에서는 작동하지 않습니다\n" +
                               "달에 있을 때에도 판도라 코디알 사용을 일시정지합니다");
            if (ImGui.CollapsingHeader("코디알 설정"))
            {
                int cordialMinRank = C.CordialMinRank;
                ImGui.SetNextItemWidth(150);
                if (ImGui.Combo("코디알 사용 최소 미션 랭크", ref cordialMinRank, RankLabels, RankLabels.Length))
                {
                    C.CordialMinRank = cordialMinRank;
                    C.Save();
                }

                bool InverseCordialPrio = C.inverseCordialPrio;
                bool PreventOvercap = C.PreventOvercap;
                int CordialMinGp = C.CordialMinGp;

                if (ImGui.Checkbox("우선순위 역전 (물대기 -> 일반 -> 고급)", ref InverseCordialPrio))
                {
                    C.inverseCordialPrio = InverseCordialPrio;
                    C.Save();
                }
                if (ImGui.Checkbox("과잉 방지", ref PreventOvercap))
                {
                    C.PreventOvercap = PreventOvercap;
                    C.Save();
                }
                ImGui.SetNextItemWidth(200);
                if (ImGui.SliderInt("다음 GP 미만일 때 코디알 사용", ref CordialMinGp, 0, maxGp))
                {
                    C.CordialMinGp = CordialMinGp;
                    C.SaveDebounced();
                }
                ImGui.SameLine();
                ImGuiEx.HelpMarker("코디알을 사용하기 전까지 가질 수 있는 최소 GP는 얼마인가요?\n" +
                                   "0으로 설정하면 활성화되어 있더라도 코디알을 절대 사용하지 않습니다 (0 GP를 가질 수 없기 때문이죠)");
            }

            if (ImGui.CollapsingHeader("음식 설정"))
            {
                int foodMinRank = C.FoodMinRank;
                ImGui.SetNextItemWidth(150);
                if (ImGui.Combo("음식 사용 최소 미션 랭크", ref foodMinRank, RankLabels, RankLabels.Length))
                {
                    C.FoodMinRank = foodMinRank;
                    C.Save();
                }

                bool useFood = C.UseGatheringFood;
                if (ImGui.Checkbox("채집 미션에서 음식 사용", ref useFood))
                {
                    C.UseGatheringFood = useFood;
                    C.Save();
                }

                if (ImGui.Button("채집 음식 선택"))
                {
                    foreach (var item in ConsumableInfo.GatherFood)
                    {
                        if (PlayerHelper.GetItemCount(item.Id, out var count) && count > 0)
                            Foods[item.Id] = item.Name;
                    }

                    ImGui.OpenPopup("Food Selection");
                }
                ImGui.SameLine();
                if (C.GatheringFood == 0)
                {
                    ImGui.Text("음식이 선택되지 않았습니다");
                }
                else
                {
                    var itemName = Svc.Data.GetExcelSheet<Item>().Where(x => x.RowId == C.GatheringFood).FirstOrDefault().Name.ToString();
                    ImGui.Text($"{itemName}");
                }

                if (ImGui.BeginPopup("Food Selection"))
                {
                    if (ImGui.BeginTable("Food Item Selection", 2, ImGuiTableFlags.RowBg))
                    {
                        ImGui.TableSetupColumn("음식 아이템");
                        ImGui.TableSetupColumn("수량");

                        // First Column, pretty much giving an option for "None" if they want none
                        ImGui.TableNextRow();
                        ImGui.TableSetColumnIndex(0);
                        if (ImGui.Selectable("채집 음식 사용 안 함"))
                        {
                            C.GatheringFood = 0;
                            C.Save();
                            ImGui.CloseCurrentPopup();
                        }

                        foreach (var item in Foods)
                        {
                            ImGui.TableNextRow();
                            ImGui.PushID(item.Key);

                            ImGui.TableSetColumnIndex(0);
                            if (ImGui.Selectable($"{item.Value}"))
                            {
                                C.GatheringFood = item.Key;
                                C.Save();

                                ImGui.CloseCurrentPopup();
                            }

                            ImGui.TableNextColumn();
                            PlayerHelper.GetItemCount(item.Key, out var count);
                            if (ImGui.Selectable($"x {count}"))
                            {
                                C.GatheringFood = item.Key;
                                C.Save();

                                ImGui.CloseCurrentPopup();
                            }
                        }

                        ImGui.EndTable();
                    }

                    ImGui.EndPopup();
                }
            }

            bool selfGather = C.Gather_NoNav;
            if (ImGui.Checkbox("채집 노드 간 경로 탐색 비활성화", ref selfGather))
            {
                C.Gather_NoNav = selfGather;
                C.SaveDebounced();
            }
            ImGui.SameLine();
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "미션 진행 중 노드 간 경로 탐색을 비활성화합니다\n" +
                "미션 간 스킬/채집 행동/분해 자동화는 여전히 허용합니다\n" +
                "이것은 매우 실험적인 베타 버전이므로 문제가 있을 수 있습니다\n" +
                "이것을 활성화한 후 \"왜 작동하지 않나요?\"라고 묻는다면 쿠스훌루의 이름으로 맹세합니다" +
                "그림자 영역에서 BAN 처리됩니다.");

            ImGui.Separator();

            if (ImGui.BeginTable("Gathering Profile Settings", 2, ImGuiTableFlags.SizingFixedFit))
            {
                ImGui.TableSetupColumn("프로필 선택");
                ImGui.TableSetupColumn("채집 설정");

                // 1st Row, technically only really used for the gather profile name creator
                ImGui.TableNextRow();

                ImGui.TableSetColumnIndex(0);
                ImGui.SetNextItemWidth(200);
                ImGui.InputText("새 프로필 이름", ref newProfileName, 64);
                using (ImRaii.Disabled(newProfileName == ""))
                {
                    if (ImGui.Button("프로필 추가") && !string.IsNullOrWhiteSpace(newProfileName))
                    {
                        var newId = C.GatherProfiles.Keys.Max() + 1;
                        C.GatherProfiles[newId] = new()
                        {
                            Name = newProfileName,
                        };
                        C.Save();
                        newProfileName = "";
                    }
                }

                // 2nd Row, Actually profile selector
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);

                #region Profile Selection

                ImGui.Text("채집 프로필");

                bool canDelete = C.GatherProfiles.Count > 1 && C.SelectedGatherIndex != 0;
                using (ImRaii.Disabled(!canDelete))
                {
                    if (ImGui.Button("선택된 프로필 삭제"))
                    {
                        int deletedId = C.SelectedGatherIndex;

                        // Don't allow deleting the default profile
                        if (deletedId == 0)
                        {
                            return;
                        }

                        // Remove the profile
                        C.GatherProfiles.Remove(deletedId);

                        // Update all missions using this GatherSettingId
                        foreach (var mission in C.MissionConfig)
                        {
                            if (mission.Value.GProfileId == deletedId)
                            {
                                mission.Value.GProfileId = 0; // fallback to default
                            }
                        }

                        // Clamp the selected index and save
                        C.SelectedGatherIndex = 0;
                        C.Save();
                    }
                }

                if (ImGui.BeginChild("GatherProfileChild", new Vector2(300, ImGui.GetTextLineHeightWithSpacing() * 5 + 10), true))
                {
                    foreach (var profile in C.GatherProfiles)
                    {
                        var id = profile.Key;
                        bool isSelected = C.SelectedGatherIndex == id;
                        if (ImGui.Selectable($"{profile.Value.Name}##{profile.Value.Name}_{id}", isSelected))
                        {
                            C.SelectedGatherIndex = id;
                            C.Save();
                        }

                        if (isSelected)
                            ImGui.SetItemDefaultFocus();
                    }
                }
                ImGui.EndChild();

                if (!C.GatherProfiles.TryGetValue(C.SelectedGatherIndex, out var entry))
                {
                    // We've somehow gotten a variable that is outside the normal index, so going to just reset it back to 0
                    C.SelectedGatherIndex = 0;
                    C.SaveDebounced();
                }

                var missionIndex = (int)_selectedMission;
                if (ImGui.Combo("미션 유형", ref missionIndex, MissionTypes, MissionTypes.Length))
                    _selectedMission = (MissionKinds)missionIndex;
                if (ImGui.Button("미션 유형에 적용"))
                {
                    foreach (var mission in C.MissionConfig)
                    {
                        if (!CosmicHelper.SheetMissionDict.TryGetValue(mission.Key, out var missionDict))
                            continue;

                        var attrs = missionDict.Attributes;
                        if (!attrs.HasFlag(MissionAttributes.Gather))
                            continue;
                        if (attrs.HasFlag(MissionAttributes.Collectables) || attrs.HasFlag(MissionAttributes.ReducedItems))
                            continue;

                        if (GetMissionKind(attrs) == _selectedMission)
                            mission.Value.GProfileId = entry.Id;
                    }

                    C.Save();
                }

                #endregion

                #region Profile Editor

                ImGui.TableNextColumn();
                #region Minimum GP + Dual Class Info

                int minGP = entry.MinimumGp;
                ImGui.SetNextItemWidth(100);
                if (ImGui.SliderInt("미션 시작 최소 GP", ref minGP, -1, maxGp))
                {
                    entry.MinimumGp = minGP;
                    C.SaveDebounced();
                }

                ImGui.Text("듀얼 크래프트 수량이 어디로 갔나요?");
                ImGui.SameLine();
                ImGui.Dummy(new(5, 0));
                ImGui.SameLine();
                ImGui.TextDisabled("?");
                if (ImGui.IsItemHovered())
                {
                    ImGui.SetNextWindowSize(new(400.0f, 0.0f)); // Fixed width, auto height
                    ImGui.BeginTooltip();

                    ImGui.TextWrapped("짧은 답: 이제 내장되어 있습니다\n" +
                     "긴 답: 솔직히 이 시스템 자체가 번거로웠습니다. 그리고 2번째 달로 넘어가면서 듀얼 크래프트 미션을 더 이상 진행하지 않기로 결정한 스쿼어에이스를 고려해, 점수 시스템에 통합하는 것이 더 낫다고 생각했습니다. 실제로 필요한 것은:\n" +
                     "금: 3개\n" +
                     "은: 2개\n" +
                     "동: 1개\n" +
                     "이 기준을 충족할 수 있도록 합니다. 그리고 첫 시도에 실패하더라도 계속 수집됩니다. 또한, 이로 인해 ... 4개의 미션에 대해 어선 프로파일 관리를 걱정할 필요가 없게 되었습니다. 제 눈에는 약간 중복되어 보였습니다.\n" +
                     "이제 이렇게 작동합니다. 제출 옵션(금/모두 동일하게 작동)을 선택하면 필요한 양까지 수집한 뒤 준비가 되면 제출됩니다. \n" +
                     "이제 아무도 27개를 제작하라고 말하지 마세요. 그만하세요. 제작이라고 했잖아요 (╯°Д°)╯︵/(.□ . \\\\)");
                    ImGui.EndTooltip();
                }

                #endregion

                #region Boon Increase 2

                if (ImGui.CollapsingHeader("선구자의 | 산악인의 선물 2"))
                {
                    string buffName = "BoonIncrease2";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "추가 획득 확률에 30% 버프를 적용합니다.";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }

                    ImGui.PopID();
                }

                #endregion

                #region Boon Increase 1

                if (ImGui.CollapsingHeader("선구자의 | 산악인의 선물 1"))
                {
                    string buffName = "BoonIncrease1";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "추가 획득 확률에 10% 버프를 적용합니다.";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Nophica's / Nald'thal's Tidings

                if (ImGui.CollapsingHeader("노피카의 / 날드탈의 소식 버프"))
                {
                    string buffName = "Tidings";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "수집가의 추가 획득에서 아이템 획득량을 1 증가시킵니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Blessed / Kings Yield II

                if (ImGui.CollapsingHeader("축복 / 왕의 수확 II"))
                {
                    string buffName = "YieldII";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minUsableDurability = entry.GatherBuffs.Buffs[buffName].MinUsableDurability;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "채집 시 획득하는 아이템 수를 2개 증가시킵니다\n" +
                                        "수확 노드의 내구도가 최대일 때만 적용됩니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용을 위한 노드 내구도", ref minUsableDurability, 0, 8))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinUsableDurability = minUsableDurability;
                        C.SaveDebounced();
                    }
                    ImGui_Ice.IconWithTooltip(Dalamud.Interface.FontAwesomeIcon.InfoCircle,
                        "이 액션이 활성화되기 전 노드가 가질 수 있는 최소 내구도는 얼마인가요?\n" +
                        "주로 내구도 회복을 연쇄적으로 사용할 수 있는 미션에 사용됩니다");

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Blessed / Kings Yield I

                if (ImGui.CollapsingHeader("축복 / 왕의 수확 I"))
                {
                    string buffName = "YieldI";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minUsableDurability = entry.GatherBuffs.Buffs[buffName].MinUsableDurability;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "채집 시 획득하는 아이템 수를 1개 증가시킵니다\n" +
                                        "수확 노드의 내구도가 최대일 때만 적용됩니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용을 위한 노드 내구도", ref minUsableDurability, 0, 8))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinUsableDurability = minUsableDurability;
                        C.SaveDebounced();
                    }
                    ImGui_Ice.IconWithTooltip(Dalamud.Interface.FontAwesomeIcon.InfoCircle,
                        "이 액션이 활성화되기 전 노드가 가질 수 있는 최소 내구도는 얼마인가요?\n" +
                        "주로 내구도 회복을 연쇄적으로 사용할 수 있는 미션에 사용됩니다");

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Bonus Integrity

                if (ImGui.CollapsingHeader("연륜의 말 / 단단한 이유"))
                {
                    string buffName = "BonusIntegrity";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minUsableDurability = entry.GatherBuffs.Buffs[buffName].MinUsableDurability;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "내구도를 1 증가시킵니다\n" +
                                        "50% 확률로 유레카 모멘트 부여";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용을 위한 최소 노드 내구도", ref minUsableDurability, 0, 8))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinUsableDurability = minUsableDurability;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Bountiful Yield II

                if (ImGui.CollapsingHeader("풍요로운 수확 II / 풍요로운 수확 II"))
                {
                    string buffName = "BountifulYieldII";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "채집 시 획득하는 아이템 수를 2개 증가시킵니다\n" +
                                        "수확 노드의 내구도가 최대일 때만 적용됩니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.Text("최소 수집 아이템 수");
                    ImGui.SameLine();
                    int minItems = entry.GatherBuffs.BountifulMinItem;
                    if (ImGui.DragInt("##MinItemsGather", ref minItems, 1, 2, 4))
                    {
                        entry.GatherBuffs.BountifulMinItem = minItems;
                        C.SaveDebounced();
                    }

                    ImGui.PopID();
                }

                #endregion

                #region Field Mastery (Gather Chance)

                #region Field Mastery III

                if (ImGui.CollapsingHeader("현장 숙련 | 예리한 시야 3"))
                {
                    string buffName = "FieldMasteryIII";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "채집 성공률을 50% 증가시킵니다\n" +
                                        "참고: 여러 개를 활성화할 수 있지만, " +
                                        "100%에 가장 가깝게 도달하는 가장 저렴한 것만 적용됩니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Field Mastery II

                if (ImGui.CollapsingHeader("현장 숙련 | 예리한 시야 2"))
                {
                    string buffName = "FieldMasteryII";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "채집 성공률을 15% 증가시킵니다\n" +
                                        "참고: 여러 개를 활성화할 수 있지만, " +
                                        "100%에 가장 가깝게 도달하는 가장 저렴한 것만 적용됩니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Field Mastery I

                if (ImGui.CollapsingHeader("현장 숙련 | 예리한 시야 I"))
                {
                    string buffName = "FieldMasteryI";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "채집 성공률을 5% 증가시킵니다\n" +
                                        "참고: 여러 개를 활성화할 수 있지만, " +
                                        "100%에 가장 가깝게 도달하는 가장 저렴한 것만 적용됩니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #region Field Mastery [Temp]

                if (ImGui.CollapsingHeader("식물 정복 | 맑은 시야 [임시]"))
                {
                    string buffName = "FieldMasteryTemp";

                    ImGui.PushID(buffName);

                    bool currentlyEnabled = entry.GatherBuffs.Buffs[buffName].Enabled;
                    int minUseGp = entry.GatherBuffs.Buffs[buffName].MinGp;
                    int minActionGp = GatheringUtil.GathActionDict[buffName].RequiredGp;
                    int maxActionUsage = entry.GatherBuffs.Buffs[buffName].MaxUse;
                    string ActionInfo = "채집 성공률을 15% 증가시킵니다\n" +
                                        "일반 필드 마스터와 함께 적용할 수 있지만, 공격당 1회만 적용됩니다";

                    ImGui.Text($"액션 정보: ");
                    ImGuiEx.HelpMarker(ActionInfo);

                    if (ImGui.Checkbox("활성화", ref currentlyEnabled))
                    {
                        entry.GatherBuffs.Buffs[buffName].Enabled = currentlyEnabled;
                        C.Save();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.SliderInt("사용 최소 GP", ref minUseGp, minActionGp, maxGp))
                    {
                        entry.GatherBuffs.Buffs[buffName].MinGp = minUseGp;
                        C.SaveDebounced();
                    }

                    ImGui.SetNextItemWidth(200);
                    if (ImGui.InputInt("최대 사용 횟수", ref maxActionUsage))
                    {
                        entry.GatherBuffs.Buffs[buffName].MaxUse = maxActionUsage;
                        C.SaveDebounced();
                    }
                    ImGuiEx.HelpMarker("무한 사용을 허용하려면 -1로 설정하세요 \n" +
                                       "1-> X로 미션당 최대 사용 횟수 설정");

                    ImGui.PopID();
                }

                #endregion

                #endregion

                #endregion

                ImGui.EndTable();
            }

            ImGui.Separator();
            if (ImGui.Button("선택된 프로파일 복사"))
            {
                string export = ExportGatherProfile(C.SelectedGatherIndex);
                ImGui.SetClipboardText(export);
            }

            if (ImGui.Button("선택된 프로파일 가져오기"))
            {
                string importProfile = ImGui.GetClipboardText();
                string errorMessage = "";
                ImportGatherProfile(importProfile, out errorMessage);
                if (errorMessage != "")
                {
                    IceLogging.Error(errorMessage);
                }
                C.Save();
            }

            ImGui.Dummy(new Vector2(0, 10));

            ImGui.Separator();

            ImGui.Dummy(new Vector2(0, 10));

            using (ImRaii.Disabled(!ImGui.IsKeyDown(ImGuiKey.LeftShift)))
            {
                if (ImGui.Button("채집 프로필 설정"))
                {
                    SetupAllProfiles();

                    C.Save();
                }
            }
            ImGuiEx.HelpMarker("주의하세요:\n" +
                               "이것은 현재 모든 프로파일을 지우고, 제가 각 프로파일에 권장하는 설정을 적용합니다.\n" +
                               "대부분의 분들에게는 괜찮을 것입니다. 이것은 각 프로파일에 무엇을 적용해야 할지 모르는 경우를 위해 준비된 것입니다." +
                               "이것이 괜찮다면 왼쪽 Shift 키를 누른 채 적용하세요");

            using (ImRaii.Disabled(!ImGui.IsKeyDown(ImGuiKey.LeftShift)))
            {
                if (ImGui.Button("낚시 프리셋 초기화"))
                {
                    ResetAllFisherProfiles();
                }
            }
            ImGuiEx.HelpMarker("모든 낚시 프리셋을 기본 내부 설정으로 초기화합니다\n" +
                "적용을 허용하려면 왼쪽 Shift 키를 누르세요");
        }

        private static MissionKinds GetMissionKind(MissionAttributes attrs)
        {
            bool limited = attrs.HasFlag(MissionAttributes.Limited);
            bool timed = attrs.HasFlag(MissionAttributes.Score_TimeRemaining);
            bool chain = attrs.HasFlag(MissionAttributes.Score_Chain);
            bool boon = attrs.HasFlag(MissionAttributes.Score_Boon);
            bool collects = attrs.HasFlag(MissionAttributes.Collectables);
            bool reduced = attrs.HasFlag(MissionAttributes.ReducedItems);
            bool grGatherX = attrs.HasFlag(MissionAttributes.GreaterReach_GatherX);
            bool grBoon = attrs.HasFlag(MissionAttributes.GreaterReach_Boon);
            bool grChain = attrs.HasFlag(MissionAttributes.GreaterReach_Chain);
            bool grBoonCh = attrs.HasFlag(MissionAttributes.GreaterReach_Boon_Chain);

            if (grBoonCh) return MissionKinds.GreaterReach_Boon_Chain;
            if (grChain) return MissionKinds.GreaterReach_Chain;
            if (grBoon) return MissionKinds.GreaterReach_Boon;
            if (grGatherX) return MissionKinds.GreaterReach_GatherX;
            if (limited) return MissionKinds.LimitedNodes;
            if (timed) return MissionKinds.TimeAttack;
            if (chain && boon) return MissionKinds.Chain_Boon;
            if (chain) return MissionKinds.Chain_Scoring;
            if (boon) return MissionKinds.Boon_Scoring;

            // DualClass uses craftMission flag rather than attrs pattern
            if (attrs.HasFlag(MissionAttributes.Craft)) return MissionKinds.DualClass;

            return MissionKinds.GatherX; // fallback: plain gather
        }

        public static void SetupAllProfiles()
        {
            foreach (var profile in C.GatherProfiles)
            {
                if (profile.Key == 0)
                    continue;
                else
                {
                    C.GatherProfiles.Remove(profile.Key);
                    foreach (var mission in C.MissionConfig)
                    {
                        if (mission.Value.GProfileId == profile.Key)
                        {
                            mission.Value.GProfileId = 0; // fallback to default
                        }
                    }
                }
            }

            string timedMissions = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IlRpbWVkIE1pc3Npb25zIiwiTWluaW11bUdwIjoxMDAsIkR1YWxDbGFzc0NyYWZ0QW1vdW50IjoxLCJHYXRoZXJCdWZmcyI6eyJCdWZmcyI6eyJCb29uSW5jcmVhc2UyIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MTAwLCJNYXhVc2UiOi0xfSwiQm9vbkluY3JlYXNlMSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xfSwiVGlkaW5ncyI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjIwMCwiTWF4VXNlIjotMX0sIllpZWxkSUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjUwMCwiTWF4VXNlIjotMX0sIllpZWxkSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjQwMCwiTWF4VXNlIjotMX0sIkJvdW50aWZ1bFlpZWxkSUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvbnVzSW50ZWdyaXR5Ijp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MzAwLCJNYXhVc2UiOi0xfSwiQm9udXNJbnRlZ3JpdHlDaGFuY2UiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyNTAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeVRlbXAiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX19LCJCb3VudGlmdWxNaW5JdGVtIjo0fX0=";
            string limitedMissions = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkxpbWl0ZWQgTm9kZXMiLCJNaW5pbXVtR3AiOjEwMCwiRHVhbENsYXNzQ3JhZnRBbW91bnQiOjEsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvb25JbmNyZWFzZTEiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX0sIlRpZGluZ3MiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyMDAsIk1heFVzZSI6LTF9LCJZaWVsZElJIjp7IkVuYWJsZWQiOnRydWUsIk1pbkdwIjo1MDAsIk1heFVzZSI6LTF9LCJZaWVsZEkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo0MDAsIk1heFVzZSI6LTF9LCJCb3VudGlmdWxZaWVsZElJIjp7IkVuYWJsZWQiOnRydWUsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTF9LCJCb251c0ludGVncml0eSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjMwMCwiTWF4VXNlIjotMX0sIkJvbnVzSW50ZWdyaXR5Q2hhbmNlIjp7IkVuYWJsZWQiOnRydWUsIk1pbkdwIjowLCJNYXhVc2UiOi0xfSwiRmllbGRNYXN0ZXJ5SUlJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MjUwLCJNYXhVc2UiOi0xfSwiRmllbGRNYXN0ZXJ5SUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xfSwiRmllbGRNYXN0ZXJ5VGVtcCI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTF9fSwiQm91bnRpZnVsTWluSXRlbSI6NH19";
            string chainedMissions = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkNoYWluZWQiLCJNaW5pbXVtR3AiOjEwMCwiRHVhbENsYXNzQ3JhZnRBbW91bnQiOjEsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTF9LCJCb29uSW5jcmVhc2UxIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTF9LCJUaWRpbmdzIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MjAwLCJNYXhVc2UiOi0xfSwiWWllbGRJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwMCwiTWF4VXNlIjotMX0sIllpZWxkSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjQwMCwiTWF4VXNlIjotMX0sIkJvdW50aWZ1bFlpZWxkSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTF9LCJCb251c0ludGVncml0eSI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6MzAwLCJNYXhVc2UiOi0xfSwiQm9udXNJbnRlZ3JpdHlDaGFuY2UiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyNTAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeVRlbXAiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX19LCJCb3VudGlmdWxNaW5JdGVtIjo0fX0=";
            string DualClass = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkR1YWwgQ2xhc3MiLCJNaW5pbXVtR3AiOjEwMCwiRHVhbENsYXNzQ3JhZnRBbW91bnQiOjIsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvb25JbmNyZWFzZTEiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xfSwiVGlkaW5ncyI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjIwMCwiTWF4VXNlIjotMX0sIllpZWxkSUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjUwMCwiTWF4VXNlIjotMX0sIllpZWxkSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjQwMCwiTWF4VXNlIjotMX0sIkJvdW50aWZ1bFlpZWxkSUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvbnVzSW50ZWdyaXR5Ijp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MzAwLCJNYXhVc2UiOi0xfSwiQm9udXNJbnRlZ3JpdHlDaGFuY2UiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyNTAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeVRlbXAiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX19LCJCb3VudGlmdWxNaW5JdGVtIjo0fX0=";
            string boonMissions = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkJvb24iLCJNaW5pbXVtR3AiOjEwMCwiRHVhbENsYXNzQ3JhZnRBbW91bnQiOjEsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvb25JbmNyZWFzZTEiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX0sIlRpZGluZ3MiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyMDAsIk1heFVzZSI6LTF9LCJZaWVsZElJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAwLCJNYXhVc2UiOi0xfSwiWWllbGRJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NDAwLCJNYXhVc2UiOi0xfSwiQm91bnRpZnVsWWllbGRJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvbnVzSW50ZWdyaXR5Ijp7IkVuYWJsZWQiOnRydWUsIk1pbkdwIjozMDAsIk1heFVzZSI6LTF9LCJCb251c0ludGVncml0eUNoYW5jZSI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6MCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeUlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjI1MCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeUlJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MTAwLCJNYXhVc2UiOi0xfSwiRmllbGRNYXN0ZXJ5SSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xfSwiRmllbGRNYXN0ZXJ5VGVtcCI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xfX0sIkJvdW50aWZ1bE1pbkl0ZW0iOjR9fQ==";
            string ChainBoonMission = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkNoYWluZWQgXHUwMDJCIEJvb24iLCJNaW5pbXVtR3AiOjEwMCwiRHVhbENsYXNzQ3JhZnRBbW91bnQiOjEsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvb25JbmNyZWFzZTEiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xfSwiVGlkaW5ncyI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjIwMCwiTWF4VXNlIjotMX0sIllpZWxkSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MDAsIk1heFVzZSI6LTF9LCJZaWVsZEkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo0MDAsIk1heFVzZSI6LTF9LCJCb3VudGlmdWxZaWVsZElJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MTAwLCJNYXhVc2UiOi0xfSwiQm9udXNJbnRlZ3JpdHkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjMwMCwiTWF4VXNlIjotMX0sIkJvbnVzSW50ZWdyaXR5Q2hhbmNlIjp7IkVuYWJsZWQiOnRydWUsIk1pbkdwIjowLCJNYXhVc2UiOi0xfSwiRmllbGRNYXN0ZXJ5SUlJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MjUwLCJNYXhVc2UiOi0xfSwiRmllbGRNYXN0ZXJ5SUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlUZW1wIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTF9fSwiQm91bnRpZnVsTWluSXRlbSI6NH19";
            string GatherXAmount = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkdhdGhlciBYIEFtb3VudCIsIk1pbmltdW1HcCI6LTEsIkR1YWxDbGFzc0NyYWZ0QW1vdW50IjoxLCJHYXRoZXJCdWZmcyI6eyJCdWZmcyI6eyJCb29uSW5jcmVhc2UyIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MTAwLCJNYXhVc2UiOi0xfSwiQm9vbkluY3JlYXNlMSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xfSwiVGlkaW5ncyI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjIwMCwiTWF4VXNlIjotMX0sIllpZWxkSUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjUwMCwiTWF4VXNlIjotMX0sIllpZWxkSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjQwMCwiTWF4VXNlIjotMX0sIkJvdW50aWZ1bFlpZWxkSUkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkJvbnVzSW50ZWdyaXR5Ijp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MzAwLCJNYXhVc2UiOi0xfSwiQm9udXNJbnRlZ3JpdHlDaGFuY2UiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyNTAsIk1heFVzZSI6LTF9LCJGaWVsZE1hc3RlcnlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX0sIkZpZWxkTWFzdGVyeVRlbXAiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMX19LCJCb3VudGlmdWxNaW5JdGVtIjo0fX0=";

            string GreaterReach_GatherX = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkdyZWF0ZXIgUmVhY2ggW0dhdGhlciBYXSIsIk1pbmltdW1HcCI6LTEsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJCb29uSW5jcmVhc2UxIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJUaWRpbmdzIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MjAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiWWllbGRJSSI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6NTAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiWWllbGRJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NDAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiQm91bnRpZnVsWWllbGRJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkJvbnVzSW50ZWdyaXR5Ijp7IkVuYWJsZWQiOnRydWUsIk1pbkdwIjozMDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJCb251c0ludGVncml0eUNoYW5jZSI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6MCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkZpZWxkTWFzdGVyeUlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjI1MCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkZpZWxkTWFzdGVyeUlJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MTAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiRmllbGRNYXN0ZXJ5SSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiRmllbGRNYXN0ZXJ5VGVtcCI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfX19fQ==";
            string GreaterReach_Boon = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkdyZWF0ZXIgUmVhY2ggW0Jvb25dIiwiTWluaW11bUdwIjotMSwiR2F0aGVyQnVmZnMiOnsiQnVmZnMiOnsiQm9vbkluY3JlYXNlMiI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6MTAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiQm9vbkluY3JlYXNlMSI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJUaWRpbmdzIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MjAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiWWllbGRJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIllpZWxkSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjQwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkJvdW50aWZ1bFlpZWxkSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJCb251c0ludGVncml0eSI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6MzAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiQm9udXNJbnRlZ3JpdHlDaGFuY2UiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJGaWVsZE1hc3RlcnlJSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyNTAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJGaWVsZE1hc3RlcnlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkZpZWxkTWFzdGVyeUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkZpZWxkTWFzdGVyeVRlbXAiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH19fX0=";
            string GreaterReach_Chain = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkdyZWF0ZXIgUmVhY2ggW0NoYWluXSIsIk1pbmltdW1HcCI6LTEsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJCb29uSW5jcmVhc2UxIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJUaWRpbmdzIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MjAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiWWllbGRJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjUwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIllpZWxkSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjQwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkJvdW50aWZ1bFlpZWxkSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJCb251c0ludGVncml0eSI6eyJFbmFibGVkIjp0cnVlLCJNaW5HcCI6MzAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiQm9udXNJbnRlZ3JpdHlDaGFuY2UiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJGaWVsZE1hc3RlcnlJSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoyNTAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJGaWVsZE1hc3RlcnlJSSI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkZpZWxkTWFzdGVyeUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkZpZWxkTWFzdGVyeVRlbXAiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH19fX0=";
            string GreaterReach_BoonCh = "IceGatherProfile_eyJJZCI6MCwiTmFtZSI6IkdyZWF0ZXIgUmVhY2ggW0Jvb24gXHUwMDJCIENoYWluXSIsIk1pbmltdW1HcCI6LTEsIkdhdGhlckJ1ZmZzIjp7IkJ1ZmZzIjp7IkJvb25JbmNyZWFzZTIiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjEwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkJvb25JbmNyZWFzZTEiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjUwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiVGlkaW5ncyI6eyJFbmFibGVkIjpmYWxzZSwiTWluR3AiOjIwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIllpZWxkSUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo1MDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJZaWVsZEkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjo0MDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJCb3VudGlmdWxZaWVsZElJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MTAwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiQm9udXNJbnRlZ3JpdHkiOnsiRW5hYmxlZCI6dHJ1ZSwiTWluR3AiOjMwMCwiTWF4VXNlIjotMSwiTWluVXNhYmxlRHVyYWJpbGl0eSI6MH0sIkJvbnVzSW50ZWdyaXR5Q2hhbmNlIjp7IkVuYWJsZWQiOnRydWUsIk1pbkdwIjowLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiRmllbGRNYXN0ZXJ5SUlJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6MjUwLCJNYXhVc2UiOi0xLCJNaW5Vc2FibGVEdXJhYmlsaXR5IjowfSwiRmllbGRNYXN0ZXJ5SUkiOnsiRW5hYmxlZCI6ZmFsc2UsIk1pbkdwIjoxMDAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJGaWVsZE1hc3RlcnlJIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9LCJGaWVsZE1hc3RlcnlUZW1wIjp7IkVuYWJsZWQiOmZhbHNlLCJNaW5HcCI6NTAsIk1heFVzZSI6LTEsIk1pblVzYWJsZUR1cmFiaWxpdHkiOjB9fX19";

            GatherSettings.InitialSetupProfile(timedMissions, MissionKinds.TimeAttack, out var _);
            GatherSettings.InitialSetupProfile(limitedMissions, MissionKinds.LimitedNodes, out var _);
            GatherSettings.InitialSetupProfile(chainedMissions, MissionKinds.Chain_Scoring, out var _);
            GatherSettings.InitialSetupProfile(boonMissions, MissionKinds.Boon_Scoring, out var _);
            GatherSettings.InitialSetupProfile(ChainBoonMission, MissionKinds.Chain_Boon, out var _);
            GatherSettings.InitialSetupProfile(DualClass, MissionKinds.DualClass, out var _);
            GatherSettings.InitialSetupProfile(GatherXAmount, MissionKinds.GatherX, out var _);
            GatherSettings.InitialSetupProfile(GreaterReach_GatherX, MissionKinds.GreaterReach_GatherX, out var _);
            GatherSettings.InitialSetupProfile(GreaterReach_Chain, MissionKinds.GreaterReach_Chain, out var _);
            GatherSettings.InitialSetupProfile(GreaterReach_Boon, MissionKinds.GreaterReach_Boon, out var _);
            GatherSettings.InitialSetupProfile(GreaterReach_BoonCh, MissionKinds.GreaterReach_Boon_Chain, out var _);

        }

        private static void ResetAllFisherProfiles()
        {
            IceLogging.Verbose("User has selected to reset all fishing presets, respecting request", "Gathering Settings");
            foreach (var config in C.MissionConfig)
            {
                config.Value.Use_BuildinPreset = true;
                config.Value.AutoHookPresetName = string.Empty;
            }
            C.SaveDebounced();
        }
    }
}