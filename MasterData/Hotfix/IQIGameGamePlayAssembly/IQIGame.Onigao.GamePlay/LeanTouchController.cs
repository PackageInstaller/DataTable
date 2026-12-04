using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using Lean.Touch;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.GamePlay;

public class LeanTouchController : IReusableClass
{
	public enum TouchActionType
	{
		None,
		Scale,
		Drag
	}

	private HashSet<TouchActionType> _gestureListenerTypes = new HashSet<TouchActionType>();

	private HashSet<TouchActionType> _fingerUpListenerTypes = new HashSet<TouchActionType>();

	private Action<List<LeanFinger>> _onTouchGesture;

	private Action<LeanFinger> _onFingerUp;

	private GameObject _uiTouchLayer;

	private TouchActionType _curMoveType;

	private Action<float> onPinchScale;

	private Action onPinchFingerAllUp;

	private List<LeanFinger> _tempFingers = new List<LeanFinger>();

	private HashSet<LeanFinger> _fingersNotStartedOverGui = new HashSet<LeanFinger>();

	private Action<Vector2> onDrag;

	private Action onDragEnd;

	public uint MaxStore => 5u;

	public void OnReset()
	{
		DisablePinchScale();
		DisableDrag();
		_onTouchGesture = null;
		_onFingerUp = null;
		_curMoveType = TouchActionType.None;
		_uiTouchLayer = null;
		_tempFingers.Clear();
		_fingersNotStartedOverGui.Clear();
	}

	private void Init()
	{
		_onTouchGesture = OnTouchGesture;
		_onFingerUp = OnFingerUp;
	}

	public static LeanTouchController Create()
	{
		LeanTouchController leanTouchController = ClassPool<LeanTouchController>.Get();
		leanTouchController.Init();
		return leanTouchController;
	}

	public void Put2Pool()
	{
		ClassPool<LeanTouchController>.Put(this);
	}

	public void UseOnUI(GameObject touchLayer)
	{
		_uiTouchLayer = touchLayer;
	}

	private void EnabledGestureListener(TouchActionType type, bool isEnabled)
	{
		if (isEnabled)
		{
			if (_gestureListenerTypes.Count == 0)
			{
				LeanTouch.OnGesture += _onTouchGesture;
			}
			_gestureListenerTypes.Add(type);
		}
		else
		{
			_gestureListenerTypes.Remove(type);
			if (_gestureListenerTypes.Count == 0)
			{
				LeanTouch.OnGesture -= _onTouchGesture;
			}
		}
	}

	private void EnabledFingerUpListener(TouchActionType type, bool isEnabled)
	{
		if (isEnabled)
		{
			if (_fingerUpListenerTypes.Count == 0)
			{
				LeanTouch.OnFingerUp += _onFingerUp;
			}
			_fingerUpListenerTypes.Add(type);
		}
		else
		{
			_fingerUpListenerTypes.Remove(type);
			if (_fingerUpListenerTypes.Count == 0)
			{
				LeanTouch.OnFingerUp -= _onFingerUp;
			}
		}
	}

	private void OnFingerUp(LeanFinger finger)
	{
		if (_fingersNotStartedOverGui.Remove(finger) && _fingersNotStartedOverGui.Count == 0)
		{
			OnFingerUp();
		}
	}

	private void OnTouchGesture(List<LeanFinger> fingers)
	{
		_tempFingers.Clear();
		foreach (LeanFinger finger in fingers)
		{
			if (!IsBlockByUI(finger) && !finger.Up)
			{
				_tempFingers.Add(finger);
				_fingersNotStartedOverGui.Add(finger);
			}
		}
		if (_tempFingers.Count == 0)
		{
			return;
		}
		if (_tempFingers.Count > 1 || _curMoveType == TouchActionType.Scale)
		{
			if (_tempFingers.Count > 1)
			{
				OnTryPinchScale(_tempFingers);
			}
			_curMoveType = TouchActionType.Scale;
		}
		else
		{
			OnTryDrag(_tempFingers);
			_curMoveType = TouchActionType.Drag;
		}
	}

	private bool IsBlockByUI(LeanFinger finger)
	{
		if (_uiTouchLayer != null)
		{
			List<RaycastResult> list = LeanTouch.RaycastGui(finger.ScreenPosition);
			if (list.Count == 0)
			{
				return false;
			}
			return list.get_Item(0).gameObject != _uiTouchLayer;
		}
		return finger.StartedOverGui;
	}

	private void OnTryDrag(List<LeanFinger> fingers)
	{
		Vector2 screenDelta = LeanGesture.GetScreenDelta(fingers);
		if (screenDelta != Vector2.zero)
		{
			onDrag?.Invoke(screenDelta);
		}
	}

	private void OnTryPinchScale(List<LeanFinger> fingers)
	{
		float pinchScale = LeanGesture.GetPinchScale(fingers);
		if (pinchScale != 1f)
		{
			onPinchScale?.Invoke(pinchScale);
		}
	}

	private void OnFingerUp()
	{
		if (_curMoveType == TouchActionType.Scale)
		{
			onPinchFingerAllUp?.Invoke();
			_curMoveType = TouchActionType.None;
		}
		else if (_curMoveType == TouchActionType.Drag)
		{
			onDragEnd?.Invoke();
			_curMoveType = TouchActionType.None;
		}
	}

	public void EnablePinchScale(Action<float> onPinchScale, Action onFingerAllUp)
	{
		EnabledGestureListener(TouchActionType.Scale, isEnabled: true);
		EnabledFingerUpListener(TouchActionType.Scale, isEnabled: true);
		this.onPinchScale = onPinchScale;
		onPinchFingerAllUp = onFingerAllUp;
	}

	public void DisablePinchScale()
	{
		onPinchScale = null;
		onPinchFingerAllUp = null;
		EnabledGestureListener(TouchActionType.Scale, isEnabled: false);
		EnabledFingerUpListener(TouchActionType.Scale, isEnabled: false);
	}

	public void EnableDrag(Action<Vector2> onDrag, Action onDragEnd)
	{
		this.onDrag = onDrag;
		this.onDragEnd = onDragEnd;
		EnabledGestureListener(TouchActionType.Drag, isEnabled: true);
		EnabledFingerUpListener(TouchActionType.Drag, isEnabled: true);
	}

	public void DisableDrag()
	{
		onDrag = null;
		onDragEnd = null;
		EnabledGestureListener(TouchActionType.Drag, isEnabled: false);
		EnabledFingerUpListener(TouchActionType.Drag, isEnabled: false);
	}
}
