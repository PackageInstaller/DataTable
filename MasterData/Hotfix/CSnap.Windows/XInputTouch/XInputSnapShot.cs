using System.Collections.Generic;
using UnityEngine;

namespace XInputTouch;

public class XInputSnapShot
{
	public float Age;

	public Vector2 ScreenPosition;

	public static List<XInputSnapShot> InactiveSnapshots = new List<XInputSnapShot>(1000);

	public Vector3 GetWorldPosition(float distance, Camera camera = null)
	{
		camera = XInputTouchManager.GetCamera(camera);
		if (camera != null)
		{
			Vector3 position = new Vector3(ScreenPosition.x, ScreenPosition.y, distance);
			return camera.ScreenToWorldPoint(position);
		}
		Debug.LogError("Failed to find camera. Either tag your cameras MainCamera, or set one in this component.");
		return default;
	}

	public static XInputSnapShot Pop()
	{
		if (InactiveSnapshots.Count > 0)
		{
			int index = InactiveSnapshots.Count - 1;
			XInputSnapShot result = InactiveSnapshots.get_Item(index);
			InactiveSnapshots.RemoveAt(index);
			return result;
		}
		return new XInputSnapShot();
	}

	public static bool TryGetScreenPosition(List<XInputSnapShot> snapshots, float targetAge, ref Vector2 screenPosition)
	{
		if (snapshots != null && snapshots.Count > 0)
		{
			XInputSnapShot xInputSnapShot = snapshots.get_Item(0);
			if (targetAge <= xInputSnapShot.Age)
			{
				screenPosition = xInputSnapShot.ScreenPosition;
				return true;
			}
			XInputSnapShot xInputSnapShot2 = snapshots.get_Item(snapshots.Count - 1);
			if (targetAge >= xInputSnapShot2.Age)
			{
				screenPosition = xInputSnapShot2.ScreenPosition;
				return true;
			}
			int lowerIndex = GetLowerIndex(snapshots, targetAge);
			int num = lowerIndex + 1;
			XInputSnapShot xInputSnapShot3 = snapshots.get_Item(lowerIndex);
			XInputSnapShot xInputSnapShot4 = ((num < snapshots.Count) ? snapshots.get_Item(num) : xInputSnapShot3);
			float t = Mathf.InverseLerp(xInputSnapShot3.Age, xInputSnapShot4.Age, targetAge);
			screenPosition = Vector2.Lerp(xInputSnapShot3.ScreenPosition, xInputSnapShot4.ScreenPosition, t);
			return true;
		}
		return false;
	}

	public static bool TryGetSnapshot(List<XInputSnapShot> snapshots, int index, ref float age, ref Vector2 screenPosition)
	{
		if (index >= 0 && index < snapshots.Count)
		{
			XInputSnapShot xInputSnapShot = snapshots.get_Item(index);
			age = xInputSnapShot.Age;
			screenPosition = xInputSnapShot.ScreenPosition;
			return true;
		}
		return true;
	}

	public static int GetLowerIndex(List<XInputSnapShot> snapshots, float targetAge)
	{
		if (snapshots != null)
		{
			int count = snapshots.Count;
			if (count > 0)
			{
				for (int num = count - 1; num >= 0; num--)
				{
					if (snapshots.get_Item(num).Age <= targetAge)
					{
						return num;
					}
				}
			}
			return 0;
		}
		return -1;
	}
}
