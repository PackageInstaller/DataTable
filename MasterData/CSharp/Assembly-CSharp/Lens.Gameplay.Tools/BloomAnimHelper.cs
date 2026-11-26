using Azur.Gameplay.Log;
using Lens.Gameplay.Internal;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
public class BloomAnimHelper : MonoBehaviour
{
	[Header("Intensity")]
	public bool bloomIntensityEnabled;

	public float bloomIntensity;

	[Header("Tint")]
	public bool bloomTintEnabled;

	public Color bloomTint;

	[Header("Threshold")]
	public bool bloomThresholdEnabled;

	public float bloomThreshold;

	[Header("Scatter")]
	public bool bloomScatterEnabled;

	public float bloomScatter;

	[Header("Clamp")]
	public bool bloomClampEnabled;

	public float bloomClamp;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
		if (isActiveAndEnabled)
		{
			ApplyToUberSetting();
		}
	}

	internal void SyncFromUber()
	{
		Uber sceneUber = PipelineAssetManager.GetSceneUber();
		if ((bool)sceneUber)
		{
			bloomIntensity = sceneUber.bloomIntensity.value;
			bloomTint = sceneUber.bloomTint.value;
			bloomThreshold = sceneUber.bloomThreshold.value;
			bloomScatter = sceneUber.bloomScatter.value;
			bloomClamp = sceneUber.bloomClamp.value;
		}
		else
		{
			MJLog.LogError("[BloomAnimHelper] 同步失败，Uber不存在");
		}
	}

	private void ApplyToUberSetting()
	{
		Uber sceneUber = PipelineAssetManager.GetSceneUber();
		if ((bool)sceneUber)
		{
			if (bloomIntensityEnabled)
			{
				sceneUber.bloomIntensity.value = bloomIntensity;
			}
			if (bloomTintEnabled)
			{
				sceneUber.bloomTint.value = bloomTint;
			}
			if (bloomThresholdEnabled)
			{
				sceneUber.bloomThreshold.value = bloomThreshold;
			}
			if (bloomScatterEnabled)
			{
				sceneUber.bloomScatter.value = bloomScatter;
			}
			if (bloomClampEnabled)
			{
				sceneUber.bloomClamp.value = bloomClamp;
			}
		}
	}
}
