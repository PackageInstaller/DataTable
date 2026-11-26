using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[AssetReference("Assets/Arts/Scene/Common/PWeather/Sun/pre_weathersun.prefab")]
public class WeatherSun : WeatherBaseModule
{
	public delegate void CallbackFunction(ref SunOutput sunOutput);

	[SerializeField]
	private SunOutput m_output = new SunOutput();

	[SerializeField]
	public SunSetting m_setting = new SunSetting();

	[NonReorderable]
	[SerializeField]
	public List<SunTheme> m_themes = new List<SunTheme>();

	private LightShaftVolume _sunShaftVolume;

	private Flare _flareVolume;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionOutput output => m_output;

	protected override FunctionSeason season => null;

	public override int Priority => 0;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
		if (m_setting.orbitParameterMode == ESunOrbitParameterMode.WeatherCurve)
		{
			m_setting.Update(gameObject, time);
		}
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<LightShaftVolume>(out _sunShaftVolume);
		ctrl.RegisterVolumeComponent<Flare>(out _flareVolume);
		if (_flareVolume != null)
		{
			_flareVolume.active = true;
			EnableFlareOverride(_flareVolume);
		}
		UpdateVolume();
	}

	private void EnableOverride(LightShaftVolume lsv)
	{
		lsv.enable.Override(x: true);
		lsv.blurRadius.overrideState = true;
		lsv.intensity.overrideState = true;
		lsv.lightRadius.overrideState = true;
		lsv.lightShaftsColor.overrideState = true;
		lsv.thresholdColor.overrideState = true;
	}

	private void EnableFlareOverride(Flare flare)
	{
		flare.isEnabled.Override(x: true);
		flare.flareMode.overrideState = true;
		flare.lightDir.overrideState = true;
		flare.flareIntensity.overrideState = true;
		flare.flareRemap.overrideState = true;
		flare.flareColor.overrideState = true;
		flare.flareThreshold.overrideState = true;
		flare.shadowIntensity.overrideState = true;
		flare.shadowRemap.overrideState = true;
		flare.shadowColor.overrideState = true;
		flare.shadowThreshold.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if (_sunShaftVolume == null)
		{
			return;
		}
		LightShaftVolume sunShaftVolume = _sunShaftVolume;
		if (!sunShaftVolume.enable.value)
		{
			EnableOverride(sunShaftVolume);
		}
		SunOutput sunOutput = m_output;
		sunShaftVolume.thresholdColor.value = sunOutput.thresholdColor;
		sunShaftVolume.lightShaftsColor.value = sunOutput.shaftColor;
		sunShaftVolume.blurRadius.value = sunOutput.shaftRadius;
		sunShaftVolume.intensity.value = sunOutput.shaftIntensity;
		sunShaftVolume.lightRadius.value = sunOutput.lightRadius;
		if (_flareVolume != null)
		{
			if (!_flareVolume.isEnabled.value)
			{
				EnableFlareOverride(_flareVolume);
			}
			FlareMode flareMode = (((sunOutput.flareIntensity > 0f || sunOutput.flareShadowIntensity > 0f) && sunOutput.flareMode != FlareMode.None) ? sunOutput.flareMode : FlareMode.None);
			_flareVolume.flareMode.value = flareMode;
			_flareVolume.flareIntensity.value = sunOutput.flareIntensity;
			_flareVolume.flareColor.value = sunOutput.flareColor;
			_flareVolume.flareThreshold.value = sunOutput.flareThreshold;
			_flareVolume.flareRemap.value = new Vector2(sunOutput.flareRemapMin, sunOutput.flareRemapMax);
			_flareVolume.shadowIntensity.value = sunOutput.flareShadowIntensity;
			_flareVolume.shadowColor.value = sunOutput.flareShadowColor;
			_flareVolume.shadowThreshold.value = sunOutput.flareShadowThreshold;
			_flareVolume.shadowRemap.value = new Vector2(sunOutput.flareShadowRemapMin, sunOutput.flareShadowRemapMax);
			_flareVolume.lightDir.value = new Vector3(sunOutput.lightDirX, sunOutput.lightDirY, sunOutput.lightDirZ);
			if (flareMode == FlareMode.WorldSpace && m_setting != null && m_setting.light != null)
			{
				_flareVolume.lightDir.value = m_setting.light.transform.forward;
			}
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		SunTheme sunTheme = new SunTheme
		{
			themeName = title
		};
		m_themes.Add(sunTheme);
		return sunTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as SunTheme);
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
