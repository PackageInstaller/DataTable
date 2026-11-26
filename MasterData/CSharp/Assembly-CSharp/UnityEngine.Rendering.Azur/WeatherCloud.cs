using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[CanMultiModule]
[AssetReference("Assets/Arts/Scene/Common/PWeather/Cloud/pre_cloud.prefab")]
public class WeatherCloud : WeatherBaseModule
{
	[SerializeField]
	public CloudSetting m_setting = new CloudSetting();

	[SerializeField]
	private CloudOutput m_output = new CloudOutput();

	[SerializeField]
	[NonReorderable]
	public List<CloudTheme> m_themes = new List<CloudTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override FunctionTheme AddTheme(string title)
	{
		CloudTheme cloudTheme = new CloudTheme();
		m_themes.Add(cloudTheme);
		return cloudTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as CloudTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_setting.customLayerHub0 == null)
		{
			m_setting.customLayer_0.active = false;
		}
		if (m_setting.customLayerHub1 == null)
		{
			m_setting.customLayer_1.active = false;
		}
		if (m_setting.customLayerHub2 == null)
		{
			m_setting.customLayer_2.active = false;
		}
	}
}
