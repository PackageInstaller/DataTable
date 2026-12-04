using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public static class LoadABUtility
{
	public static UniTask<AssetBundle> LoadFromFileAsync(string assetBundleName)
	{
		ResPathType pathType;
		return AssetBundle.LoadFromFileAsync(Singleton<FilePathHelper>.Instance.GetBundlePath(assetBundleName, out pathType), 0u, 16uL).ToUniTask();
	}

	public static AssetBundle LoadFromFile(string assetBundleName)
	{
		return LoadFromFile(assetBundleName, usePersistent: true);
	}

	public static AssetBundle LoadFromFile(string assetBundleName, bool usePersistent)
	{
		ResPathType pathType;
		return AssetBundle.LoadFromFile(usePersistent ? Singleton<FilePathHelper>.Instance.GetBundlePath(assetBundleName, out pathType) : Singleton<FilePathHelper>.Instance.GetStreamingPath("bundles/" + assetBundleName), 0u, 16uL);
	}
}
