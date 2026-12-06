using CommonFrameWork;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

public class MiniShootAssetTrackGeneric<T> where T : Object
{
	public string assetPath;

	private T assetsObj;

	public MiniShootAssetTrackGeneric(string path)
	{
		assetPath = path;
		assetsObj = null;
	}

	public T LoadAsset()
	{
		assetsObj = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(assetPath) as T;
		return assetsObj;
	}

	public bool TryGetValue(out T outValue)
	{
		if (null == assetsObj)
		{
			outValue = null;
			return false;
		}
		outValue = assetsObj;
		return true;
	}

	public void UnloadAsset()
	{
		if ((bool)assetsObj)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(assetsObj);
			assetsObj = null;
		}
	}
}
