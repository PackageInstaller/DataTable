using System.Collections.Generic;
using UnityEngine.Rendering.Azur.Internal;

namespace UnityEngine.Rendering.Azur;

public class WeatherSkyLightGI : WeatherBaseModule
{
	[SerializeField]
	private SkyLightGISetting m_setting = new SkyLightGISetting();

	[SerializeField]
	private SkyLightGIOutput m_output = new SkyLightGIOutput();

	[SerializeField]
	[NonReorderable]
	private List<SkyLightGITheme> m_themes = new List<SkyLightGITheme>();

	private SkyLightGiVolume _giVolume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<SkyLightGiVolume>(out _giVolume);
		UpdateVolume();
	}

	private void EnableOverride(SkyLightGiVolume volume)
	{
		volume.active = true;
		volume.skyLightSource.overrideState = true;
		volume.skyLightIntensity.overrideState = true;
		volume.tintColorBlendIntensity.overrideState = true;
		volume.directBounceIntensity.overrideState = true;
		volume.indirectBounceIntensity.overrideState = true;
		volume.skyLightVisibility.overrideState = true;
		volume.plantsGiIntensity.overrideState = true;
		volume.metallicBoostIntensity.overrideState = true;
		volume.exposureIntensity.overrideState = true;
		volume.giEnable.overrideState = true;
		volume.skyLightBlendGI.overrideState = true;
		volume.emissionBounceIntensity.overrideState = true;
		volume.localLightIntensity.overrideState = true;
		volume.customProbe.overrideState = true;
	}

	public override void UpdateVolume()
	{
		SkyLightData.GlobalAmbientTintColorIntensity = (isNull ? 0f : m_output.tintColorBlendIntensity);
		SkyLightData.GlobalAmbientTintValid = !isNull;
		if ((object)_giVolume != null)
		{
			SkyLightGiVolume giVolume = _giVolume;
			SkyLightGISetting skyLightGISetting = m_setting;
			SkyLightGIOutput skyLightGIOutput = m_output;
			EnableOverride(giVolume);
			giVolume.skyLightSource.value = skyLightGISetting.skyLightSource;
			giVolume.skyLightIntensity.value = skyLightGIOutput.skyLightIntensity;
			giVolume.tintColorBlendIntensity.value = skyLightGIOutput.tintColorBlendIntensity;
			giVolume.metallicBoostIntensity.value = skyLightGIOutput.metallicBoostIntensity;
			giVolume.exposureIntensity.value = skyLightGIOutput.exposureIntensity;
			giVolume.directBounceIntensity.value = skyLightGISetting.directGiIntensity;
			giVolume.indirectBounceIntensity.value = skyLightGISetting.indirectBounceIntensity;
			giVolume.emissionBounceIntensity.value = skyLightGISetting.emissionBounceIntensity;
			giVolume.localLightIntensity.value = skyLightGISetting.localLightIntensity;
			giVolume.skyLightVisibility.value = skyLightGISetting.skyLightingVisibility;
			giVolume.plantsGiIntensity.value = skyLightGISetting.plantsGiIntensity;
			giVolume.giEnable.value = skyLightGISetting.giEnable;
			giVolume.skyLightBlendGI.value = skyLightGISetting.skyLightingBlendGI;
			giVolume.customProbe.value = skyLightGISetting.customSkyBox;
			giVolume.ssrEnable.value = true;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		SkyLightData.GlobalAmbientTintColorIntensity = 0f;
		SkyLightData.GlobalAmbientTintValid = false;
	}

	public override FunctionTheme AddTheme(string title)
	{
		SkyLightGITheme skyLightGITheme = new SkyLightGITheme();
		m_themes.Add(skyLightGITheme);
		return skyLightGITheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as SkyLightGITheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
