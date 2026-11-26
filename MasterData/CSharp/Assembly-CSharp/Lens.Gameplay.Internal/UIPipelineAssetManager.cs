using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Internal;

[ExecuteInEditMode]
public class UIPipelineAssetManager : PipelineAssetManager
{
	public override EPipelineManagerType PipelineManagerType => EPipelineManagerType.UI;

	protected void OnEnable()
	{
		PipelineAssetManager.s_current = this;
		InitPlatform();
		RefreshRendererData();
		RefreshVolumes();
		if (p_postProcessPrefabInstance == null)
		{
			p_postProcessPrefabHandle = PipelineAssetConstant.LoadStruct<GameObject>.Load(PipelineAssetConstant.uiPostProcessPrefabPath);
			p_postProcessPrefabInstance = Object.Instantiate(p_postProcessPrefabHandle.result, transform);
			p_postProcessPrefabInstance.hideFlags = HideFlags.DontSave;
		}
		QualityAgent<AzurWeatherBloomSettings> weatherBloom = AzurQualityIDs.WeatherBloom;
		if (weatherBloom != null)
		{
			SetBloomIntensity(weatherBloom.Data.bloomIntensityUI);
		}
	}

	protected void OnDisable()
	{
		if (PipelineAssetManager.s_current == this)
		{
			PipelineAssetManager.s_current = null;
		}
		p_dataHandle.Release();
		p_dataHandle = default;
		CoreUtils.Destroy(p_volumePrefabInstance);
		p_volumePrefabHandle.Release();
		p_volumePrefabInstance = null;
		CoreUtils.Destroy(p_postProcessPrefabInstance);
		p_postProcessPrefabHandle.Release();
		p_postProcessPrefabInstance = null;
	}

	private void RefreshVolumes()
	{
		if (!(p_volumePrefabInstance != null))
		{
			p_volumePrefabHandle = PipelineAssetConstant.LoadStruct<GameObject>.Load(PipelineAssetConstant.GetUIVolumePrefabPath());
			p_volumePrefabInstance = Object.Instantiate(p_volumePrefabHandle.result, transform);
			p_volumePrefabInstance.hideFlags = HideFlags.DontSave;
		}
	}
}
