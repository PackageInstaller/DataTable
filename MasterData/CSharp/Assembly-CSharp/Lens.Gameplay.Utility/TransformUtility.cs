using UnityEngine;

namespace Lens.Gameplay.Utility;

public class TransformUtility
{
	public static void SetLayerRecursively(Transform obj, int newLayer)
	{
		if (null == obj)
		{
			return;
		}
		obj.gameObject.layer = newLayer;
		foreach (Transform item in obj.transform)
		{
			if (!(null == item))
			{
				SetLayerRecursively(item, newLayer);
			}
		}
	}

	public static void GetPosition(Transform trans, out float x, out float y, out float z)
	{
		x = trans.position.x;
		y = trans.position.y;
		z = trans.position.z;
	}

	public static void SetPosition(Transform trans, float x = 0f, float y = 0f, float z = 0f)
	{
		trans.position = new Vector3(x, y, z);
	}

	public static void GetLocalPosition(Transform trans, out float x, out float y, out float z)
	{
		x = trans.localPosition.x;
		y = trans.localPosition.y;
		z = trans.localPosition.z;
	}

	public static void SetLocalPosition(Transform trans, float x = 0f, float y = 0f, float z = 0f)
	{
		trans.localPosition = new Vector3(x, y, z);
	}

	public static Matrix4x4 CorrectSinglePoint(Matrix4x4 targetInitialTransform, Matrix4x4 centerPointInitialTransform, Matrix4x4 centerPointNewTransform)
	{
		Matrix4x4 matrix4x = centerPointInitialTransform.inverse * targetInitialTransform;
		return centerPointNewTransform * matrix4x;
	}
}
