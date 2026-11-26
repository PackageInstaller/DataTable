using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherUnderwater : WeatherBaseModule
{
	[SerializeField]
	public UnderwaterSetting m_setting = new UnderwaterSetting();

	[SerializeField]
	private UnderwaterOutput m_output = new UnderwaterOutput();

	[SerializeField]
	[NonReorderable]
	public List<UnderwaterTheme> m_themes = new List<UnderwaterTheme>();

	private UnderwaterVolume _underwaterVolume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	private void EnableOverride(UnderwaterVolume volume)
	{
		volume.isEnabled.Override(x: true);
		volume.fogDistance.overrideState = true;
		volume.fogExpHeight.overrideState = true;
		volume.fogOffset.overrideState = true;
		volume.fogAbsorb.overrideState = true;
		volume.anisotropy.overrideState = true;
		volume.phaseW0.overrideState = true;
		volume.phaseW1.overrideState = true;
		volume.causticsStrength.overrideState = true;
		volume.causticsScale.overrideState = true;
		volume.causticsSpeed.overrideState = true;
		volume.distortStrength.overrideState = true;
		volume.distortScale.overrideState = true;
		volume.distortSpeed.overrideState = true;
		volume.surfaceHeight.overrideState = true;
		volume.surfaceBrightParam.overrideState = true;
		volume.angleBrightParam.overrideState = true;
		volume.brightColor.overrideState = true;
		volume.darkColor.overrideState = true;
		volume.farColor.overrideState = true;
		volume.compute.overrideState = true;
		volume.shader.overrideState = true;
		volume.dither.overrideState = true;
		volume.caustics.overrideState = true;
		volume.noise.overrideState = true;
		volume.distortFade.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if ((object)_underwaterVolume == null)
		{
			return;
		}
		UnderwaterVolume underwaterVolume = _underwaterVolume;
		UnderwaterSetting underwaterSetting = m_setting;
		UnderwaterOutput underwaterOutput = m_output;
		underwaterVolume.active = underwaterSetting.isEnabled;
		if (underwaterSetting.isEnabled)
		{
			if (!underwaterVolume.isEnabled.value)
			{
				EnableOverride(underwaterVolume);
			}
			underwaterVolume.fogDistance.value = underwaterOutput.fogDistance;
			underwaterVolume.fogExpHeight.value = underwaterOutput.fogExpHeight;
			underwaterVolume.fogOffset.value = underwaterOutput.fogOffset;
			underwaterVolume.fogAbsorb.value = underwaterOutput.fogAbsorb;
			underwaterVolume.anisotropy.value = underwaterOutput.anisotropy;
			underwaterVolume.phaseW0.value = underwaterOutput.phaseW0;
			underwaterVolume.phaseW1.value = underwaterOutput.phaseW1;
			underwaterVolume.causticsStrength.value = underwaterSetting.causticsStrength;
			underwaterVolume.causticsScale.value = underwaterSetting.causticsScale;
			underwaterVolume.causticsSpeed.value = underwaterSetting.causticsSpeed;
			underwaterVolume.distortStrength.value = underwaterSetting.distortStrength;
			underwaterVolume.distortScale.value = underwaterSetting.distortScale;
			underwaterVolume.distortSpeed.value = underwaterSetting.distortSpeed;
			underwaterVolume.surfaceHeight.value = underwaterOutput.surfaceHeight;
			underwaterVolume.surfaceBrightParam.value = underwaterOutput.rayBrightParam;
			underwaterVolume.angleBrightParam.value = underwaterOutput.angleBrightParam;
			underwaterVolume.brightColor.value = underwaterOutput.brightColor;
			underwaterVolume.darkColor.value = underwaterOutput.darkColor;
			underwaterVolume.farColor.value = underwaterOutput.farColor;
			underwaterVolume.compute.value = underwaterSetting.compute;
			underwaterVolume.shader.value = underwaterSetting.shader;
			underwaterVolume.dither.value = underwaterSetting.dither;
			underwaterVolume.caustics.value = underwaterSetting.caustics;
			underwaterVolume.noise.value = underwaterSetting.noise;
			underwaterVolume.distortFade.value = underwaterSetting.distortFadeParam;
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		UnderwaterTheme underwaterTheme = new UnderwaterTheme();
		m_themes.Add(underwaterTheme);
		return underwaterTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as UnderwaterTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
