using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[AssetReference("Assets/Arts/Scene/Common/PWeather/Moon/pre_weathermoon.prefab")]
public class WeatherMoon : WeatherBaseModule
{
	public delegate void CallbackFunction(ref MoonOutput moonOutput);

	[SerializeField]
	private MoonOutput m_output = new MoonOutput();

	[SerializeField]
	public MoonSetting m_setting = new MoonSetting();

	[SerializeField]
	[NonReorderable]
	public List<MoonTheme> m_themes = new List<MoonTheme>();

	private MoonShaftVolume _moonShaftVolume;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionOutput output => m_output;

	protected override FunctionSeason season => null;

	public override int Priority => 0;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
		if (m_setting.orbitParameterMode == EMoonOrbitParameterMode.WeatherCurve)
		{
			m_setting.Update(gameObject, time);
		}
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<MoonShaftVolume>(out _moonShaftVolume);
		UpdateVolume();
	}

	private void EnableOverride(MoonShaftVolume msv)
	{
		msv.enable.Override(x: true);
		msv.blurRadius.overrideState = true;
		msv.intensity.overrideState = true;
		msv.lightRadius.overrideState = true;
		msv.lightShaftsColor.overrideState = true;
		msv.thresholdColor.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if ((object)_moonShaftVolume != null)
		{
			MoonShaftVolume moonShaftVolume = _moonShaftVolume;
			if (!moonShaftVolume.enable.value)
			{
				EnableOverride(moonShaftVolume);
			}
			moonShaftVolume.thresholdColor.value = m_output.thresholdColor;
			moonShaftVolume.lightShaftsColor.value = m_output.shaftColor;
			moonShaftVolume.blurRadius.value = m_output.shaftRadius;
			moonShaftVolume.intensity.value = m_output.shaftIntensity;
			moonShaftVolume.lightRadius.value = m_output.lightRadius;
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		MoonTheme moonTheme = new MoonTheme();
		m_themes.Add(moonTheme);
		return moonTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as MoonTheme);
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
