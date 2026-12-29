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

        /// <summary>The line under a row's name. A framework from before it had one shows the tooltip alone.</summary>
        private static void Describe(PanelComponent row, string key)
        {
            if (BasisLocalization.TryGet(key, out string line))
            {
                row.Descriptor.SetDescription(line);
            }
        }

        /// <summary>The card for the rows of a section that also holds a fold, so that the fold stands below the card and not in it.</summary>
        private static PanelElementDescriptor AddCard(PanelElementDescriptor box)
        {
            box.SetBackgroundVisible(false);
            PanelElementDescriptor card = PanelElementDescriptor.CreateNew(PanelElementDescriptor.ElementStyles.Group, box.ContentParent);
            if (card.Header != null)
            {
                card.Header.gameObject.SetActive(false);
            }
            return card;
        }

        private static void BuildSection(RectTransform container, RectTransform page)
        {
            PanelSectionToggle fogToggle = PanelSectionToggle.CreateNewEntry(container);
            fogToggle.SetTitle(BasisLocalization.Get("settings.graphics.fog.title"));
            PanelElementDescriptor fogBox = PanelElementDescriptor.CreateNew(PanelElementDescriptor.ElementStyles.Group, container);
            if (fogBox.Header != null)
            {
                fogBox.Header.gameObject.SetActive(false);
            }
            PanelElementDescriptor fogGroup = AddCard(fogBox);

            PanelSectionToggle fogFineToggle = PanelSectionToggle.CreateNewEntry(fogBox.ContentParent);
            PanelElementDescriptor fogFine = PanelSectionToggleHelpers.CreateCollapsibleContentGroup(
                fogFineToggle,
                fogBox.ContentParent,
                BasisLocalization.TryGet("settings.smoothing.fine", out string fineTuning) ? fineTuning : BasisLocalization.Get("ui.advanced"),
                showGroupTitle: false);

            void RebuildFogLayout()
            {
                PanelElementDescriptor.RebuildLayoutChain(fogGroup.ContentParent, fogGroup.rectTransform);
                PanelElementDescriptor.RebuildLayoutChain(fogFine.gameObject.activeInHierarchy ? fogFine.ContentParent : fogBox.ContentParent, page);
            }

            PanelToggle toggleFogOverride = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogOverride.AssignBinding(BasisSettingsDefaults.UseVolumetricFogOverride);
            toggleFogOverride.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.override"));
            toggleFogOverride.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.override.tooltip"));
            Describe(toggleFogOverride, "settings.graphics.fog.override.line");

            PanelSlider sliderFogDensity = PanelSlider.CreateEntryAndBind(
                fogGroup.ContentParent,
                new PanelSlider.SliderSettings(BasisLocalization.Get("settings.graphics.fog.density"),
                    "",
                    BasisSettingsDefaults.FOG_DENSITY_MIN,
                    BasisSettingsDefaults.FOG_DENSITY_MAX,
                    false, 2, ValueDisplayMode.Raw),
                BasisSettingsDefaults.VolumetricFogDensity);
            sliderFogDensity.Descriptor.SetDescription(BasisLocalization.Get("settings.graphics.fog.density.tooltip"));

            sliderFogDensity.Descriptor.SetActive(toggleFogOverride.Value);
            toggleFogOverride.OnValueChanged += (val) =>
            {
                sliderFogDensity.Descriptor.SetActive(val);
                RebuildFogLayout();
            };

            PanelToggle toggleFogBakedAPV = PanelToggle.CreateNewEntry(fogGroup.ContentParent);
            toggleFogBakedAPV.AssignBinding(BasisSettingsDefaults.VolumetricFogBakedAPV);
            toggleFogBakedAPV.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.bakedapv"));
            toggleFogBakedAPV.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.bakedapv.tooltip"));

            PanelDropdown dropdownFogResolution = PanelDropdown.CreateNewEntry(fogGroup.ContentParent);
            dropdownFogResolution.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.resolution"));
            dropdownFogResolution.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.resolution.tooltip"));
            Describe(dropdownFogResolution, "settings.graphics.fog.resolution.line");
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

            PanelToggle toggleFogTemporal = PanelToggle.CreateNewEntry(fogFine.ContentParent);
            toggleFogTemporal.AssignBinding(BasisSettingsDefaults.VolumetricFogTemporal);
            toggleFogTemporal.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.temporal"));
            toggleFogTemporal.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.temporal.tooltip"));

            PanelToggle toggleFogFroxels = PanelToggle.CreateNewEntry(fogFine.ContentParent);
            toggleFogFroxels.AssignBinding(BasisSettingsDefaults.VolumetricFogFroxels);
            toggleFogFroxels.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.froxels"));
            toggleFogFroxels.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.froxels.tooltip"));

            PanelToggle toggleFogAnalyticDepth = PanelToggle.CreateNewEntry(fogFine.ContentParent);
            toggleFogAnalyticDepth.AssignBinding(BasisSettingsDefaults.VolumetricFogAnalyticDepth);
            toggleFogAnalyticDepth.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.analyticDepth"));
            toggleFogAnalyticDepth.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.analyticDepth.tooltip"));

            PanelToggle toggleFogScaleSteps = PanelToggle.CreateNewEntry(fogFine.ContentParent);
            toggleFogScaleSteps.AssignBinding(BasisSettingsDefaults.VolumetricFogScaleSteps);
            toggleFogScaleSteps.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.scaleSteps"));
            toggleFogScaleSteps.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.scaleSteps.tooltip"));

            PanelToggle toggleFogSunTrims = PanelToggle.CreateNewEntry(fogFine.ContentParent);
            toggleFogSunTrims.AssignBinding(BasisSettingsDefaults.VolumetricFogSunTrims);
            toggleFogSunTrims.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.sunTrims"));
            toggleFogSunTrims.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.sunTrims.tooltip"));

            PanelDropdown dropdownFogFroxelGrid = PanelDropdown.CreateNewEntry(fogFine.ContentParent);
            dropdownFogFroxelGrid.Descriptor.SetTitle(BasisLocalization.Get("settings.graphics.fog.froxelGrid"));
            dropdownFogFroxelGrid.Descriptor.SetTooltip(BasisLocalization.Get("settings.graphics.fog.froxelGrid.tooltip"));
            dropdownFogFroxelGrid.AssignLocalizedEntries(
                new List<string> { BasisSettingsDefaults.FogFroxelGridAuto, "Fine", "Balanced", "Coarse" },
                new List<string> { "settings.graphics.fog.froxelGrid.auto", "settings.graphics.fog.froxelGrid.fine", "settings.graphics.fog.froxelGrid.balanced", "settings.graphics.fog.froxelGrid.coarse" });
            dropdownFogFroxelGrid.AssignBinding(BasisSettingsDefaults.VolumetricFogFroxelGrid);

            PanelSectionToggleHelpers.FinalizeCollapsibleGroup(fogFineToggle, fogFine, false, _ => RebuildFogLayout());

            fogToggle.RegisterContentContainer(fogBox);
            PanelSectionToggleHelpers.FinalizeCollapsibleGroup(fogToggle, fogBox, false, _ => RebuildFogLayout());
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
