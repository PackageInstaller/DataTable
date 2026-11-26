using Gameplay.Modules.BigWorld.Core.Effect;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class EffectQualitySettingAgent : AzurQualityBase
{
	public QualityItemEnum<EffectGMTools.EffectGraphicsQuality> EffectGraphicsQualityItem = new QualityItemEnum<EffectGMTools.EffectGraphicsQuality>();

	public QualityItemFloat EffectNumPercent = new QualityItemFloat();

	public QualityItemBool IgnoreAllEffect = new QualityItemBool();

	public QualityItemBool IgnoreBuffEffect = new QualityItemBool();

	public QualityItemBool IgnoreHitEffect = new QualityItemBool();

	public QualityItemBool EffectSimulate = new QualityItemBool();

	public override void ConfigureDefaults(QualityAgent agent)
	{
		EffectGraphicsQualityItem.Value = EffectGMTools.m_effectGraphicsQuality;
		EffectNumPercent.Value = EffectGlobalConfigData.EffectMaxPercent;
		IgnoreAllEffect.Value = Macro.OPEN_BLOCKEFFECTGET;
		IgnoreBuffEffect.Value = Macro.OPEN_BLOCKBUFFEFFECT;
		IgnoreHitEffect.Value = Macro.OPEN_BLOCKHITEFFECT;
		EffectSimulate.Value = Macro.EFFECT_FORCE_SIMULATE_OPTIMIZATION;
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterEnum(EffectGraphicsQualityItem, "特效质量设置", (QualityItemEnum<EffectGMTools.EffectGraphicsQuality> x) =>
		{
			EffectGMTools.m_effectGraphicsQuality = x.Value;
			ApplyGraphicsQualityToBools(x.Value);
		}, () => EffectGMTools.m_effectGraphicsQuality);
		agent.RegisterFloat(EffectNumPercent, 0f, 1f, "EffectNumPercent", (QualityItemFloat x) =>
		{
			x.Value = Mathf.Clamp(x, 0f, 1f);
			EffectManager.globalConfig.SetEffectNumMaxPercent(x);
		}, () => EffectGlobalConfigData.EffectMaxPercent);
		agent.RegisterToggle(IgnoreAllEffect, "IgnoreAllEffect", (QualityItemBool x) =>
		{
			Macro.OPEN_BLOCKEFFECTGET = x;
		}, () => Macro.OPEN_BLOCKEFFECTGET);
		agent.RegisterToggle(IgnoreBuffEffect, "IgnoreBuffEffect", (QualityItemBool x) =>
		{
			Macro.OPEN_BLOCKBUFFEFFECT = x;
		}, () => Macro.OPEN_BLOCKBUFFEFFECT);
		agent.RegisterToggle(IgnoreHitEffect, "IgnoreHitEffect", (QualityItemBool x) =>
		{
			Macro.OPEN_BLOCKHITEFFECT = x;
		}, () => Macro.OPEN_BLOCKHITEFFECT);
		agent.RegisterToggle(EffectSimulate, "EffectSimulate", (QualityItemBool x) =>
		{
			Macro.EFFECT_FORCE_SIMULATE_OPTIMIZATION = x;
		}, () => Macro.EFFECT_FORCE_SIMULATE_OPTIMIZATION);
	}

	private static void ApplyGraphicsQualityToBools(EffectGMTools.EffectGraphicsQuality quality)
	{
		switch (quality)
		{
		case EffectGMTools.EffectGraphicsQuality.Low:
			EffectGMTools.EffectQualitySettings_Mid = false;
			EffectGMTools.EffectQualitySettings_High = false;
			EffectGMTools.EffectQualitySettings_Perfect = false;
			break;
		case EffectGMTools.EffectGraphicsQuality.Medium:
			EffectGMTools.EffectQualitySettings_Mid = true;
			EffectGMTools.EffectQualitySettings_High = false;
			EffectGMTools.EffectQualitySettings_Perfect = false;
			break;
		case EffectGMTools.EffectGraphicsQuality.High:
			EffectGMTools.EffectQualitySettings_Mid = true;
			EffectGMTools.EffectQualitySettings_High = true;
			EffectGMTools.EffectQualitySettings_Perfect = false;
			break;
		case EffectGMTools.EffectGraphicsQuality.Ultra:
			EffectGMTools.EffectQualitySettings_Mid = true;
			EffectGMTools.EffectQualitySettings_High = true;
			EffectGMTools.EffectQualitySettings_Perfect = true;
			break;
		}
	}
}
