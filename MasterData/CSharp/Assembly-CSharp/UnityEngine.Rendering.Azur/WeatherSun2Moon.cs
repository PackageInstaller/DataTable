using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[AssetReference("Assets/Arts/Scene/Common/PWeather/Sun2Moon/pre_weathersun2moon.prefab")]
public class WeatherSun2Moon : WeatherBaseModule
{
	public delegate void CallbackFunction(ref Sun2MoonOutput sun2MoonOutput);

	[SerializeField]
	private Sun2MoonOutput m_output = new Sun2MoonOutput();

	[SerializeField]
	public Sun2MoonSetting m_setting = new Sun2MoonSetting();

	[SerializeField]
	[NonReorderable]
	public List<Sun2MoonTheme> m_themes = new List<Sun2MoonTheme>();

	protected override FunctionSetting setting => m_setting;

	protected override FunctionOutput output => m_output;

	protected override FunctionSeason season => null;

	public override int Priority => 1;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override FunctionTheme AddTheme(string title)
	{
		Sun2MoonTheme sun2MoonTheme = new Sun2MoonTheme();
		m_themes.Add(sun2MoonTheme);
		return sun2MoonTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as Sun2MoonTheme);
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
