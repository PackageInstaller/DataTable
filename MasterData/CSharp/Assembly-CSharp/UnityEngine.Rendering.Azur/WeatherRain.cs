using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[AssetReference("Assets/Arts/Scene/Common/PWeather/Rain/pre_weatherrain.prefab")]
public class WeatherRain : WeatherBaseModule
{
	[SerializeField]
	public RainSetting m_setting = new RainSetting();

	[SerializeField]
	private RainOutput m_output = new RainOutput();

	[SerializeField]
	[NonReorderable]
	public List<RainTheme> m_themes = new List<RainTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
	}

	protected override void OnEnable()
	{
		enabled = false;
	}

	public override FunctionTheme AddTheme(string title)
	{
		RainTheme rainTheme = new RainTheme();
		m_themes.Add(rainTheme);
		return rainTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as RainTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
