using System;
using UnityEngine;

namespace CSnap.Framework.PrefabPool;

public interface IObjectPool
{
	Transform Parent { get; }

	Func<string, Transform, GameObject> InstantiateFunc { get; }

	Action<string, Action<GameObject, object>, object, Transform> AsyncInsantiateFunc { get; }

	Func<string, string> m_PathWrapper { get; }

	IRecycleObject Spawn(string path, Transform parent, bool worldPositionStays = false, RecycleType recycleType = RecycleType.SetActive);

	IRecycleObject SpawnAsync(string path, Action<GameObject, object> callback, object param = null, Transform parent = null, bool worldPositionStays = false, RecycleType recycleType = RecycleType.SetActive);

	void Preload(string assetPath, int preloadCount, RecycleType recycleType = RecycleType.SetActive);

	void Release(IRecycleObject iro, bool keepParent = false);

	void Release(GameObject gameObject, bool keepParent = false);

	void Release(GameObject gameObject, float delayTime);

	void Init(Func<string, Transform, GameObject> instantiateFunc, Action<string, Action<GameObject, object>, object, Transform> asyncInsantiateFunc, Func<string, string> pathWrapper, Transform parent);

	int GetTotalCount();

	void Dispose();

	void AddUsed(GameObject obj, IRecycleObject o);

	void CheckDispose(float time);

	void ResetAllLoadingStates();
}
