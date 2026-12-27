using Dalamud.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace ICE.Ui.MainUi.HelpFolder.Tips_Folder
{
    internal class ModeSelection
    {
        public static void Draw()
        {
            ImGui.TextWrapped("현재(작성 시점 기준)에는 5가지 모드가 있으며, 각 모드는 약간 다른 기능을 수행합니다.");
            ImGui.TextWrapped("원하시는 목적이나 목표에 따라 각 모드의 기능이 모두 다릅니다.");

            if (ImGui.BeginTabBar("Mode Selection Info"))
            {
                if (ImGui.BeginTabItem("표준"))
                {
                    StandardMode();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("도구 강화 반복"))
                {
                    RelicGrind();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("레벨업 모드"))
                {
                    LevelingMode();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("골드 완료 반복"))
                {
                    GoldCompletion();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("일정 모드"))
                {
                    ImGui.EndTabItem();
                }

                ImGui.EndTabBar();
            }
        }

        private static void StandardMode()
        {
            ImGui.Dummy(new(0, 5));
            ImGuiEx.IconWithText(FontAwesomeIcon.List, "표준");
            ImGui.TextWrapped(
                "가장 직관적인 모드입니다. 표준 모드는 현재 직업에서 활성화한 미션만 실행합니다. " +
                "직접 수행할 작업을 선택하면 나머지는 자동으로 처리됩니다.");
            ImGui.TextWrapped("실행할 미션을 완전히 제어할 수 있어 다음에 이상적입니다:");
            ImGui.BulletText("점수 농사 — 특정 고가치 미션 선택");
            ImGui.BulletText("경험치 반복");
            ImGui.BulletText("크레딧 / 행성 크레딧 / 토큰 농사");
            ImGui.TextWrapped(
                "기본 미션(D→A 랭크)은 시작할 때 선택한 클래스에서만 수행됩니다. " +
                "임시 미션(날씨, 시간, 시퀀스)과 레드 얼럿을 자동 수락합니다 " +
                "미션 수행 중에도 자동 수락됩니다. 이 미션들도 클래스 전환을 허용하려면 멀티 클래스 설정을 활성화하세요.");
        }

        private static void RelicGrind()
        {
            ImGui.Dummy(new(0, 5));
            ImGuiEx.IconWithText(FontAwesomeIcon.ArrowUpRightDots, "도구 강화 반복");

            ImGui.TextWrapped(
                "최소한의 개입으로 유물 진행을 위한 미션 선택을 자동화하는 모드입니다. " +
                "모든 이용 가능한 미션을 스캔하고, 각 미션의 경험치를 평가하여 " +
                "현재 레벨에 가장 많은 경험치를 주는 미션을 선택합니다.");
            ImGui.TextWrapped(
                "다음 랭크 카테고리가 필요한 레벨이지만 아직 잠금 해제하지 않은 경우 " +
                "(예: D 랭크 완료, C 랭크 미해제), 시작 전에 수동으로 잠금 해제를 확인하세요.");
            ImGui.TextWrapped("참고: 이 모드는 행성을 자동으로 전환하지 않습니다. 각 행성에는 경험치 상한이 있습니다:");
            ImGui.BulletText("시누스 — 랭크 IV 최대");
            ImGui.BulletText("파에나 — 랭크 V 최대");
            ImGui.BulletText("오이시스 — 랭크 VI 최대");
            ImGui.BulletText("아우제시아 — 랭크 VII 최대");
            ImGui.TextWrapped("따라서 필요한 경험치를 충족하고 유물을 완료할 수 있도록" +
                "올바른 행성에 있는지 확인하세요.");
        }

        public static void GoldCompletion()
        {
            ImGui.Dummy(new(0, 5));
            ImGuiEx.IconWithText(FontAwesomeIcon.Trophy, "골드 클리어");

            ImGui.TextWrapped(
                "현재 골드 클리어가 아닌 모든 미션을 골드 클리어하는 것을 목표로 하는 매우 직접적인 모드입니다." +
                "수행할 미션을 하나씩 선택할 필요가 없으며, 현재 설정된 우선순위에 따라" +
                "미션을 자동으로 선택합니다.");
            ImGui.TextWrapped("주의: 이 모드에는 다른 내부 로직이 없습니다. 특정 스탯 부족, 음식 없음 등으로" +
                "미션을 수행할 수 없는지 판단할 수 없습니다. 단순히 \"수행 가능한 미션을 자동 선택\"하는 가장 직접적인 방식입니다." +
                "수행 가능한 특정 미션을 제어하려면 표준 모드를 선택하고 완료해야 할 미션을 직접 선택하세요.");
            ImGui.TextWrapped("이 모드는 클래스별 임시 미션 반복 설정도 준수합니다");

        }

        public static void LevelingMode()
        {
            ImGui.Dummy(new(0, 5));
            ImGuiEx.IconWithText(FontAwesomeIcon.Leaf, "레벨업 모드");

            ImGui.TextWrapped("가장 많은 경험치를 주면서도 가장 빠르게 완료할 수 있는" +
                "최적의 미션을 선택하도록 설계된 모드입니다. 모든 미션은 브론즈 클리어(즉, 미션을 가장 빠르게 완료하는 방식)로 수행됩니다." +
                "경험치는 제출 레벨에 따라 변동하지 않기 때문입니다. 즉, 미션이 125% 경험치를 주면 항상 그 값을 줍니다.");

            ImGui.Dummy(new(0, 5));
            ImGui.Text("장인");
            ImGui.BulletText("진행도가 가장 낮은 미션이 선택됩니다.");
            ImGui.BulletText("품질은 중요하지 않습니다.");
            ImGui.BulletText("아직 해금하지 않았다면, 레벨 50에서 모르도나에서 수집품 해금이 필요합니다.");
            ImGui.BulletText("나처럼 아끼고 싶다면, 다음 레벨에서 장비를 강화하는 것으로 충분합니다:");
            ImGui.BulletText("Lv. 10 -> 35 -> 52 -> 80");
            ImGui.BulletText("이 레벨들은 제가 버틸 수 있는 한계였습니다. 더 빠르게 진행하려면 중간에 더 자주 장비를 강화할 수 있습니다.");

            ImGui.Dummy(new(0, 5));
            ImGui.Text("채집");
            ImGui.BulletText("조금 더 번거롭고 가장 빠르지는 않지만, 지금까지 가장 안전한 방법입니다.");
            ImGui.BulletText("어부에는 플러그인에 프로필이 이미 내장되어 있으며, Btn/Min은 미션을 최대한 빨리 제출할 수 있도록 프로필을 자동 설정합니다.");
            ImGui.BulletText("장인보다 더 자주 장비를 강화해야 하며, 레벨 50 미만에서는 약 5~7레벨마다, 이후에는 약 3레벨마다 강화해야 합니다.");
        }

        public static void CosmicAgenda()
        {
            ImGui.Dummy(new(0, 5));
            ImGuiEx.IconWithText(FontAwesomeIcon.ClipboardList, "코스믹 어젠다 | 어젠다 모드");

            ImGui.TextWrapped("다른 모드(대부분)를 하나의 플레이리스트로 결합하여 설정 후 방치할 수 있도록 돕는 모드입니다." +
                "이 모드의 목적은 수행할 내용과 순서를 조직화하는 것입니다.");
            ImGui.TextWrapped("다음은 포함되지만 이에 국한되지 않습니다:");
            ImGui.BulletText("선택한 클래스를 특정 레벨까지 육성");
            ImGui.BulletText("특정 클래스의 점수를 500k까지 농사");
            ImGui.BulletText("모든 클래스의 유물 완료");
            ImGui.TextWrapped("사용할 모드를 지정할 수 있으며, 해당 목표가 완료될 때까지 해당 클래스를 계속 수행합니다." +
                "현재 활성화된 설정을 모두 준수하며, 사용자가 수행할 작업을 선택할 수 있도록 하는 고급 방식입니다.");
        }
    }
}
