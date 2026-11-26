using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Azur.Gameplay.UI;

public sealed class CloudTouchBaseInput : BaseInput
{
	private int _stateFrame = -1;

	private bool _allowed = true;

	private bool _cancelTouches;

	public override bool mousePresent
	{
		get
		{
			RefreshState();
			if (_allowed)
			{
				return base.mousePresent;
			}
			return false;
		}
	}

	public override int touchCount
	{
		get
		{
			RefreshState();
			if (!_allowed && !_cancelTouches)
			{
				return 0;
			}
			return base.touchCount;
		}
	}

	public override Touch GetTouch(int index)
	{
		RefreshState();
		Touch touch = base.GetTouch(index);
		if (_cancelTouches)
		{
			touch.phase = TouchPhase.Canceled;
		}
		return touch;
	}

	public override float GetAxisRaw(string axisName)
	{
		RefreshState();
		if (!_allowed)
		{
			return 0f;
		}
		return base.GetAxisRaw(axisName);
	}

	public override bool GetButtonDown(string buttonName)
	{
		RefreshState();
		if (_allowed)
		{
			return base.GetButtonDown(buttonName);
		}
		return false;
	}

	private void RefreshState()
	{
		int frameCount = Time.frameCount;
		if (_stateFrame != frameCount)
		{
			_stateFrame = frameCount;
			bool flag = InputManager.IsUIInputAllowed();
			_cancelTouches = _allowed && !flag;
			_allowed = flag;
		}
	}
}
