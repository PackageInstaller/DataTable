using System.Collections.Generic;
using Lens.Framework.Managers;

namespace UnityEngine.Rendering.Azur;

public class WeatherExponentialHeightFog : WeatherBaseModule
{
	public delegate void CallbackFunction(ref ExponentialHeightFogOutput output);

	[SerializeField]
	public ExponentialHeightFogSetting m_setting = new ExponentialHeightFogSetting();

	[SerializeField]
	private ExponentialHeightFogOutput m_output = new ExponentialHeightFogOutput();

	[SerializeField]
	[NonReorderable]
	public List<ExponentialHeightFogTheme> m_themes = new List<ExponentialHeightFogTheme>();

	private ExponentialHeightFogVolume _volume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<ExponentialHeightFogVolume>(out _volume);
		UpdateVolume();
	}

	private void EnableOverride(ExponentialHeightFogVolume v)
	{
		v.enable.Override(x: true);
		v.fogDensity.overrideState = true;
		v.fogHeightFalloff.overrideState = true;
		v.fogHeight.overrideState = true;
		v.secondFogDensity.overrideState = true;
		v.secondFogHeightFalloff.overrideState = true;
		v.secondFogHeightOffset.overrideState = true;
		v.thirdFogDensity.overrideState = true;
		v.thirdFogHeightFalloff.overrideState = true;
		v.thirdFogHeightOffset.overrideState = true;
		v.thirdFogColor.overrideState = true;
		v.thirdHeightFogColor.overrideState = true;
		v.thirdHeightColorBase.overrideState = true;
		v.thirdHeightColorRange.overrideState = true;
		v.thirdBlendCenter.overrideState = true;
		v.thirdBlendRadius.overrideState = true;
		v.fogInscatteringColor.overrideState = true;
		v.mieForwardG.overrideState = true;
		v.mieBackwardG.overrideState = true;
		v.mieForwardWeight.overrideState = true;
		v.mieBackwardWeight.overrideState = true;
		v.mieBackLobeG.overrideState = true;
		v.mieBackLobeWeight.overrideState = true;
		v.mieSimpleMode.overrideState = true;
		v.mieSimpleCenter.overrideState = true;
		v.mieSimpleRadius.overrideState = true;
		v.mieSimpleIntensity.overrideState = true;
		v.mieSunColor.overrideState = true;
		v.mieSunFogIntensity.overrideState = true;
		v.mieMultiScattering.overrideState = true;
		v.enableHeightColorBlend.overrideState = true;
		v.fogColor2.overrideState = true;
		v.heightFogColor.overrideState = true;
		v.heightFogColor2.overrideState = true;
		v.heightColorBase.overrideState = true;
		v.heightColorRange.overrideState = true;
		v.colorBlendCenter.overrideState = true;
		v.colorBlendRadius.overrideState = true;
		v.startDistance.overrideState = true;
		v.rangeWidth.overrideState = true;
		v.fogCutoffDistance.overrideState = true;
		v.fogMaxOpacity.overrideState = true;
		v.mieSkyBoxHeight.overrideState = true;
		v.mieSkyBoxDistance.overrideState = true;
		v.fogLayerTransitionHeight.overrideState = true;
		v.fogLayerTransitionWidth.overrideState = true;
		v.highFogDensity0.overrideState = true;
		v.highFogHeightFalloff0.overrideState = true;
		v.highFogDensity1.overrideState = true;
		v.highFogHeightFalloff1.overrideState = true;
		v.highFogDensity2.overrideState = true;
		v.highFogHeightFalloff2.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if ((object)_volume == null)
		{
			return;
		}
		_volume.active = m_setting.useExponentialHeightFog;
		if (m_setting.useExponentialHeightFog)
		{
			EnableOverride(_volume);
			float num = 1f;
			if (AppConfigManager.IsMobilePlatform)
			{
				num = Mathf.Max(0f, m_output.mobileFogRatio);
			}
			_volume.enable.value = m_setting.useExponentialHeightFog;
			_volume.fogDensity.value = m_output.fogDensity / 100f * num;
			_volume.fogHeightFalloff.value = m_output.fogHeightFalloff / 100f;
			_volume.fogHeight.value = m_output.fogHeight;
			_volume.secondFogDensity.value = m_output.secondFogDensity / 100f * num;
			_volume.secondFogHeightFalloff.value = m_output.secondFogHeightFalloff / 100f;
			_volume.secondFogHeightOffset.value = m_output.secondFogHeightOffset;
			_volume.thirdFogDensity.value = m_output.thirdFogDensity / 100f * num;
			_volume.thirdFogHeightFalloff.value = m_output.thirdFogHeightFalloff / 100f;
			_volume.thirdFogHeightOffset.value = m_output.thirdFogHeightOffset;
			_volume.thirdFogColor.value = m_output.thirdFogColor;
			_volume.thirdHeightFogColor.value = m_output.thirdHeightFogColor;
			_volume.thirdHeightColorBase.value = m_output.thirdHeightColorBase;
			_volume.thirdHeightColorRange.value = m_output.thirdHeightColorRange;
			_volume.thirdBlendCenter.value = m_output.thirdBlendCenter;
			_volume.thirdBlendRadius.value = m_output.thirdBlendRadius;
			_volume.fogInscatteringColor.value = m_output.fogInscatteringColor;
			_volume.mieForwardG.value = m_setting.anisoForward;
			_volume.mieBackwardG.value = m_setting.anisoBackward;
			_volume.mieForwardWeight.value = m_setting.forwardIntensity;
			_volume.mieBackwardWeight.value = m_setting.backwardIntensity;
			_volume.mieBackLobeG.value = m_setting.aniso2;
			_volume.mieBackLobeWeight.value = m_setting.intensity2;
			_volume.mieSimpleMode.value = m_setting.useSimpleFog;
			_volume.mieSimpleCenter.value = m_setting.simpleFogThreshold;
			_volume.mieSimpleRadius.value = m_setting.simpleFogWidth;
			_volume.mieSimpleIntensity.value = m_output.mieSimpleIntensity;
			_volume.mieSunColor.value = m_output.mieSunColor;
			_volume.mieSunFogIntensity.value = m_output.mieSunFogIntensity;
			_volume.mieMultiScattering.value = m_setting.multiScattering;
			_volume.enableHeightColorBlend.value = m_output.enableHeightColorBlend > 0.5f;
			_volume.fogColor2.value = m_output.fogColor2;
			_volume.heightFogColor.value = m_output.heightFogColor;
			_volume.heightFogColor2.value = m_output.heightFogColor2;
			_volume.heightColorBase.value = m_output.heightColorBase;
			_volume.heightColorRange.value = m_output.heightColorRange;
			_volume.colorBlendCenter.value = m_output.colorBlendCenter;
			_volume.colorBlendRadius.value = m_output.colorBlendRadius;
			_volume.startDistance.value = m_output.startDistance;
			_volume.rangeWidth.value = m_output.rangeWidth;
			_volume.fogCutoffDistance.value = m_output.fogCutoffDistance;
			_volume.fogMaxOpacity.value = m_output.fogMaxOpacity;
			_volume.mieSkyBoxHeight.value = m_output.mieSkyBoxHeight;
			_volume.mieSkyBoxDistance.value = m_output.mieSkyBoxDistance;
			_volume.fogLayerTransitionHeight.value = m_output.fogLayerTransitionHeight;
			_volume.fogLayerTransitionWidth.value = m_output.fogLayerTransitionWidth;
			_volume.highFogDensity0.value = m_output.highFogDensity0 / 100f * num;
			_volume.highFogHeightFalloff0.value = m_output.highFogHeightFalloff0 / 100f;
			_volume.highFogDensity1.value = m_output.highFogDensity1 / 100f * num;
			_volume.highFogHeightFalloff1.value = m_output.highFogHeightFalloff1 / 100f;
			_volume.highFogDensity2.value = m_output.highFogDensity2 / 100f * num;
			_volume.highFogHeightFalloff2.value = m_output.highFogHeightFalloff2 / 100f;
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		ExponentialHeightFogTheme exponentialHeightFogTheme = new ExponentialHeightFogTheme();
		m_themes.Add(exponentialHeightFogTheme);
		return exponentialHeightFogTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as ExponentialHeightFogTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	public override void OnCalibration()
	{
		if (calibration != null)
		{
			calibration(ref m_output);
		}
	}
}
