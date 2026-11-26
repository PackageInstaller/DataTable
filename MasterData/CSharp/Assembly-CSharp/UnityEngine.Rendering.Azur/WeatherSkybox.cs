using System.Collections.Generic;
using UnityEngine.Rendering.Azur.Internal;

namespace UnityEngine.Rendering.Azur;

public class WeatherSkybox : WeatherBaseModule
{
	public delegate void CallbackFunction(ref AmbientMode ambientMode, ref Color skyColor);

	[SerializeField]
	public SkyboxSetting m_setting = new SkyboxSetting();

	[SerializeField]
	private SkyboxOutput m_output = new SkyboxOutput();

	[SerializeField]
	[NonReorderable]
	public List<SkyboxTheme> m_themes = new List<SkyboxTheme>();

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public event CallbackFunction calibration;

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
		SkyboxOutput skyboxOutput = m_output;
		SkyLightData.GlobalAmbientSkyColor = skyboxOutput.skyColor;
		SkyLightData.GlobalAmbientGroundColor = ((skyboxOutput.evLightingMode == AmbientMode.Flat) ? skyboxOutput.skyColor : skyboxOutput.groundColor);
		SkyLightData.GlobalAmbientEquatorColor = ((skyboxOutput.evLightingMode == AmbientMode.Flat) ? skyboxOutput.skyColor : skyboxOutput.equatorColor);
		SkyLightData.GlobalAmbientSkyValid = true;
	}

	public override FunctionTheme AddTheme(string title)
	{
		SkyboxTheme skyboxTheme = new SkyboxTheme();
		m_themes.Add(skyboxTheme);
		return skyboxTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as SkyboxTheme);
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
		Object.DestroyImmediate(m_setting.skyboxMaterialInstance);
	}

	public override void OnCalibration()
	{
		if (calibration != null)
		{
			AmbientMode ambientMode = m_output.evLightingMode;
			Color skyColor = m_output.skyColor;
			calibration(ref ambientMode, ref skyColor);
			m_output.evLightingMode = ambientMode;
			m_output.skyColor = skyColor;
		}
	}
}
