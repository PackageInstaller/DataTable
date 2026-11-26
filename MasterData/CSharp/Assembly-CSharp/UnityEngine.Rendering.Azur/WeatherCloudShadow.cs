using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[CanMultiModule]
public class WeatherCloudShadow : WeatherBaseModule
{
	[SerializeField]
	public CloudShadowSetting m_setting = new CloudShadowSetting();

	[SerializeField]
	private CloudShadowOutput m_output = new CloudShadowOutput();

	[SerializeField]
	[NonReorderable]
	public List<CloudShadowTheme> m_themes = new List<CloudShadowTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	protected override void OnDisable()
	{
		base.OnDisable();
		m_setting.Disable();
	}

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override FunctionTheme AddTheme(string title)
	{
		CloudShadowTheme cloudShadowTheme = new CloudShadowTheme();
		m_themes.Add(cloudShadowTheme);
		return cloudShadowTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as CloudShadowTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
