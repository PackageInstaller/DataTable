using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using Lean.Touch;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIRoomDrag : MonoBehaviour
{
	public List<GameObject> ignoreUINodes;

	public bool printUIBlock;

	public Rect touchArea;

	private List<LeanFinger> _tempFingers = new List<LeanFinger>();

	private HashSet<LeanFinger> _activeFingers = new HashSet<LeanFinger>();

	private List<GameObject> _ignoreGraphics = new List<GameObject>();

	public event Action<float> onScale;

	public event Action<Vector2> onDrag;

	public event Action onTap;

	public event Action<int> onFingerUp;

	private void OnEnable()
	{
		LeanTouch.OnGesture += OnTouchGesture;
		LeanTouch.OnFingerTap += OnTouchTap;
		LeanTouch.OnFingerUp += OnTouchUp;
		if (ignoreUINodes == null || ignoreUINodes.Count <= 0)
		{
			return;
		}
		foreach (GameObject ignoreUINode in ignoreUINodes)
		{
			Graphic[] componentsInChildren = ignoreUINode.GetComponentsInChildren<Graphic>(includeInactive: true);
			foreach (Graphic graphic in componentsInChildren)
			{
				_ignoreGraphics.Add(graphic.gameObject);
			}
		}
	}

	private void OnDisable()
	{
		LeanTouch.OnGesture -= OnTouchGesture;
		LeanTouch.OnFingerTap -= OnTouchTap;
		LeanTouch.OnFingerUp -= OnTouchUp;
		_ignoreGraphics.Clear();
	}

	private void OnTouchGesture(List<LeanFinger> fingers)
	{
		_tempFingers.Clear();
		foreach (LeanFinger finger in fingers)
		{
			if (IsFingerInArea(finger) && !IsOverUI(finger) && !finger.Up)
			{
				_tempFingers.Add(finger);
				_activeFingers.Add(finger);
			}
		}
		if (_tempFingers.Count != 0 && !OnTryPinchScale(_tempFingers))
		{
			OnTryDrag(_tempFingers);
		}
	}

	private void OnTouchTap(LeanFinger finger)
	{
		if (IsFingerInArea(finger) && !IsOverUI(finger))
		{
			onTap?.Invoke();
		}
	}

	private void OnTouchUp(LeanFinger finger)
	{
		if (_activeFingers.Remove(finger))
		{
			onFingerUp?.Invoke(_activeFingers.Count);
		}
	}

	private bool OnTryDrag(List<LeanFinger> fingers)
	{
		Vector2 screenDelta = LeanGesture.GetScreenDelta(fingers);
		if (screenDelta != Vector2.zero)
		{
			onDrag?.Invoke(screenDelta);
			return true;
		}
		return false;
	}

	private bool OnTryPinchScale(List<LeanFinger> fingers)
	{
		float pinchScale = LeanGesture.GetPinchScale(fingers);
		if (pinchScale != 1f)
		{
			onScale?.Invoke(pinchScale);
			return true;
		}
		return false;
	}

	private bool IsFingerInArea(LeanFinger f)
	{
		if (touchArea == Rect.zero)
		{
			return true;
		}
		return touchArea.Contains(f.ScreenPosition);
	}

	private bool IsOverUI(LeanFinger f)
	{
		List<RaycastResult> list = LeanTouch.RaycastGui(f.ScreenPosition);
		if (list.Count == 0)
		{
			return false;
		}
		RaycastResult raycastResult = list.get_Item(0);
		if (_ignoreGraphics.Contains(raycastResult.gameObject))
		{
			return false;
		}
		if (printUIBlock)
		{
			LogGame.LogWarning("被UI [" + raycastResult.gameObject.transform.GetFullPath() + "] 阻挡");
		}
		return true;
	}
}
