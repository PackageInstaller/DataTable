using System.Collections.Generic;
using UnityEngine.Rendering.Azur.Internal;

namespace UnityEngine.Rendering.Azur;

public class WeatherSkyboxCubemap : WeatherBaseModule
{
	[SerializeField]
	public SkyboxCubemapSetting m_setting = new SkyboxCubemapSetting();

	[SerializeField]
	private SkyboxCubemapOutput m_output = new SkyboxCubemapOutput();

	[SerializeField]
	[NonReorderable]
	public List<SkyboxCubemapTheme> m_themes = new List<SkyboxCubemapTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void UpdateVolume()
	{
		if (isNull)
		{
			SkyLightData.ResetGlobalAmbient();
			return;
		}
		SkyboxCubemapOutput skyboxCubemapOutput = m_output;
		SkyLightData.GlobalAmbientSkyColor = skyboxCubemapOutput.skyColor;
		SkyLightData.GlobalAmbientGroundColor = ((skyboxCubemapOutput.evLightingMode == AmbientMode.Flat) ? skyboxCubemapOutput.skyColor : skyboxCubemapOutput.groundColor);
		SkyLightData.GlobalAmbientEquatorColor = ((skyboxCubemapOutput.evLightingMode == AmbientMode.Flat) ? skyboxCubemapOutput.skyColor : skyboxCubemapOutput.equatorColor);
		SkyLightData.GlobalAmbientSkyValid = true;
	}

	public override FunctionTheme AddTheme(string title)
	{
		SkyboxCubemapTheme skyboxCubemapTheme = new SkyboxCubemapTheme();
		m_themes.Add(skyboxCubemapTheme);
		return skyboxCubemapTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as SkyboxCubemapTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		SkyLightData.ResetGlobalAmbient();
		m_setting.DestroyRuntimeMaterial();
	}
}
