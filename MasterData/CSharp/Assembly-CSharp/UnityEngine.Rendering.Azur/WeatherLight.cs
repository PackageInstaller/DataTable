using System.Collections.Generic;
using UnityEngine.Rendering.Azur.Weather;

namespace UnityEngine.Rendering.Azur;

public class WeatherLight : WeatherBaseModule
{
	[SerializeField]
	private LightSetting m_setting = new LightSetting();

	[SerializeField]
	private LightOutput m_output = new LightOutput();

	[SerializeField]
	[NonReorderable]
	public List<LightTheme> m_themes = new List<LightTheme>();

	protected override FunctionOutput output
	{
		get
		{
			if (m_output == null)
			{
				m_output = new LightOutput();
			}
			return m_output;
		}
	}

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override FunctionTheme AddTheme(string title)
	{
		LightTheme lightTheme = new LightTheme();
		m_themes.Add(lightTheme);
		return lightTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as LightTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	private void OnDestroy()
	{
		m_output.Dispose();
		m_output = null;
	}
}
