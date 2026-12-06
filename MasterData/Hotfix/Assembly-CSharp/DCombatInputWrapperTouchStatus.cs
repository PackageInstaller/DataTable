using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class DCombatInputWrapperTouchStatus
{
	private struct touchInfo(Vector2 in_posScreen, Vector2 in_pos, float in_time)
	{
		public static touchInfo Default = new touchInfo(Vector2.zero, Vector2.zero, 0f);

		public Vector2 PosScreen = in_posScreen;

		public Vector2 Pos = in_pos;

		public float Time = in_time;
	}

	public static float TIME_LONG_PRESS = 0.2f;

	public static float QUICK_SLIDE_TIME = 0.3f;

	public static float QUICK_SLIDE_SPEED = 1f;

	public static float JOYSTICK_MOVE_DISTANCE = 0.01f;

	private int _playerIndex;

	private EnumTouchPhase _phase;

	private List<touchInfo> _listTouch = new List<touchInfo>();

	public EnumTouchPhase Phase => _phase;

	private touchInfo touchHead
	{
		get
		{
			if (_listTouch.Count > 0)
			{
				return _listTouch.get_Item(0);
			}
			return touchInfo.Default;
		}
	}

	private touchInfo touchTail
	{
		get
		{
			if (_listTouch.Count > 0)
			{
				return _listTouch.get_Item(_listTouch.Count - 1);
			}
			return touchInfo.Default;
		}
	}

	private float nowTime => Time.realtimeSinceStartup;

	public void callBack_onTouchPress(Vector2 posScreen, Vector2 pos, EnumTouchPhase anotherTouchPhase, bool legal)
	{
		if (legal)
		{
			_phase = EnumTouchPhase.Pressed;
			_listTouch.Clear();
			addTouchPoint(posScreen, pos, force: true);
		}
		else
		{
			ClearStatus();
		}
	}

	public void callBack_onTouchUpdate(Vector2 posScreen, Vector2 pos, EnumTouchPhase anotherTouchPhase)
	{
		if (_phase != EnumTouchPhase.None)
		{
			addTouchPoint(posScreen, pos, force: false);
		}
	}

	public void callBack_onTouchRelease(Vector2 posScreen, Vector2 pos, EnumTouchPhase anotherTouchPhase)
	{
		if (_phase == EnumTouchPhase.None)
		{
			return;
		}
		addTouchPoint(posScreen, pos, force: true);
		if (_phase == EnumTouchPhase.LongPress)
		{
			if (!DInputDeviceWrapper_unityTouch.OnlyMove)
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLongRelease>()?.Invoke(_playerIndex);
			}
		}
		else if (_phase == EnumTouchPhase.JoyStickMove)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(_playerIndex, ControlAxisDegree.Circle1, Vector2.zero, Vector2.zero, Vector2.zero);
			if (checkSlide(out var out_slideDir))
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickSlide>()?.Invoke(_playerIndex, out_slideDir, touchHead.PosScreen, touchTail.PosScreen);
			}
		}
		else if (_phase == EnumTouchPhase.Pressed)
		{
			if (checkSlide(out var out_slideDir2))
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickSlide>()?.Invoke(_playerIndex, out_slideDir2, touchHead.PosScreen, touchTail.PosScreen);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatClick>()?.Invoke(_playerIndex, touchHead.PosScreen, touchTail.PosScreen);
			}
		}
		ClearStatus();
	}

	public void callBack_updateMe(EnumTouchPhase anotherTouchPhase)
	{
		if (_phase == EnumTouchPhase.None)
		{
			return;
		}
		if (_phase == EnumTouchPhase.Pressed)
		{
			if (touchHead.Time > 0f && nowTime - touchHead.Time > TIME_LONG_PRESS && !checkSlide(out var _))
			{
				if (tryChangePhase(EnumTouchPhase.LongPress, anotherTouchPhase) && !DInputDeviceWrapper_unityTouch.OnlyMove)
				{
					Singleton<SignalManager>.Get().Find<Signal_Input__CombatLongPress>()?.Invoke(_playerIndex, touchHead.PosScreen, touchTail.PosScreen);
				}
			}
			else if (Vector3.Distance(touchHead.Pos, touchTail.Pos) > JOYSTICK_MOVE_DISTANCE && tryChangePhase(EnumTouchPhase.JoyStickMove, anotherTouchPhase))
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(_playerIndex, ControlAxisDegree.Circle3, (touchTail.Pos - touchHead.Pos).normalized, touchHead.PosScreen, touchTail.PosScreen);
			}
		}
		else if (_phase == EnumTouchPhase.LongPress)
		{
			if (!DInputDeviceWrapper_unityTouch.OnlyMove)
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLongKeep>()?.Invoke(_playerIndex, touchHead.PosScreen, touchTail.PosScreen);
			}
		}
		else if (_phase == EnumTouchPhase.JoyStickMove)
		{
			if (Vector3.Distance(touchHead.Pos, touchTail.Pos) > JOYSTICK_MOVE_DISTANCE)
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(_playerIndex, ControlAxisDegree.Circle3, (touchTail.Pos - touchHead.Pos).normalized, touchHead.PosScreen, touchTail.PosScreen);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(_playerIndex, ControlAxisDegree.Circle1, Vector2.zero, Vector2.zero, Vector2.zero);
			}
		}
	}

	public void ForceRefreshStatus()
	{
		if (_phase == EnumTouchPhase.JoyStickMove)
		{
			if (Vector3.Distance(touchHead.Pos, touchTail.Pos) > JOYSTICK_MOVE_DISTANCE)
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(_playerIndex, ControlAxisDegree.Circle3, (touchTail.Pos - touchHead.Pos).normalized, touchHead.PosScreen, touchTail.PosScreen);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(_playerIndex, ControlAxisDegree.Circle1, Vector2.zero, Vector2.zero, Vector2.zero);
			}
		}
	}

	public Vector2 GetAxisDir()
	{
		if (_phase == EnumTouchPhase.JoyStickMove && Vector3.Distance(touchHead.Pos, touchTail.Pos) > JOYSTICK_MOVE_DISTANCE)
		{
			return (touchTail.Pos - touchHead.Pos).normalized;
		}
		return Vector2.zero;
	}

	public void InterruptNowTouch()
	{
		if (_phase == EnumTouchPhase.LongPress)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatLongRelease>()?.Invoke(_playerIndex);
		}
		else if (_phase == EnumTouchPhase.JoyStickMove)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(_playerIndex, ControlAxisDegree.Circle1, Vector2.zero, Vector2.zero, Vector2.zero);
		}
		ClearStatus();
	}

	public void ClearStatus()
	{
		_phase = EnumTouchPhase.None;
		_listTouch.Clear();
	}

	private bool tryChangePhase(EnumTouchPhase changeToPhase, EnumTouchPhase anotherTouchPhase)
	{
		if (anotherTouchPhase == EnumTouchPhase.JoyStickMove && changeToPhase == EnumTouchPhase.JoyStickMove)
		{
			return false;
		}
		if (anotherTouchPhase == EnumTouchPhase.LongPress && (changeToPhase == EnumTouchPhase.LongPress || changeToPhase == EnumTouchPhase.JoyStickMove))
		{
			return false;
		}
		_phase = changeToPhase;
		return true;
	}

	private bool checkSlide(out Vector2 out_slideDir)
	{
		out_slideDir = Vector2.zero;
		if (touchHead.Time > 0f && nowTime - touchHead.Time < QUICK_SLIDE_TIME)
		{
			for (int i = 0; i < _listTouch.Count - 1; i++)
			{
				touchInfo touchInfo2 = _listTouch.get_Item(i);
				touchInfo touchInfo3 = _listTouch.get_Item(i + 1);
				if (!(touchInfo2.Time >= touchInfo3.Time) && Vector2.Distance(touchInfo2.Pos, touchInfo3.Pos) / (touchInfo3.Time - touchInfo2.Time) > QUICK_SLIDE_SPEED)
				{
					out_slideDir = (touchTail.Pos - touchHead.Pos).normalized;
					return true;
				}
			}
		}
		return false;
	}

	private void addTouchPoint(Vector2 posScreen, Vector2 pos, bool force)
	{
		if (force)
		{
			_listTouch.Add(new touchInfo(posScreen, pos, nowTime));
		}
		else if (_phase == EnumTouchPhase.LongPress)
		{
			if (_listTouch.Count > 1)
			{
				_listTouch.set_Item(1, new touchInfo(posScreen, pos, nowTime));
			}
			else
			{
				_listTouch.Add(new touchInfo(posScreen, pos, nowTime));
			}
		}
		else if (_phase == EnumTouchPhase.JoyStickMove)
		{
			if (touchHead.Time > 0f && nowTime - touchHead.Time > QUICK_SLIDE_TIME && _listTouch.Count > 1)
			{
				_listTouch.set_Item(_listTouch.Count - 1, new touchInfo(posScreen, pos, nowTime));
			}
			else
			{
				_listTouch.Add(new touchInfo(posScreen, pos, nowTime));
			}
		}
		else if (_phase == EnumTouchPhase.Pressed)
		{
			_listTouch.Add(new touchInfo(posScreen, pos, nowTime));
		}
	}
}
