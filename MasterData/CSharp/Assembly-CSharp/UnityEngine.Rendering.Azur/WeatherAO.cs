using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherAO : WeatherBaseModule
{
	[SerializeField]
	private AOOutput m_output = new AOOutput();

	[SerializeField]
	public AOSetting m_setting = new AOSetting();

	[SerializeField]
	[NonReorderable]
	public List<AOTheme> m_themes = new List<AOTheme>();

	private AmbientOcclusion _aoVolume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<AmbientOcclusion>(out _aoVolume);
		UpdateVolume();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		_aoVolume = null;
	}

	private void EnableOverride(AmbientOcclusion ao)
	{
		ao.sceneStrength.overrideState = true;
		ao.plantStrength.overrideState = true;
		ao.aoColor.overrideState = true;
		ao.hue.overrideState = true;
		ao.saturation.overrideState = true;
		ao.value.overrideState = true;
		ao.highQualityRadius.overrideState = true;
		ao.thickness.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if ((object)_aoVolume != null)
		{
			AmbientOcclusion aoVolume = _aoVolume;
			bool useInteriorAO = m_setting.useInteriorAO;
			EnableOverride(aoVolume);
			AOOutput aOOutput = m_output;
			aoVolume.sceneStrength.value = aOOutput.sceneStrength;
			aoVolume.plantStrength.value = aOOutput.plantStrength;
			aoVolume.thickness.value = m_setting.thickness;
			aoVolume.aoColor.value = aOOutput.color;
			aoVolume.hue.value = aOOutput.hue;
			aoVolume.saturation.value = aOOutput.saturation;
			aoVolume.value.value = aOOutput.value;
			aoVolume.highQualityRadius.value = aOOutput.highQualityRadius;
			if (useInteriorAO)
			{
				aoVolume.useInteriorAO.overrideState = true;
				aoVolume.interiorRadius.overrideState = true;
				aoVolume.interiorPixelSize.overrideState = true;
				aoVolume.interiorSampleCount.overrideState = true;
				aoVolume.useInteriorAO.value = true;
				aoVolume.interiorRadius.value = m_setting.radius;
				aoVolume.interiorPixelSize.value = m_setting.pixelSize;
				aoVolume.interiorSampleCount.value = m_setting.sampleStepCount;
			}
			else
			{
				aoVolume.useInteriorAO.value = false;
			}
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		AOTheme aOTheme = new AOTheme();
		m_themes.Add(aOTheme);
		return aOTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as AOTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
