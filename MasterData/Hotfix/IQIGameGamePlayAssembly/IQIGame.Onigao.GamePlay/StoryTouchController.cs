using System;
using System.Collections.Generic;
using Lean.Touch;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.GamePlay;

[Obsolete("剧情暂时不再需要搓镜头的功能")]
public class StoryTouchController : TController
{
	private Vector2 _touchLastPos;

	private bool _draging;

	private readonly HashSet<LeanFinger> _touchHold = new HashSet<LeanFinger>();

	private readonly List<LeanFinger> _tempTouchs = new List<LeanFinger>();

	private Action<Vector2> _onDrag;

	private Action _onDragEnd;

	private Action _onClick;

	private Transform _uiBg => (parent as StoryPlayController)?.curUI?.bg;

	public void Initialize(Action<Vector2> onDrag, Action onDragEnd, Action onClick)
	{
		LeanTouch.OnGesture += OnTouch;
		LeanTouch.OnFingerTap += OnTouchEnd;
		LeanTouch.OnFingerUp += OnTouchEnd;
		_onDrag = onDrag;
		_onDragEnd = onDragEnd;
		_onClick = onClick;
	}

	protected override void OnDispose()
	{
		LeanTouch.OnGesture -= OnTouch;
		LeanTouch.OnFingerTap -= OnTouchEnd;
		LeanTouch.OnFingerUp -= OnTouchEnd;
	}

	private void OnTouch(List<LeanFinger> touchs)
	{
		_tempTouchs.Clear();
		foreach (LeanFinger touch in touchs)
		{
			if ((bool)_uiBg)
			{
				List<RaycastResult> list = LeanTouch.RaycastGui(touch.ScreenPosition);
				if (list.Count > 0 && list.get_Item(0).gameObject == _uiBg.gameObject)
				{
					_tempTouchs.Add(touch);
					_touchHold.Add(touch);
				}
			}
			else if (!touch.IsOverGui && !touch.Up)
			{
				_tempTouchs.Add(touch);
				_touchHold.Add(touch);
			}
		}
		if (_tempTouchs.Count != 0)
		{
			Vector2 screenPosition = _tempTouchs.get_Item(0).ScreenPosition;
			if (_touchLastPos == Vector2.zero)
			{
				_touchLastPos = screenPosition;
			}
			Vector2 touchLastPos = _touchLastPos;
			Vector2 drag = screenPosition - touchLastPos;
			if (!_draging && Math.Abs(drag.x) + Math.Abs(drag.y) > 10f)
			{
				_draging = true;
			}
			else if (_draging)
			{
				OnDrag(drag);
			}
			_touchLastPos = screenPosition;
		}
	}

	private void OnTouchEnd(LeanFinger touch)
	{
		if (_touchHold.Remove(touch) && _touchHold.Count == 0)
		{
			if (_draging)
			{
				OnDragEnd();
				_draging = false;
			}
			else
			{
				_onClick?.Invoke();
			}
			_touchLastPos = Vector2.zero;
		}
	}

	private void OnDrag(Vector2 drag)
	{
		_onDrag?.Invoke(drag);
	}

	private void OnDragEnd()
	{
		_draging = false;
		_onDragEnd?.Invoke();
	}
}
