using CSnap.Client;
using CSnap.Core;
using UnityEngine;

public class PinchScale : MonoBehaviour
{
	private Vector2 LastScenePosition1;

	private Vector2 LastScenePosition2;

	private Vector2 ScenePosition1 = Vector2.zero;

	private Vector2 ScenePosition2 = Vector2.zero;

	private RectTransform rect;

	private bool isMultiTouch;

	private void Awake()
	{
		rect = transform.GetComponent<RectTransform>();
	}

	private void Update()
	{
		if (Input.touchCount >= 2 && IsTouchValid())
		{
			isMultiTouch = true;
			BeginFingers();
			PollFingers();
		}
		else
		{
			isMultiTouch = false;
			LastScenePosition1 = Vector2.zero;
			LastScenePosition2 = Vector2.zero;
			ScenePosition1 = Vector2.zero;
			ScenePosition2 = Vector2.zero;
		}
	}

	private bool IsTouchValid()
	{
		if (RectTransformUtility.RectangleContainsScreenPoint(rect, Input.GetTouch(0).position, MonoSingleton<UIViewManager>.Instance.GetUICamera()) && RectTransformUtility.RectangleContainsScreenPoint(rect, Input.GetTouch(1).position, MonoSingleton<UIViewManager>.Instance.GetUICamera()))
		{
			return true;
		}
		return false;
	}

	private void BeginFingers()
	{
		if (ScenePosition1 != Vector2.zero)
		{
			LastScenePosition1 = ScenePosition1;
		}
		if (ScenePosition2 != Vector2.zero)
		{
			LastScenePosition2 = ScenePosition2;
		}
	}

	private void PollFingers()
	{
		ScenePosition1 = Input.GetTouch(0).position;
		ScenePosition2 = Input.GetTouch(1).position;
	}

	public bool GetPinchScale(out float scale)
	{
		scale = 1f;
		if (isMultiTouch)
		{
			Vector2 screenCenter = GetScreenCenter();
			Vector2 lastScreenCenter = GetLastScreenCenter();
			TryGetPinchScale(screenCenter, lastScreenCenter, ref scale);
			return true;
		}
		return false;
	}

	public bool TryGetPinchScale(Vector2 center, Vector2 lastCenter, ref float scale)
	{
		float screenDistance = GetScreenDistance(center);
		float lastScreenDistance = GetLastScreenDistance(lastCenter);
		if (lastScreenDistance > 0f)
		{
			scale = screenDistance / lastScreenDistance;
			return true;
		}
		return false;
	}

	public Vector2 GetScreenCenter()
	{
		Vector2 center = default;
		TryGetScreenCenter(ref center);
		return center;
	}

	public bool TryGetScreenCenter(ref Vector2 center)
	{
		center = (ScenePosition1 + ScenePosition2) * 0.5f;
		return true;
	}

	public Vector2 GetLastScreenCenter()
	{
		Vector2 center = default;
		TryGetLastScreenCenter(ref center);
		return center;
	}

	public bool TryGetLastScreenCenter(ref Vector2 center)
	{
		center = (LastScenePosition1 + LastScenePosition2) * 0.5f;
		return true;
	}

	public float GetScreenDistance(Vector2 center)
	{
		float distance = 0f;
		TryGetScreenDistance(center, ref distance);
		return distance;
	}

	public bool TryGetScreenDistance(Vector2 center, ref float distance)
	{
		float num = Vector2.Distance(ScenePosition1, center) + Vector2.Distance(ScenePosition2, center);
		distance = num * 0.5f;
		return false;
	}

	public float GetLastScreenDistance(Vector2 center)
	{
		float distance = 0f;
		TryGetLastScreenDistance(center, ref distance);
		return distance;
	}

	public bool TryGetLastScreenDistance(Vector2 center, ref float distance)
	{
		float num = Vector2.Distance(LastScenePosition1, center) + Vector2.Distance(LastScenePosition2, center);
		distance = num * 0.5f;
		return false;
	}
}
