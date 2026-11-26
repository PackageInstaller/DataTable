using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class Gesture : BaseFinger, ICloneable
{
	public float deltaPinch;

	public ETouchEvent eventType;

	public object Clone()
	{
		return MemberwiseClone();
	}

	public Vector3 GetTouchToWorldPoint(float z)
	{
		return Camera.main.ScreenToWorldPoint(new Vector3(position.x, position.y, z));
	}

	public Vector3 GetTouchToWorldPoint(Vector3 position3D)
	{
		return Camera.main.ScreenToWorldPoint(new Vector3(position.x, position.y, Camera.main.transform.InverseTransformPoint(position3D).z));
	}

	public Vector2 NormalizedPosition()
	{
		return new Vector2(100f / (float)Screen.width * position.x / 100f, 100f / (float)Screen.height * position.y / 100f);
	}

	public bool IsOverUIElement()
	{
		if (fingerId < 0)
		{
			return isOverUI;
		}
		return ScreenTouch.IsFingerOverUIElement(fingerId);
	}

	public bool IsOverRectTransform(RectTransform tr, Camera camera = null)
	{
		if (camera == null)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(tr, position, null);
		}
		return RectTransformUtility.RectangleContainsScreenPoint(tr, position, camera);
	}

	public GameObject GetCurrentFirstPickedUIElement(bool isTwoFinger = false)
	{
		return ScreenTouch.GetCurrentPickedUIElement(fingerId, isTwoFinger);
	}

	public GameObject GetCurrentPickedObject(bool isTwoFinger = false)
	{
		return ScreenTouch.GetCurrentPickedObject(fingerId, isTwoFinger);
	}

	public int GetPointerId()
	{
		return ScreenTouch.GetPointerId();
	}

	public int GetFingerId()
	{
		return fingerId;
	}
}
