using System;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class BiologyUtility
{
	public static Camera GetDefaultCamera()
	{
		Camera camera = Camera.main;
		if (camera != null)
		{
			return camera;
		}
		if (Application.isPlaying && CameraManager.mainCamera != null)
		{
			camera = CameraManager.mainCamera;
		}
		if (camera != null)
		{
			return camera;
		}
		if (camera == null)
		{
			MJLog.LogError("请在场景中添加主相机");
		}
		return camera;
	}

	public static float GetRateInCamera(Camera camera, Transform transform, float halfHeight, float lodBias = 1f)
	{
		if (!camera || !transform)
		{
			return 1f;
		}
		halfHeight = (((double)halfHeight < 0.45) ? 0.45f : halfHeight);
		float num = Mathf.Tan(camera.fieldOfView * 0.5f * (MathF.PI / 180f));
		Vector3 position = camera.transform.position;
		Vector3 position2 = transform.position;
		float y = transform.lossyScale.y;
		float num2 = position.x - position2.x;
		float num3 = position.y - position2.y - halfHeight;
		float num4 = position.z - position2.z;
		float num5 = num2 * num2 + num3 * num3 + num4 * num4;
		if (num5 < 0.01f)
		{
			return 10f;
		}
		float num6 = 1f / Mathf.Sqrt(num5);
		return lodBias * halfHeight * Mathf.Abs(y) * num6 / num;
	}

	public static float GetRateInCamera(Transform transform, float halfHeight, float lodBias = 1f)
	{
		return GetRateInCamera(GetDefaultCamera(), transform, halfHeight, lodBias);
	}

	public static float CalculateDistance(Camera camera, float halfHeight, float screenOccupancyPercentage)
	{
		float num = Mathf.Tan(camera.fieldOfView * 0.5f * (MathF.PI / 180f));
		return halfHeight / (screenOccupancyPercentage * num);
	}

	public static float CalculateDistance(Camera camera, Vector3 center, float halfHeight)
	{
		if (!camera)
		{
			return 1f;
		}
		Vector3 position = camera.transform.position;
		return Vector3.Distance(b: new Vector3(center.x, position.y, center.z), a: position) - halfHeight * 2f;
	}

	public static GameObject CreateGameObject(string name)
	{
		GameObject gameObject = new GameObject(name);
		if (IsConnected(gameObject))
		{
			gameObject.hideFlags = HideFlags.DontSave;
		}
		return gameObject;
	}

	public static Transform CreateTransform(string name)
	{
		return CreateGameObject(name).transform;
	}

	public static void DestroyGameObject(GameObject go)
	{
		if ((bool)go)
		{
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(go);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(go);
			}
		}
	}

	public static void DestroyObject(Transform trans)
	{
		if ((bool)trans)
		{
			DestroyGameObject(trans.gameObject);
		}
	}

	public static bool IsConnected(GameObject target)
	{
		return false;
	}

	public static void ConvertLod6(BiologyAvatar avatar)
	{
	}
}
