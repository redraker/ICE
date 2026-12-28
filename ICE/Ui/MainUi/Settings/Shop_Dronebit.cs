using Dalamud.Interface;
using ICE.Utilities.ImGuiTools;
using System;
using System.Collections.Generic;
using System.Text;

namespace ICE.Ui.MainUi.Settings
{
    internal class Shop_Dronebit
    {
        public static void Draw()
        {
            if (ImGui.Button("무인기 탐색 실행"))
            {
                SchedulerMain.State = IceState.ArtifactSearch;
            }

            if (ImGui.Button("중지"))
            {
                SchedulerMain.DisablePlugin();
            }

            bool buyDrones = C.Cosmodrone_Buy;
            if (ImGui.Checkbox("무인기 구매", ref buyDrones))
            {
                C.Cosmodrone_Buy = buyDrones;
                C.Save();
            }
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle, 
                "무인기를 구매할까요? 예라면 이 기능을 활성화하세요"
                );

            int drone_buyAtAmount = C.Cosmodrone_BuyAt;
            ImGui.SetNextItemWidth(200);
            if (ImGui.SliderInt("수량 도달 시 구매", ref drone_buyAtAmount, 200, 5000))
            {
                drone_buyAtAmount = (int)Math.Round(drone_buyAtAmount / 200.0) * 200;
                C.Cosmodrone_BuyAt = drone_buyAtAmount;
                C.SaveDebounced();
            }
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle, 
                "상인으로부터 무인기를 구매할 시점을 설정하세요.\n" +
                "200 단위로 설정하며, 최대 5,000까지 가능합니다"
                );

            int maxCrateAmount = C.Cosmodrone_MaxKeep;
            ImGui.SetNextItemWidth(200);
            if (ImGui.InputInt("최대 무인기 수", ref maxCrateAmount))
            {
                if (maxCrateAmount < 0)
                    maxCrateAmount = 0;
                C.Cosmodrone_MaxKeep = maxCrateAmount;
                C.SaveDebounced();
            }
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "무인기를 몇 대까지 유지할까요?\n" +
                "0 = 계속 구매 \n" +
                "0 이상의 값은 하드 캡으로 작용하며, 해당 수량에 도달하면 구매를 중단합니다"
                );

            bool runDroneFinder = C.Cosmodrone_Run;
            if (ImGui.Checkbox("무인기 탐색 자동화", ref runDroneFinder))
            {
                C.Cosmodrone_Run = runDroneFinder;
                C.Save();
            }
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "자동 무인기 탐색을 실행할까요? 예라면 이 기능을 활성화하세요\n" +
                "주의: 실행 중 자리를 비우지 마십시오. 이 기능은 아직 개발 중입니다");
        }
    }
}
