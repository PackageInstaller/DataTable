using UnityEngine;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public interface IDynamicAssetProvider
{
	Object AllocDynamicAsset(string _1);

	T AllocDynamicAsset<T>(string _1) where T : Object;

	void ReleaseDynamicAsset(string _1);

	bool CheckAsset(string _1);
}
