using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[AssetReference("Assets/Arts/Scene/Common/PWeather/Star/pre_weatherstarnew.prefab")]
public class WeatherStar : WeatherBaseModule
{
	public delegate void CallbackFunction(ref StarOutput starOutput);

	[SerializeField]
	public StarSetting m_setting = new StarSetting();

	[SerializeField]
	private StarOutput m_output = new StarOutput();

	[SerializeField]
	[NonReorderable]
	public List<StarTheme> m_themes = new List<StarTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override FunctionTheme AddTheme(string title)
	{
		StarTheme starTheme = new StarTheme();
		m_themes.Add(starTheme);
		return starTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as StarTheme);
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
			calibration?.Invoke(ref m_output);
		}
	}
}
