using System;
using System.Collections.Generic;
using UnityEngine;

namespace XInputTouch;

public class XTouchInfo
{
	public int Index;

	public float Age;

	public bool Set;

	public bool LastSet;

	public bool Tap;

	public int TapCount;

	public bool Swipe;

	public bool Expired;

	public float LastPressure;

	public float Pressure;

	public Vector2 StartScreenPosition;

	public Vector2 LastScreenPosition;

	public Vector2 ScreenPosition;

	public bool StartedOverGui;

	public List<XInputSnapShot> Snapshots = new List<XInputSnapShot>(1000);

	public bool IsActive => XInputTouchManager.Touches.Contains(this);

	public float SnapshotDuration
	{
		get
		{
			if (Snapshots.Count > 0)
			{
				return Age - Snapshots.get_Item(0).Age;
			}
			return 0f;
		}
	}

	public bool IsOverGui => XInputTouchManager.PointOverGui(ScreenPosition);

	public bool Down
	{
		get
		{
			if (Set)
			{
				return !LastSet;
			}
			return false;
		}
	}

	public bool Up
	{
		get
		{
			if (!Set)
			{
				return LastSet;
			}
			return false;
		}
	}

	public Vector2 LastSnapshotScreenDelta
	{
		get
		{
			int count = Snapshots.Count;
			if (count > 0)
			{
				XInputSnapShot xInputSnapShot = Snapshots.get_Item(count - 1);
				if (xInputSnapShot != null)
				{
					return ScreenPosition - xInputSnapShot.ScreenPosition;
				}
			}
			return Vector2.zero;
		}
	}

	public Vector2 LastSnapshotScaledDelta => LastSnapshotScreenDelta * XInputTouchManager.ScalingFactor;

	public Vector2 ScreenDelta => ScreenPosition - LastScreenPosition;

	public Vector2 ScaledDelta => ScreenDelta * XInputTouchManager.ScalingFactor;

	public Vector2 SwipeScreenDelta => ScreenPosition - StartScreenPosition;

	public Vector2 SwipeScaledDelta => SwipeScreenDelta * XInputTouchManager.ScalingFactor;

	public Ray GetRay(Camera camera = null)
	{
		camera = XInputTouchManager.GetCamera(camera);
		if (camera != null)
		{
			return camera.ScreenPointToRay(ScreenPosition);
		}
		Debug.LogError("Failed to find camera. Either tag your cameras MainCamera, or set one in this component.");
		return default;
	}

	public Ray GetStartRay(Camera camera = null)
	{
		camera = XInputTouchManager.GetCamera(camera);
		if (camera != null)
		{
			return camera.ScreenPointToRay(StartScreenPosition);
		}
		Debug.LogError("Failed to find camera. Either tag your cameras MainCamera, or set one in this component.");
		return default;
	}

	public Vector2 GetSnapshotScreenDelta(float deltaTime)
	{
		return ScreenPosition - GetSnapshotScreenPosition(Age - deltaTime);
	}

	public Vector2 GetSnapshotScaledDelta(float deltaTime)
	{
		return GetSnapshotScreenDelta(deltaTime) * XInputTouchManager.ScalingFactor;
	}

	public Vector2 GetSnapshotScreenPosition(float targetAge)
	{
		Vector2 screenPosition = ScreenPosition;
		XInputSnapShot.TryGetScreenPosition(Snapshots, targetAge, ref screenPosition);
		return screenPosition;
	}

	public Vector3 GetSnapshotWorldPosition(float targetAge, float distance, Camera camera = null)
	{
		camera = XInputTouchManager.GetCamera(camera);
		if (camera != null)
		{
			Vector2 snapshotScreenPosition = GetSnapshotScreenPosition(targetAge);
			Vector3 position = new Vector3(snapshotScreenPosition.x, snapshotScreenPosition.y, distance);
			return camera.ScreenToWorldPoint(position);
		}
		Debug.LogError("Failed to find camera. Either tag your cameras MainCamera, or set one in this component.");
		return default;
	}

	public float GetRadians(Vector2 referencePoint)
	{
		return Mathf.Atan2(ScreenPosition.x - referencePoint.x, ScreenPosition.y - referencePoint.y);
	}

	public float GetDegrees(Vector2 referencePoint)
	{
		return GetRadians(referencePoint) * 57.29578f;
	}

