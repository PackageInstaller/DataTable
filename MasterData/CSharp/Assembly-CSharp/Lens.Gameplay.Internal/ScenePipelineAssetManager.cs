using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Internal;

[ExecuteInEditMode]
public class ScenePipelineAssetManager : PipelineAssetManager
{
	private ERenderQuality m_qualityType;

	public GameObject _customPostProcessPrefab;

	public override EPipelineManagerType PipelineManagerType => EPipelineManagerType.Scene;

	protected void OnEnable()
	{
		PipelineAssetManager.s_current = this;
		InitPlatform();
		RefreshRendererData();
		if (p_volumePrefabInstance == null)
		{
			RefreshVolumes();
		}
		if (p_postProcessPrefabInstance == null)
		{
			if (_customPostProcessPrefab == null)
			{
				p_postProcessPrefabHandle = PipelineAssetConstant.LoadStruct<GameObject>.Load(PipelineAssetConstant.postProcessPrefabPath);
				p_postProcessPrefabInstance = Object.Instantiate(p_postProcessPrefabHandle.result, transform);
			}
			else
			{
				p_postProcessPrefabInstance = Object.Instantiate(_customPostProcessPrefab, transform);
			}
			p_postProcessPrefabInstance.hideFlags = HideFlags.DontSave;
		}
		QualityAgent<AzurWeatherBloomSettings> weatherBloom = AzurQualityIDs.WeatherBloom;
		if (weatherBloom != null)
		{
			SetBloomIntensity(weatherBloom.Data.bloomIntensity);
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
		p_volumePrefabHandle = PipelineAssetConstant.LoadStruct<GameObject>.Load(PipelineAssetConstant.GetVolumePrefabPath(m_qualityType));
		p_volumePrefabInstance = Object.Instantiate(p_volumePrefabHandle.result, transform);
		p_volumePrefabInstance.hideFlags = HideFlags.DontSave;
	}
}
