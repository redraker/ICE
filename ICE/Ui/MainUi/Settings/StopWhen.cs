using ICE.Sounds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ICE.Ui.MainUi.Settings
{
    internal class StopWhen
    {
        public static bool AnyStop => 
           C.StopOnceHitCosmicScore
        || C.StopWhenLevel
        || C.StopOnceHitCosmoCredits
        || C.StopOnceHitLunarCredits
        || C.StopOnceRelicFinished
        || C.StopOnceStandardMissionsGolded
        || C.StopWhenMasteryComplete;

        public static void Draw()
        {
            ImGui.Checkbox("현재 미션 완료 후 중지", ref Mission_Settings.StopAfterCurrent);

            #region CosmoCredits

            bool stopCosmic = C.StopOnceHitCosmoCredits;
            if (ImGui.Checkbox($"코스믹 크레딧 기준 중단", ref stopCosmic))
            {
                C.StopOnceHitCosmoCredits = stopCosmic;
                C.Save();
            }

            ImGui.SameLine();
            int cosmicCap = C.CosmoCreditsCap;
            ImGui.SetNextItemWidth(200);
            if (ImGui.SliderInt("##CosmicStop", ref cosmicCap, 0, 30_000))
            {
                if (cosmicCap > 30000)
                    cosmicCap = 30000;
                else if (cosmicCap < 0)
                    cosmicCap = 0;

                C.CosmoCreditsCap = cosmicCap;
                C.SaveDebounced();
            }

            #endregion

            #region Planet Credits

            bool stopLunar = C.StopOnceHitLunarCredits;
            if (ImGui.Checkbox($"행성 크레딧 수량 도달 시 중단", ref stopLunar))
            {
                C.StopOnceHitLunarCredits = stopLunar;
                C.Save();
            }

            ImGui.SameLine();

            int lunarCap = C.LunarCreditsCap;
            ImGui.SetNextItemWidth(200);
            if (ImGui.SliderInt("##LunarStop", ref lunarCap, 0, 10_000))
            {
                C.LunarCreditsCap = lunarCap;
                C.SaveDebounced();
            }

            #endregion

            #region Cosmic Score

            bool stopScore = C.StopOnceHitCosmicScore;
            if (ImGui.Checkbox($"코스믹 점수 기준 중단", ref stopScore))
            {
                C.StopOnceHitCosmicScore = stopScore;
                C.BuyItems = false;
                C.Save();
            }

            ImGui.SameLine();

            int scoreCap = C.CosmicScoreCap;
            ImGui.SetNextItemWidth(200);
            if (ImGui.InputInt("###ScoreStop", ref scoreCap, 10_000, 500_000))
            {
                C.CosmicScoreCap = scoreCap >= 0 ? scoreCap : 0;
                C.Save();
            }

            #endregion

            #region Level

            bool stopWhenLevel = C.StopWhenLevel;
            if (ImGui.Checkbox($"레벨 기준 중단", ref stopWhenLevel))
            {
                C.StopWhenLevel = stopWhenLevel;
                C.Save();
            }

            ImGui.SameLine();

            int targetLevel = C.TargetLevel;
            ImGui.SetNextItemWidth(200);
            if (ImGui.SliderInt("##Level", ref targetLevel, 10, 100))
            {
                C.TargetLevel = targetLevel;
                C.SaveDebounced();
            }

            #endregion

            #region Relic Completed

            bool relicStop = C.StopOnceRelicFinished;
            if (ImGui.Checkbox($"@ 유물 완료 시 중단", ref relicStop))
            {
                C.StopOnceRelicFinished = relicStop;
                C.Save();
            }

            #endregion

            #region Relic Level

            bool stopWhen = C.StopAtRelicLv;
            if (ImGui.Checkbox("유물 레벨 기준 중단", ref stopWhen))
            {
                C.StopAtRelicLv = stopWhen;
                C.Save();
            }
            ImGui.SameLine();
            int relicLv = C.RelicLv;
            ImGui.SetNextItemWidth(150);
            if (ImGui.SliderInt("##RelicLvSlider", ref relicLv, 1, 20))
            {
                C.RelicLv = relicLv;
                C.SaveDebounced();
            }

            #endregion

            #region Mastery Score

            bool stopMastery = C.StopWhenMasteryComplete;
            if (ImGui.Checkbox("마스터리 완료 시 중단", ref stopMastery))
            {
                C.StopWhenMasteryComplete = stopMastery;
                C.SaveDebounced();
            }
            ImGui.SameLine();
            int masteryScore = C.MasteryCap;
            ImGui.SetNextItemWidth(150);
            if (ImGui.SliderInt("##MasteryCapSlider", ref masteryScore, 0, 500_000))
            {
                C.MasteryCap = masteryScore;
                C.SaveDebounced();
            }


            #endregion

            #region Standard Missions Golded

            bool standardGoldStop = C.StopOnceStandardMissionsGolded;
            if (ImGui.Checkbox("모든 표준 미션 골드 달성 시 정지", ref standardGoldStop))
            {
                C.StopOnceStandardMissionsGolded = standardGoldStop;
                C.Save();
            }
            ImGuiEx.HelpMarker(
                "현재 달에서 선택한 직업의 모든 비임시, 비긴급 미션이 골드 클리어가 될 때까지 중단합니다.\n" +
                "시간 제한, 날씨, 시퀀스, 적색 경보 미션은 계산에 포함되지 않습니다.");

            #endregion

            #region Sound Alert

            bool playSoundAlert = C.PlaySoundAlert;
            if (ImGui.Checkbox("중단 시 소리 알림 재생", ref playSoundAlert))
            {
                C.PlaySoundAlert = playSoundAlert;
                C.Save();
            }
            if (playSoundAlert)
            {
                var soundVolume = C.SoundVolume;
                ImGui.Text("소리 볼륨");
                ImGui.SetNextItemWidth(200);
                if (ImGui.SliderFloat("##Sound Volume", ref soundVolume, 0f, 1f, "%.2f"))
                {
                    C.SoundVolume = soundVolume;
                    C.SaveDebounced();
                }
                if (ImGui.Button("소리 알림 테스트"))
                {
                    _ = SoundPlayer.PlaySoundAsync();
                }
            }

            #endregion
        }
    }
}
