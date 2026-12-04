using System.Collections.Generic;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;

namespace Flux;

public static class MonoUtility
{
	private static readonly Dictionary<int, Collider> _colliderCache = new Dictionary<int, Collider>(512);

	public static void ClearCache()
	{
		_colliderCache.Clear();
	}

	public static float GetRadius(GameObject gameObject)
	{
		float num = -1f;
		int instanceID = gameObject.GetInstanceID();
		if (!_colliderCache.TryGetValue(instanceID, out var value))
		{
			value = gameObject.GetComponent<Collider>();
			_colliderCache.Add(instanceID, value);
		}
		EntityActor component = gameObject.GetComponent<EntityActor>();
		if (value != null)
		{
			num = Mathf.Max(value.bounds.extents.x, value.bounds.extents.z);
		}
		else if (component is IColliderDetail colliderDetail)
		{
			num = colliderDetail.GetRadius();
		}
		Mathf.Approximately(-1f, num);
		if (Mathf.Approximately(-1f, num))
		{
			Debug.LogError("无法找到" + gameObject.name + "的半径");
			return 0f;
		}
		return num;
	}

	public static float GetCrouchEyeHeight(GameObject gameObject)
	{
		return GetCenterHeight(gameObject) / 2f;
	}

	public static float GetEyeHeight(GameObject gameObject)
	{
		return GetHeight(gameObject);
	}

	public static float GetUIHeight(GameObject gameObject, bool tryUseViewProxy = false)
	{
		return GetHeight(gameObject, tryUseViewProxy) - 0.4f;
	}

	public static float GetCenterHeight(GameObject gameObject)
	{
		return GetHeight(gameObject) / 2f;
	}

	public static Vector3 GetCenter(GameObject gameObject)
	{
		return gameObject.transform.position + new Vector3(0f, GetCenterHeight(gameObject), 0f);
	}

	public static Vector3 GetFoot(GameObject gameObject)
	{
		return gameObject.transform.position;
	}

	public static Vector3 GetHeightPoint(GameObject gameObject)
	{
		float height = GetHeight(gameObject);
		return GetFoot(gameObject) + new Vector3(0f, height, 0f);
	}

	public static float GetHeight(GameObject gameObject, bool tryUseViewProxy = false)
	{
		float num = -1f;
		if (gameObject == null)
		{
			Debug.LogError("尝试获取GameObject的高度，但是GameObject为空");
			return -1f;
		}
		int instanceID = gameObject.GetInstanceID();
		if (!_colliderCache.TryGetValue(instanceID, out var value))
		{
			value = gameObject.GetComponent<Collider>();
			_colliderCache.Add(instanceID, value);
		}
		EntityActor component = gameObject.GetComponent<EntityActor>();
		if (value != null)
		{
			num = value.bounds.size.y;
		}
		else if (component is IColliderDetail colliderDetail)
		{
			num = colliderDetail.GetHeight();
		}
		Mathf.Approximately(-1f, num);
		if (Mathf.Approximately(-1f, num))
		{
			return 0f;
		}
		return num;
	}
}
