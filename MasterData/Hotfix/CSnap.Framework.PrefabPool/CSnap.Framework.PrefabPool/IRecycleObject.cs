using UnityEngine;

namespace CSnap.Framework.PrefabPool;

public interface IRecycleObject
{
	float RecycleTime { get; }

	IRecylceObjectState State { get; }

	string AssetPath { get; }

	IRecycleObjectLoadingState LoadingState { get; }

	IRecycleObjectError Error { get; }

	GameObject GetGameObject();

	void ActionOnGet();

	void ActionOnDestroy();

	void ActionOnRelease(bool keepParent = false);

	void Release(bool keepParent = false);

	void Dispose();
}
