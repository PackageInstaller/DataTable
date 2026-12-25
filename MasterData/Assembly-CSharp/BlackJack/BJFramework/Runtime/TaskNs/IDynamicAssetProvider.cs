using UnityEngine;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public interface IDynamicAssetProvider
{
	Object AllocDynamicAsset(string p1);

	T AllocDynamicAsset<T>(string p1) where T : Object;

	void ReleaseDynamicAsset(string p1);

	bool CheckAsset(string p1);
}
