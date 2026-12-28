using System;
using System.Collections.Generic;
using System.Text;

namespace ICE.Ui.MainUi.Settings.Settings_Misc;

public static partial class SettingsUi
{
    private const string SafetyCategory = "안전 설정";

    private static readonly SettingEntry Safety_MissionDelay = new()
    {
        Label = "임무 메뉴 지연 추가",
        Category = SafetyCategory,
        Keywords = new[] { "Delay", "Mission", "Menu", "Grab", "Safety", "Animation Lock", "ms" },
        Draw = () =>
        {
            var enabled = C.DelayGrabMission;
            if (ImGui.Checkbox("임무 메뉴 지연 추가", ref enabled))
            {
                C.DelayGrabMission = enabled;
                C.Save();
            }

            ImGuiEx.HelpMarker(
                "안전을 위해 존재합니다! 임무와 임무 사이 지연을 줄이고 싶다면 마음대로 하세요.\n" +
                "안전한 값은 대략 250입니다. 애니메이션 잠금 현상이 발생하면 더 높여도 됩니다. \n" +
                "혹은 모험을 즐기고 싶다면 낮춰보세요. 나는 당신 아버지가 아니니까요. (다만 아버지의 농담은 할 겁니다.)");

            if (!enabled)
                return;

            ImGui.SameLine();
            ImGui.SetNextItemWidth(150);
            var amount = C.DelayIncrease;
            if (ImGui.SliderInt("ms###Mission", ref amount, 0, 1000))
            {
                C.DelayIncrease = amount;
                C.SaveDebounced();
            }
        }
    };

    private static readonly SettingEntry Safety_CraftDelay = new()
    {
        Label = "제작 메뉴 지연 추가",
        Category = SafetyCategory,
        Keywords = new[] { "Delay", "Craft", "Crafting", "Menu", "Turnin", "Safety", "Animation Lock", "ms" },
        Draw = () =>
        {
            var enabled = C.DelayCraft;
            if (ImGui.Checkbox("제작 메뉴 지연 추가", ref enabled))
            {
                C.DelayCraft = enabled;
                C.Save();
            }

            ImGuiEx.HelpMarker(
                "안전을 위해 존재합니다! 납품 전 지연을 줄이고 싶다면 마음대로 하세요.\n" +
                "안전한 값은 대략 2500입니다. 애니메이션 잠금 현상이 발생하면 더 높여도 됩니다. \n" +
                "혹은 모험을 즐기고 싶다면 낮춰보세요. 나는 당신 아버지가 아니니까요. (다만 아버지의 농담은 할 겁니다.)");

            if (!enabled)
                return;

            ImGui.SameLine();
            ImGui.SetNextItemWidth(150);
            var amount = C.DelayCraftIncrease;
            if (ImGui.SliderInt("ms###Crafting", ref amount, 500, 5000))
            {
                C.DelayCraftIncrease = amount;
                C.SaveDebounced();
            }
        }
    };

    private static readonly SettingEntry Safety_RelicDelay = new()
    {
        Label = "우주 도구 납품 후 지연",
        Category = SafetyCategory,
        Keywords = new[] { "Delay", "Relic", "Turnin", "Post", "Safety", "ms" },
        Draw = () =>
        {
            var delay = C.DelayPostRelic;
            ImGui.SetNextItemWidth(150);
            if (ImGui.SliderInt("우주 도구 납품 후 지연", ref delay, 0, 5000))
            {
                C.DelayPostRelic = delay;
                C.SaveDebounced();
            }
        }
    };

    private static readonly SettingEntry Safety_GatherDelay = Toggle(
        "채집 지연 추가", SafetyCategory,
        new[] { "Delay", "Gather", "Gathering", "Safety" },
        () => C.Delay_Gather,
        v => C.Delay_Gather = v);

    private static readonly SettingEntry Safety_CloseReward = Toggle(
        "보상 팝업 자동 닫기", SafetyCategory,
        new[] { "Reward", "Popup", "Close", "Hide", "Window", "Auto" },
        () => C.HideRewardWindow,
        v => C.HideRewardWindow = v);
}