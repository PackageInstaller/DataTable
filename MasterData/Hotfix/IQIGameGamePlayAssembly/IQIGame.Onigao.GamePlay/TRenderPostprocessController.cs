using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TRenderPostprocessController : TModuleController
{
	private struct DefaultValue
	{
		public Color vignetteColor;

		public float vignetteIntensity;

		public float vignetteSmoothness;
	}

	private GameObject[] _volumeNodes = new GameObject[2];

	private VignetteVolume[] _volumes = new VignetteVolume[2];

	private DefaultValue[] _defaultValues = new DefaultValue[2];

	public abstract Action<Func<UniTask>> AddPreloadAfterScene { get; }

	protected override void OnModuleGameplayInit()
	{
		AddPreloadAfterScene(Preload);
	}

	private UniTask Preload()
	{
		GameObject gameObject = GameObject.Find("Env");
		if (gameObject == null)
		{
			LogGame.LogError("场景中找不到 Env.");
		}
		PresetVolumeValues(gameObject, "Day/TimeRender/Global Volume", out var volumeNode, out var volume, out var defaultValue);
		_volumeNodes[0] = volumeNode;
		_volumes[0] = volume;
		_defaultValues[0] = defaultValue;
		PresetVolumeValues(gameObject, "Night/TimeRender/Global Volume", out var volumeNode2, out var volume2, out var defaultValue2);
		_volumeNodes[1] = volumeNode2;
		_volumes[1] = volume2;
		_defaultValues[1] = defaultValue2;
		if (volumeNode == null && volumeNode2 == null)
		{
			LogGame.LogError("场景中找不到 Env/(Day|Night)/TimeRender/Global Volume.");
		}
		return UniTask.CompletedTask;
	}

	private void PresetVolumeValues(GameObject envGo, string globalVolumePath, out GameObject volumeNode, out VignetteVolume volume, out DefaultValue defaultValue)
	{
		volume = null;
		defaultValue = default;
		volumeNode = envGo.transform.Find(globalVolumePath)?.gameObject;
		if (volumeNode == null)
		{
			return;
		}
		VolumeEx component = volumeNode.GetComponent<VolumeEx>();
		if (component.CustomVolumes == null)
		{
			LogGame.LogError("当前场景" + globalVolumePath + "节点的VolumeEx组件上缺少正确的配置文件。");
			return;
		}
		foreach (BaseVolume customVolume in component.CustomVolumes)
		{
			if (customVolume is VignetteVolume vignetteVolume)
			{
				volume = vignetteVolume;
				defaultValue = default;
				defaultValue.vignetteColor = vignetteVolume.color.value;
				defaultValue.vignetteIntensity = vignetteVolume.intensity.value;
				defaultValue.vignetteSmoothness = vignetteVolume.smoothness.value;
				break;
			}
		}
	}

	protected override void OnSceneLoaded()
	{
	}

	public void SetVignette(float intensity, float smoothness)
	{
		for (int i = 0; i < 2; i++)
		{
			if (_volumeNodes[i].activeSelf)
			{
				VignetteVolume obj = _volumes[i];
				obj.color.value = Color.black;
				obj.intensity.value = intensity;
				obj.smoothness.value = smoothness;
			}
		}
	}

	public void RevertVignette()
	{
		for (int i = 0; i < 2; i++)
		{
			VignetteVolume obj = _volumes[i];
			obj.color.value = _defaultValues[i].vignetteColor;
			obj.intensity.value = _defaultValues[i].vignetteIntensity;
			obj.smoothness.value = _defaultValues[i].vignetteSmoothness;
		}
	}

	protected override void OnDispose()
	{
		for (int i = 0; i < 2; i++)
		{
			_volumeNodes[i] = null;
			_volumes[i] = null;
		}
	}
}
