using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherReflection : WeatherBaseModule
{
	[SerializeField]
	private ReflectionSetting m_setting = new ReflectionSetting();

	[SerializeField]
	private ReflectionOutput m_output = new ReflectionOutput();

	[SerializeField]
	[NonReorderable]
	private List<ReflectionTheme> m_themes = new List<ReflectionTheme>();

	private ReflectionVolume _reflectionVolume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<ReflectionVolume>(out _reflectionVolume);
		UpdateVolume();
	}

	private void EnableOverride(ReflectionVolume volume)
	{
		volume.active = true;
		volume.reflectionNormal.overrideState = true;
		volume.reflectionPos.overrideState = true;
		volume.LayerMask.overrideState = true;
	}

	public override void UpdateVolume()
	{
		AzurPlanarReflection.ReflectionPos = m_setting.reflectionPos;
		AzurPlanarReflection.ReflectionNormal = m_setting.reflectionNormal;
		AzurPlanarReflection.ReflectionLayers = m_setting.layerMask;
	}

	private void UpdateSetting(ReflectionVolume volume)
	{
		ReflectionSetting reflectionSetting = m_setting;
		volume.reflectionNormal.value = reflectionSetting.reflectionNormal;
		volume.reflectionPos.value = reflectionSetting.reflectionPos;
		volume.LayerMask.value = reflectionSetting.layerMask;
	}

	public override FunctionTheme AddTheme(string title)
	{
		ReflectionTheme reflectionTheme = new ReflectionTheme();
		m_themes.Add(reflectionTheme);
		return reflectionTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as ReflectionTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
