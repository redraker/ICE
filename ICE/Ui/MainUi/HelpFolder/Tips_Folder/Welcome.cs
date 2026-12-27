using System;
using System.Collections.Generic;
using System.Text;

namespace ICE.Ui.MainUi.HelpFolder.Tips_Folder
{
    internal class Welcome
    {
        public static void Draw()
        {
            ImGui.TextWrapped($"환영합니다! 이것은 제가 만든 가장 복잡한 플러그인입니다.");
            ImGui.TextWrapped($"이 플러그인은 우주 탐사 전용으로 설계되었으며 꽤 방대한 규모입니다. 따라서 다양한 팁/트릭을 모두 설명해 드리겠습니다.");

            ImGui.Dummy(new(0, 5));

            ImGui.TextWrapped("측면에서 질문을 *시도*하여 답변하는 몇 가지 다른 탭을 찾을 수 있습니다.");
            ImGui.TextWrapped("필요한 사항을 확인하려면 요구 사항 섹션을 반드시 확인하세요");
            ImGui.TextWrapped("또는 특정 탭을 읽어서 확인하세요. 많은 질문에 답할 수 있을 것입니다");
        }
    }
}
