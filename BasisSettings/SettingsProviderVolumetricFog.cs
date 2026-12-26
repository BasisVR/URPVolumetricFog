using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[assembly: AlwaysLinkAssembly]

namespace Basis.BasisUI
{
    public static class SettingsProviderVolumetricFog
    {
        [RuntimeInitializeOnLoadMethod]
        private static void Register()
        {
            SettingsProvider.AddPackageSection(SettingsPackageSlot.GraphicsOverrides, 0, BuildSection, ResetDefaults);
        }

        private static void BuildSection(RectTransform container, RectTransform page)
        {
            PanelSectionToggle fogToggle = PanelSectionToggle.CreateNewEntry(container);
            fogToggle.SetTitle(BasisLocalization.Get("settings.graphics.fog.title"));
            PanelElementDescriptor fogGroup =
                PanelElementDescriptor.CreateNew(PanelElementDescriptor.ElementStyles.Group, container);

            PanelToggle toggleFogOverride = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogOverride.AssignBinding(BasisSettingsDefaults.UseVolumetricFogOverride);
            toggleFogOverride.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.override"));
            toggleFogOverride.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.override.tooltip"));

            PanelSlider sliderFogDensity = PanelSlider.CreateEntryAndBind(
                fogGroup.ContentParent,
                new PanelSlider.SliderSettings(BasisLocalization.Get("settings.graphics.fog.density"),
                    "",
                    BasisSettingsDefaults.FOG_DENSITY_MIN,
                    BasisSettingsDefaults.FOG_DENSITY_MAX,
                    false, 2, ValueDisplayMode.Raw),
                BasisSettingsDefaults.VolumetricFogDensity);
            sliderFogDensity.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.density.tooltip"));

            sliderFogDensity.Descriptor.SetActive(toggleFogOverride.Value);
            toggleFogOverride.OnValueChanged += (val) =>
            {
                sliderFogDensity.Descriptor.SetActive(val);
                PanelElementDescriptor.RebuildLayoutChain(fogGroup.ContentParent, page);
            };

            PanelToggle toggleFogBakedAPV = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogBakedAPV.AssignBinding(BasisSettingsDefaults.VolumetricFogBakedAPV);
            toggleFogBakedAPV.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.bakedapv"));
            toggleFogBakedAPV.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.bakedapv.tooltip"));

            PanelDropdown dropdownFogResolution = PanelDropdown.CreateNewEntry(fogGroup.ContentParent);
            dropdownFogResolution.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.resolution"));
            dropdownFogResolution.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.resolution.tooltip"));
            dropdownFogResolution.AssignLocalizedEntries(
                new List<string> { "Full", "Half", "Quarter" },
                new List<string> { "settings.graphics.fog.resolution.full", "settings.graphics.fog.resolution.half", "settings.graphics.fog.resolution.quarter" });
            dropdownFogResolution.AssignBinding(BasisSettingsDefaults.VolumetricFogResolution);

            PanelSlider sliderFogMaxSteps = PanelSlider.CreateEntryAndBind(
                fogGroup.ContentParent,
                new PanelSlider.SliderSettings(BasisLocalization.Get("settings.graphics.fog.maxSteps"),
                    "",
                    BasisSettingsDefaults.FOG_MAX_STEPS_MIN,
                    BasisSettingsDefaults.FOG_MAX_STEPS_MAX,
                    true, 0, ValueDisplayMode.Raw),
                BasisSettingsDefaults.VolumetricFogMaxSteps);
            sliderFogMaxSteps.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.maxSteps.tooltip"));

            PanelSlider sliderFogBlur = PanelSlider.CreateEntryAndBind(
                fogGroup.ContentParent,
                new PanelSlider.SliderSettings(BasisLocalization.Get("settings.graphics.fog.blur"),
                    "",
                    BasisSettingsDefaults.FOG_BLUR_ITERATIONS_MIN,
                    BasisSettingsDefaults.FOG_BLUR_ITERATIONS_MAX,
                    true, 0, ValueDisplayMode.Raw),
                BasisSettingsDefaults.VolumetricFogBlurIterations);
            sliderFogBlur.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.blur.tooltip"));

            PanelToggle toggleFogTemporal = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogTemporal.AssignBinding(BasisSettingsDefaults.VolumetricFogTemporal);
            toggleFogTemporal.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.temporal"));
            toggleFogTemporal.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.temporal.tooltip"));

            PanelToggle toggleFogFroxels = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogFroxels.AssignBinding(BasisSettingsDefaults.VolumetricFogFroxels);
            toggleFogFroxels.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.froxels"));
            toggleFogFroxels.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.froxels.tooltip"));

            PanelToggle toggleFogAnalyticDepth = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogAnalyticDepth.AssignBinding(BasisSettingsDefaults.VolumetricFogAnalyticDepth);
            toggleFogAnalyticDepth.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.analyticDepth"));
            toggleFogAnalyticDepth.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.analyticDepth.tooltip"));

            PanelToggle toggleFogScaleSteps = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogScaleSteps.AssignBinding(BasisSettingsDefaults.VolumetricFogScaleSteps);
            toggleFogScaleSteps.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.scaleSteps"));
            toggleFogScaleSteps.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.scaleSteps.tooltip"));

            PanelToggle toggleFogSunTrims = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogSunTrims.AssignBinding(BasisSettingsDefaults.VolumetricFogSunTrims);
            toggleFogSunTrims.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.sunTrims"));
            toggleFogSunTrims.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.sunTrims.tooltip"));

            PanelDropdown dropdownFogFroxelGrid = PanelDropdown.CreateNewEntry(fogGroup.ContentParent);
            dropdownFogFroxelGrid.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.froxelGrid"));
            dropdownFogFroxelGrid.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.froxelGrid.tooltip"));
            dropdownFogFroxelGrid.AssignLocalizedEntries(
                new List<string> { BasisSettingsDefaults.FogFroxelGridAuto, "Fine", "Balanced", "Coarse" },
                new List<string> { "settings.graphics.fog.froxelGrid.auto", "settings.graphics.fog.froxelGrid.fine", "settings.graphics.fog.froxelGrid.balanced", "settings.graphics.fog.froxelGrid.coarse" });
            dropdownFogFroxelGrid.AssignBinding(BasisSettingsDefaults.VolumetricFogFroxelGrid);

            fogToggle.RegisterContentContainer(fogGroup);
            PanelSectionToggleHelpers.FinalizeCollapsibleGroup(fogToggle, fogGroup, false,
                _ => PanelElementDescriptor.RebuildLayoutChain(fogGroup.ContentParent, page));
        }

        private static void ResetDefaults()
        {
            BasisSettingsDefaults.UseVolumetricFogOverride.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogDensity.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogBakedAPV.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogResolution.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogMaxSteps.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogBlurIterations.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogTemporal.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogFroxels.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogAnalyticDepth.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogScaleSteps.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogSunTrims.ResetToDefault();
            BasisSettingsDefaults.VolumetricFogFroxelGrid.ResetToDefault();
        }
    }
}
