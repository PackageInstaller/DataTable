using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public static class CameraPosStreamingDebug
{
	private static bool s_Watching;

	private const float MoveThreshold = 1f;

	public static bool IsWatching => s_Watching;

	public static void BeginWatch()
	{
		s_Watching = true;
	}

	public static void EndWatch()
	{
		if (s_Watching)
		{
			s_Watching = false;
		}
	}

	public static Vector3 CaptureCamPos()
	{
		if (!s_Watching || CameraManager.mainCamera == null)
		{
			return Vector3.zero;
		}
		return CameraManager.mainCamera.transform.position;
	}

	public static void Notify(string mark, Vector3 beforePos)
	{
		if (!s_Watching || CameraManager.mainCamera == null)
		{
			return;
		}
		Vector3 position = CameraManager.mainCamera.transform.position;
		if (!(Vector3.Distance(beforePos, position) <= 1f))
		{
			Transform followTransform = CameraManager.GetFollowTransform();
			GameObject followNode = CameraManager.GetFollowNode();
			if (followTransform != null)
			{
				_ = $"{followTransform.name}:{followTransform.position}";
			}
			if (followNode != null)
			{
				_ = $"{followNode.name}:{followNode.transform.position}";
			}
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid() && controllingEntity.entity != null)
			{
				controllingEntity.entity.transform.position.ToString();
			}
		}
	}

	public static void OnStreamingDetected(Vector3 from, Vector3 to, Transform traceTransform)
	{
		if (s_Watching)
		{
			Transform followTransform = CameraManager.GetFollowTransform();
			GameObject followNode = CameraManager.GetFollowNode();
			if (followTransform != null)
			{
				_ = $"{followTransform.name}:{followTransform.position}";
			}
			if (followNode != null)
			{
				_ = $"{followNode.name}:{followNode.transform.position}";
			}
			if (traceTransform != null)
			{
				_ = $"{traceTransform.name}:{traceTransform.position}";
			}
		}
	}
}
