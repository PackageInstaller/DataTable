using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessResManager : Singleton<DormProcessResManager>
{
	public static bool LoadScene(string scenePath)
	{
		return false;
	}

	public static void UnloadScene(string lastScenePath)
	{
	}

	public static AssetOperation LoadRes<T>(string path) where T : Object
	{
		return AssetManager.Instance.LoadAssetSync<T>(path, EAssetOperationModule.Story);
	}

	public static GameObject LoadRes(string path, out GameObject goReference, Transform parent = null)
	{
		goReference = null;
		return null;
	}

	public static void UnLoadRes(GameObject obj)
	{
		if (DormProcessManager.IsEditingMode)
		{
			Object.DestroyImmediate(obj);
		}
		else
		{
			DormProcessLog.LogError("addressable ");
		}
	}
}
