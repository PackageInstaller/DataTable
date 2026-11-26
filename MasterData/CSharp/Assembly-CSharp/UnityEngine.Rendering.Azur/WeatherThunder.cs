using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[AssetReference("Assets/Arts/Scene/Common/PWeather/Thunder/pre_thunder.prefab")]
public class WeatherThunder : WeatherBaseModule
{
	[SerializeField]
	public ThunderSetting m_setting = new ThunderSetting();

	[SerializeField]
	private ThunderOutput m_output = new ThunderOutput();

	[SerializeField]
	[NonReorderable]
	public List<ThunderTheme> m_themes = new List<ThunderTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override FunctionTheme AddTheme(string title)
	{
		ThunderTheme thunderTheme = new ThunderTheme();
		m_themes.Add(thunderTheme);
		return thunderTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as ThunderTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
