#define LOG_WARNING
using CSnap.Core;
using CSnap.Gameplay;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public static class MonoUtility
{
	public static float GetRadius(GameObject gameObject)
	{
		float num = -1f;
		Collider component = gameObject.GetComponent<Collider>();
		TPSBaseEntityActor component2 = gameObject.GetComponent<TPSBaseEntityActor>();
		if (component != null)
		{
			num = Mathf.Max(component.bounds.extents.x, component.bounds.extents.z);
		}
		if (num <= 0f && component2 is IColliderDetail colliderDetail)
		{
			num = colliderDetail.GetRadius();
		}
		Mathf.Approximately(-1f, num);
		if (Mathf.Approximately(-1f, num))
		{
			Log.Warning("无法找到" + gameObject.name + "的半径");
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
			Log.Warning("尝试获取GameObject的高度，但是GameObject为空");
			return -1f;
		}
		Collider component = gameObject.GetComponent<Collider>();
		TPSBaseEntityActor component2 = gameObject.GetComponent<TPSBaseEntityActor>();
		if (component != null)
		{
			num = component.bounds.size.y;
		}
		if (num <= 0f && component2 is IColliderDetail colliderDetail)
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

	public static float GetHeight<T>(T obj) where T : IColliderDetail
	{
		return obj?.GetHeight() ?? 0f;
	}

	public static float GetRadius<T>(T obj) where T : IColliderDetail
	{
		return obj?.GetRadius() ?? 0f;
	}

	public static float GetHeight(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return 0f;
		}
		if (!(world.GetEntityActor<TPSBaseEntityActor>(entity) is IColliderDetail colliderDetail))
		{
			return 0f;
		}
		return colliderDetail.GetHeight();
	}

	public static float GetRadius(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return 0f;
		}
		if (!(world.GetEntityActor<TPSBaseEntityActor>(entity) is IColliderDetail colliderDetail))
		{
			return 0f;
		}
		return colliderDetail.GetRadius();
	}
}
