using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WheatherVolumetricCloud : WeatherBaseModule
{
	[SerializeField]
	public VolumetricCloudSetting m_setting = new VolumetricCloudSetting();

	[SerializeField]
	private VolumetricCloudOutput m_output = new VolumetricCloudOutput();

	[SerializeField]
	[NonReorderable]
	public List<VolumetricCloudTheme> m_themes = new List<VolumetricCloudTheme>();

	private VolumetricCloudVolume _volumetricCloudVolume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	private void EnableOverride(VolumetricCloudVolume volume)
	{
		volume.downSampleLevelPara.overrideState = true;
		volume.reprojectTileSizePara.overrideState = true;
		volume.cloudRenderShader.overrideState = true;
		volume.cloudBlendingShader.overrideState = true;
		volume.cloudCombinationShader.overrideState = true;
		volume.cloudBaseTexture.overrideState = true;
		volume.cloudDetailTexture.overrideState = true;
		volume.blueNoiseTexture.overrideState = true;
		volume.weatherTexture.overrideState = true;
		volume.baseNoiseScale.overrideState = true;
		volume.baseNoiseDensityMultiplier.overrideState = true;
		volume.baseNoiseSpeed.overrideState = true;
		volume.detailNoiseScale.overrideState = true;
		volume.detailNoiseDensityMultiplier.overrideState = true;
		volume.detailNoiseSpeed.overrideState = true;
		volume.weatherScale.overrideState = true;
		volume.weatherOffset.overrideState = true;
		volume.stepSize.overrideState = true;
		volume.rayRandomOffsetStrength.overrideState = true;
		volume.absorptionViewDir.overrideState = true;
		volume.absorptionSunDir.overrideState = true;
		volume.absorptionPowder.overrideState = true;
		volume.phaseAnisotropyFactor1.overrideState = true;
		volume.phaseAnisotropyFactor2.overrideState = true;
		volume.fogDistance.overrideState = true;
		volume.topFadeStart.overrideState = true;
		volume.topFadeEnd.overrideState = true;
		volume.cloudCoverage.overrideState = true;
		volume.shadowCoeff.overrideState = true;
		volume.lightMultiplier.overrideState = true;
		volume.ambientColor.overrideState = true;
		volume.boxMin.overrideState = true;
		volume.boxMax.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if ((object)_volumetricCloudVolume != null)
		{
			VolumetricCloudVolume volumetricCloudVolume = _volumetricCloudVolume;
			VolumetricCloudSetting volumetricCloudSetting = m_setting;
			if (!volumetricCloudSetting.useVolumetricCloud)
			{
				volumetricCloudVolume.active = false;
				return;
			}
			volumetricCloudVolume.active = true;
			EnableOverride(volumetricCloudVolume);
			volumetricCloudVolume.downSampleLevelPara.value = volumetricCloudSetting.downSampleLevel;
			volumetricCloudVolume.reprojectTileSizePara.value = volumetricCloudSetting.reprojectTileSize;
			volumetricCloudVolume.cloudRenderShader.value = volumetricCloudSetting.cloudRenderShader;
			volumetricCloudVolume.cloudBlendingShader.value = volumetricCloudSetting.cloudBlendingShader;
			volumetricCloudVolume.cloudCombinationShader.value = volumetricCloudSetting.cloudCombinationShader;
			volumetricCloudVolume.cloudBaseTexture.value = volumetricCloudSetting.cloud;
			volumetricCloudVolume.cloudDetailTexture.value = volumetricCloudSetting.detail;
			volumetricCloudVolume.blueNoiseTexture.value = volumetricCloudSetting.noise;
			volumetricCloudVolume.weatherTexture.value = volumetricCloudSetting.weather;
			volumetricCloudVolume.baseNoiseScale.value = volumetricCloudSetting.baseNoiseScale;
			volumetricCloudVolume.baseNoiseDensityMultiplier.value = volumetricCloudSetting.baseNoiseDensityMultiplier;
			volumetricCloudVolume.baseNoiseSpeed.value = volumetricCloudSetting.baseNoiseSpeed;
			volumetricCloudVolume.detailNoiseScale.value = volumetricCloudSetting.detailNoiseScale;
			volumetricCloudVolume.detailNoiseDensityMultiplier.value = volumetricCloudSetting.detailNoiseDensityMultiplier;
			volumetricCloudVolume.detailNoiseSpeed.value = volumetricCloudSetting.detailNoiseSpeed;
			volumetricCloudVolume.weatherScale.value = volumetricCloudSetting.weatherScale;
			volumetricCloudVolume.weatherOffset.value = volumetricCloudSetting.weatherOffset;
			volumetricCloudVolume.stepSize.value = volumetricCloudSetting.stepSize;
			volumetricCloudVolume.rayRandomOffsetStrength.value = volumetricCloudSetting.rayRandomOffsetStrength;
			volumetricCloudVolume.absorptionViewDir.value = volumetricCloudSetting.absorptionViewDir;
			volumetricCloudVolume.absorptionSunDir.value = volumetricCloudSetting.absorptionSunDir;
			volumetricCloudVolume.absorptionPowder.value = volumetricCloudSetting.absorptionPowder;
			volumetricCloudVolume.phaseAnisotropyFactor1.value = volumetricCloudSetting.phaseAnisotropyFactor1;
			volumetricCloudVolume.phaseAnisotropyFactor2.value = volumetricCloudSetting.phaseAnisotropyFactor2;
			volumetricCloudVolume.fogDistance.value = volumetricCloudSetting.fogDistance;
			volumetricCloudVolume.topFadeStart.value = volumetricCloudSetting.topFadeStart;
			volumetricCloudVolume.topFadeEnd.value = volumetricCloudSetting.topFadeEnd;
			VolumetricCloudOutput volumetricCloudOutput = m_output;
			volumetricCloudVolume.cloudCoverage.value = volumetricCloudOutput.cloudCoverage;
			volumetricCloudVolume.shadowCoeff.value = volumetricCloudOutput.shadowCoeff;
			volumetricCloudVolume.lightMultiplier.value = volumetricCloudOutput.lightMultiplier;
			volumetricCloudVolume.ambientColor.value = volumetricCloudOutput.ambientColor;
			Vector4 value = volumetricCloudVolume.boxMin.value;
			value.y = volumetricCloudOutput.cloudHeight;
			Vector4 value2 = volumetricCloudVolume.boxMax.value;
			value2.x = value.x + volumetricCloudSetting.cloudLength;
			value2.z = value.z + volumetricCloudSetting.cloudWidth;
			value2.y = value.y + volumetricCloudOutput.cloudThickness;
			volumetricCloudVolume.boxMin.value = value;
			volumetricCloudVolume.boxMax.value = value2;
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		VolumetricCloudTheme volumetricCloudTheme = new VolumetricCloudTheme();
		m_themes.Add(volumetricCloudTheme);
		return volumetricCloudTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as VolumetricCloudTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}
}