	public float GetLastRadians(Vector2 referencePoint)
	{
		return Mathf.Atan2(LastScreenPosition.x - referencePoint.x, LastScreenPosition.y - referencePoint.y);
	}

	public float GetLastDegrees(Vector2 referencePoint)
	{
		return GetLastRadians(referencePoint) * 57.29578f;
	}

	public float GetDeltaRadians(Vector2 referencePoint)
	{
		return GetDeltaRadians(referencePoint, referencePoint);
	}

	public float GetDeltaRadians(Vector2 referencePoint, Vector2 lastReferencePoint)
	{
		float lastRadians = GetLastRadians(lastReferencePoint);
		float radians = GetRadians(referencePoint);
		float num = Mathf.Repeat(lastRadians - radians, MathF.PI * 2f);
		if (num > MathF.PI)
		{
			num -= MathF.PI * 2f;
		}
		return num;
	}

	public float GetDeltaDegrees(Vector2 referencePoint)
	{
		return GetDeltaRadians(referencePoint, referencePoint) * 57.29578f;
	}

	public float GetDeltaDegrees(Vector2 referencePoint, Vector2 lastReferencePoint)
	{
		return GetDeltaRadians(referencePoint, lastReferencePoint) * 57.29578f;
	}

	public float GetScreenDistance(Vector2 point)
	{
		return Vector2.Distance(ScreenPosition, point);
	}

	public float GetScaledDistance(Vector2 point)
	{
		return GetScreenDistance(point) * XInputTouchManager.ScalingFactor;
	}

	public float GetLastScreenDistance(Vector2 point)
	{
		return Vector2.Distance(LastScreenPosition, point);
	}

	public float GetLastScaledDistance(Vector2 point)
	{
		return GetLastScreenDistance(point) * XInputTouchManager.ScalingFactor;
	}

	public float GetStartScreenDistance(Vector2 point)
	{
		return Vector2.Distance(StartScreenPosition, point);
	}

	public float GetStartScaledDistance(Vector2 point)
	{
		return GetStartScreenDistance(point) * XInputTouchManager.ScalingFactor;
	}

	public Vector3 GetStartWorldPosition(float distance, Camera camera = null)
	{
		camera = XInputTouchManager.GetCamera(camera);
		if (camera != null)
		{
			Vector3 position = new Vector3(StartScreenPosition.x, StartScreenPosition.y, distance);
			return camera.ScreenToWorldPoint(position);
		}
		Debug.LogError("Failed to find camera. Either tag your cameras MainCamera, or set one in this component.");
		return default;
	}

	public Vector3 GetLastWorldPosition(float distance, Camera camera = null)
	{
		camera = XInputTouchManager.GetCamera(camera);
		if (camera != null)
		{
			Vector3 position = new Vector3(LastScreenPosition.x, LastScreenPosition.y, distance);
			return camera.ScreenToWorldPoint(position);
		}
		Debug.LogError("Failed to find camera. Either tag your cameras MainCamera, or set one in this component.");
		return default;
	}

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

	public Vector3 GetWorldDelta(float distance, Camera camera = null)
	{
		return GetWorldDelta(distance, distance, camera);
	}

	public Vector3 GetWorldDelta(float lastDistance, float distance, Camera camera = null)
	{
		camera = XInputTouchManager.GetCamera(camera);
		if (camera != null)
		{
			return GetWorldPosition(distance, camera) - GetLastWorldPosition(lastDistance, camera);
		}
		Debug.LogError("Failed to find camera. Either tag your cameras MainCamera, or set one in this component.");
		return default;
	}

	public void ClearSnapshots(int count = -1)
	{
		if (count > 0 && count <= Snapshots.Count)
		{
			for (int i = 0; i < count; i++)
			{
				XInputSnapShot.InactiveSnapshots.Add(Snapshots.get_Item(i));
			}
			Snapshots.RemoveRange(0, count);
		}
		else if (count < 0)
		{
			XInputSnapShot.InactiveSnapshots.AddRange(Snapshots);
			Snapshots.Clear();
		}
	}

	public void RecordSnapshot()
	{
		XInputSnapShot xInputSnapShot = XInputSnapShot.Pop();
		xInputSnapShot.Age = Age;
		xInputSnapShot.ScreenPosition = ScreenPosition;
		Snapshots.Add(xInputSnapShot);
	}
}
