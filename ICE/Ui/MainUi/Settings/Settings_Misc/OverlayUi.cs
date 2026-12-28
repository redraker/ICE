using Dalamud.Interface.Utility;
using ICE.Utilities.Cosmic_Helper;
using ICE.Utilities.ImGuiTools;
using System.Collections.Generic;

namespace ICE.Ui.MainUi.Settings.Settings_Misc;

public static partial class SettingsUi
{
    private const string OverlayCategory = "오버레이 창";

    private static readonly Dictionary<uint, string> OverlayClassNames = new()
    {
        [8] = "CRP",
        [9] = "BSM",
        [10] = "ARM",
        [11] = "GSM",
        [12] = "LTW",
        [13] = "WVR",
        [14] = "ALC",
        [15] = "CUL",
        [16] = "MIN",
        [17] = "BTN",
        [18] = "FSH",
    };

    private static readonly SettingEntry Overlay_AutoOpen = new()
    {
        Label = "오버레이 자동 열기",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Open", "Auto" },
        Draw = () =>
        {
            var showOverlay = C.ShowOverlay;
            if (ImGui.Checkbox("오버레이 자동 열기", ref showOverlay))
            {
                C.ShowOverlay = showOverlay;
                C.Save();
            }

            ImGui.SameLine();
            if (ImGui.Button("오버레이 열기") && !P.overlayWindow.IsOpen)
                P.overlayWindow.IsOpen = true;
        }
    };

    private static readonly SettingEntry Overlay_CogsIcon = Toggle(
        "홈 대신 코그 버튼 사용", OverlayCategory,
        new[] { "Overlay", "Cogs", "Home", "Button", "Icon" },
        () => C.Overlay_UseCogsIcon,
        v => C.Overlay_UseCogsIcon = v);

    private static readonly SettingEntry Overlay_ShowSeconds = Toggle(
        "초 단위 표시", OverlayCategory,
        new[] { "Overlay", "Seconds", "Time" },
        () => C.ShowSeconds,
        v => C.ShowSeconds = v);

    private static readonly SettingEntry Overlay_ExpBars = new()
    {
        Label = "오버레이에 경험치 바 표시",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Experience", "Exp", "XP", "Bars", "Maxed" },
        Draw = () =>
        {
            var showExp = C.ShowExpBars;
            if (ImGui.Checkbox("오버레이에 경험치 바 표시", ref showExp))
            {
                C.ShowExpBars = showExp;
                C.Save();
            }

            if (!showExp)
                return;

            ImGui.SameLine();
            var hideWhenMaxed = C.ShowExpBars_HideWhenMaxed;
            if (ImGui.Checkbox("최대 레벨까지만", ref hideWhenMaxed))
            {
                C.ShowExpBars_HideWhenMaxed = hideWhenMaxed;
                C.Save();
            }
        }
    };

    private static readonly SettingEntry Overlay_Scores = new()
    {
        Label = "점수 표시",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Score", "Class", "Total", "Mastery", "Current" },
        Draw = () =>
        {
            var showClassScore = C.ShowCurrentScore;
            if (ImGui.Checkbox("현재 직업 점수 표시", ref showClassScore))
            {
                C.ShowCurrentScore = showClassScore;
                C.Save();
            }

            ImGui.SameLine();
            var showTotalScore = C.ShowTotalScore;
            if (ImGui.Checkbox("총 점수 표시", ref showTotalScore))
            {
                C.ShowTotalScore = showTotalScore;
                C.Save();
            }

            ImGui.SameLine();
            var showMasteryScore = C.ShowMasteryScore;
            if (ImGui.Checkbox("마스터리 점수 표시", ref showMasteryScore))
            {
                C.ShowMasteryScore = showMasteryScore;
                C.Save();
            }
        }
    };

    private static readonly SettingEntry Overlay_AutoResize = Toggle(
        "오버레이 자동 크기 조정", OverlayCategory,
        new[] { "Overlay", "Resize", "Size" },
        () => C.Overlay_AutoResize,
        v => C.Overlay_AutoResize = v);

    private static readonly SettingEntry Overlay_HighlightWeather = Toggle(
        "EX+ 토큰 날씨 강조", OverlayCategory,
        new[] { "Overlay", "Highlight", "Weather", "Token", "EX+" },
        () => C.Overlay_HighlightTokenWeather,
        v => C.Overlay_HighlightTokenWeather = v);

    private static readonly SettingEntry Overlay_WeatherSelected = Toggle(
        "날씨 호버 시 활성화된 임무 표시", OverlayCategory,
        new[] { "Overlay", "Weather", "Hover", "Missions", "Enabled", "Selected" },
        () => C.Overlay_WeatherSelected,
        v => C.Overlay_WeatherSelected = v);

    private static readonly SettingEntry Overlay_JobFilter = new()
    {
        Label = "현재 직업만 필터링",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Filter", "Job", "Class", "Current" },
        Draw = () =>
        {
            var filterByCurrentJob = C.Overlay_FilterByCurrentJob;
            if (ImGui.Checkbox("현재 직업만 필터링", ref filterByCurrentJob))
            {
                C.Overlay_FilterByCurrentJob = filterByCurrentJob;
                C.Save();
            }

            if (filterByCurrentJob)
                return;

            var iconSize = 26 * ImGuiHelpers.GlobalScale;
            const float iconSpacing = 4;

            foreach (var (jobId, name) in OverlayClassNames)
            {
                var isSelected = C.Overlay_FilterJobs.Contains(jobId);
                var icon = isSelected
                    ? CosmicHelper.ClassInfoDict.TryGetValue(jobId, out var tex) ? tex.JobIcon.GetWrapOrEmpty() : null
                    : ImGui_Ice.GetGreyscaleJob(jobId);

                if (icon != null && ImGui_Ice.DrawStyledImageButton(icon, new Vector2(iconSize, iconSize), isSelected))
                {
                    if (isSelected)
                        C.Overlay_FilterJobs.Remove(jobId);
                    else
                        C.Overlay_FilterJobs.Add(jobId);
                    C.Save();
                }

                if (ImGui.IsItemHovered())
                    ImGui.SetTooltip(name);

                ImGui.SameLine(0, iconSpacing);
            }
            ImGui.NewLine();
        }
    };

    private static readonly SettingEntry Overlay_HudClipping = Toggle(
        "HUD 클리핑 비활성화", OverlayCategory,
        new[] { "Overlay", "HUD", "Clipping", "Native", "UI" },
        () => C.DisableHudClipping,
        v => C.DisableHudClipping = v,
        "활성화 시 오버레이가 네이티브 UI 요소 위에 렌더링됩니다");
}
