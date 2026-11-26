using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wonderm.VegetationNs;

[ExecuteInEditMode]
public class VegetationRenderer : MonoBehaviour
{
	public Profile profile;

	public RenderSetting setting;

	public Painter painter;

	public Vector3 Shift => setting.shift;

	public static string GetOutputPath(Scene scene)
	{
		return Path.GetDirectoryName(Path.GetDirectoryName(scene.path)).Replace("\\", "/") + "/Vegetation";
	}

	public static void LoadFileAsync<T>(string filePath, Action<T> OnLoad) where T : UnityEngine.Object
	{
		LoadFileInternalAsync(filePath, OnLoad).Forget();
	}

	private static async UniTaskVoid LoadFileInternalAsync<T>(string filePath, Action<T> OnLoad) where T : UnityEngine.Object
	{
		OnLoad?.Invoke(null);
	}

	private void OnEnable()
	{
		if (!(profile == null))
		{
			Initialize();
		}
	}

	public void ForceEnable()
	{
		if (!(profile == null))
		{
			Initialize();
		}
	}

	public void Initialize()
	{
		InitOutputPath();
		if (!Application.isPlaying)
		{
			ClearAll();
			LoadAll();
		}
	}

	public void InitOutputPath()
	{
		Scene activeScene = SceneManager.GetActiveScene();
		profile.outputPath = GetOutputPath(activeScene);
	}

	public LayerInfo GetlayerInfo(int nameHash)
	{
		foreach (LayerInfo layerInfo in profile.datas.layerInfos)
		{
			if (layerInfo.layerHash == nameHash)
			{
				return layerInfo;
			}
		}
		return null;
	}

	private void ClearAll()
	{
		foreach (LayerData plant in profile.plants)
		{
			LayerInfo layerInfo = GetlayerInfo(plant.nameHash);
			if (layerInfo != null)
			{
				if (layerInfo.patchDatas != null)
				{
					layerInfo.patchDatas.Clear();
				}
				else
				{
					layerInfo.patchDatas = new List<PatchData>();
				}
			}
		}
	}

	public void LoadAll(bool log = false)
	{
		foreach (LayerData plant in profile.plants)
		{
			LayerInfo layerInfo = GetlayerInfo(plant.nameHash);
			if (layerInfo == null)
			{
				continue;
			}
			foreach (int patchHash in layerInfo.patchHashes)
			{
				Load(layerInfo, patchHash, log);
			}
		}
	}

	private void Load(LayerInfo layer, int patchHash, bool log = false)
	{
		foreach (PatchData patchData in layer.patchDatas)
		{
			if (patchData.patchHash == patchHash)
			{
				return;
			}
		}
		string path = $"{profile.outputPath}/{layer.name}/ast_{patchHash}.asset";
		LoadFileAsync(path, (PatchData file) =>
		{
			if (file == null)
			{
				if (log)
				{
					Debug.LogError("Missing FIle:\t" + path);
				}
			}
			else if (!layer.patchDatas.Contains(file))
			{
				layer.patchDatas.Add(file);
			}
		});
	}
}
