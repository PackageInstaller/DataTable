using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherAurora : WeatherBaseModule
{
	[SerializeField]
	private AuroraOutput m_output = new AuroraOutput();

	[SerializeField]
	public AuroraSetting m_setting = new AuroraSetting();

	[SerializeField]
	[NonReorderable]
	public List<AuroraTheme> m_themes = new List<AuroraTheme>();

	private AuroraVolume _auroraVolume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	private void EnableOverride(AuroraVolume volume)
	{
		volume.isEnabled.overrideState = true;
		volume.active = true;
		volume.aurora.overrideState = true;
		volume.noise.overrideState = true;
		volume.dither.overrideState = true;
		volume.downsample.overrideState = true;
		volume.noiseTexResolution.overrideState = true;
		volume.noiseScale.overrideState = true;
		volume.noiseRange.overrideState = true;
		volume.distortScaleSpeed.overrideState = true;
		volume.distortStrength.overrideState = true;
		volume.auroraScaleOffset.overrideState = true;
		volume.auroraRotation.overrideState = true;
		volume.auroraRange.overrideState = true;
		volume.ditherStrength.overrideState = true;
		volume.auroraParams.overrideState = true;
		volume.strength.overrideState = true;
		volume.color.overrideState = true;
		volume.shader.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if ((object)_auroraVolume == null)
		{
			return;
		}
		AuroraVolume auroraVolume = _auroraVolume;
		AuroraSetting auroraSetting = m_setting;
		auroraVolume.active = auroraSetting.isEnabled;
		if (auroraSetting.isEnabled)
		{
			if (!auroraVolume.isEnabled.value)
			{
				EnableOverride(auroraVolume);
			}
			auroraVolume.isEnabled.value = auroraSetting.isEnabled;
			auroraVolume.downsample.value = auroraSetting.downsample;
			auroraVolume.noiseTexResolution.value = auroraSetting.noiseTexResolution;
			auroraVolume.noiseScale.value = auroraSetting.noiseScale;
			auroraVolume.noiseRange.value = auroraSetting.noiseRange;
			auroraVolume.distortScaleSpeed.value = auroraSetting.distortScaleSpeed;
			auroraVolume.distortStrength.value = auroraSetting.distortStrength;
			auroraVolume.auroraScaleOffset.value = auroraSetting.auroraScaleOffset;
			auroraVolume.auroraRange.value = auroraSetting.auroraRange;
			auroraVolume.ditherStrength.value = auroraSetting.ditherStrength;
			auroraVolume.auroraParams.value = new Vector4(auroraSetting.auroraStartHeight, auroraSetting.auroraHeight);
			auroraVolume.color.value = auroraSetting.color;
			auroraVolume.shader.value = auroraSetting.shader;
			auroraVolume.aurora.value = auroraSetting.aurora;
			auroraVolume.noise.value = auroraSetting.noise;
			auroraVolume.dither.value = auroraSetting.dither;
			auroraVolume.strength.value = m_output.strength;
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		AuroraTheme auroraTheme = new AuroraTheme();
		m_themes.Add(auroraTheme);
		return auroraTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as AuroraTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
