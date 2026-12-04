using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using Lean.Touch;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandGamepadCtrl : HomeLandSubBaseCtrl
{
	private UIHomeLandInput _uiInput;

	private float _syncMoveElapsedTime;

	private float _moveCheckElapsedTime;

	public bool isMoving { get; private set; }

	public float curJoyStickAngle { get; private set; }

	public bool isActive { get; set; }

	public bool isLock => !isActive;

	public bool isMovable => isActive;

	private FakerPlayerEntity _fakerPlayerEntity => homeLandMainCtrl.FakerPlayer;

	public event Action<LeanFinger> onTouchTap;

	public event Action<List<LeanFinger>> onTouchGesture;

	public event Action<LeanFinger> onTouchUp;

	public event Action<LeanFinger> onTouchDown;

	protected override void OnDispose()
	{
		LeanTouch.OnGesture -= OnTouchGesture;
		LeanTouch.OnFingerTap -= OnTouchTap;
		LeanTouch.OnFingerUp -= OnTouchUp;
		LeanTouch.OnFingerDown -= OnTouchDown;
		onTouchTap = null;
		onTouchGesture = null;
		onTouchUp = null;
		onTouchDown = null;
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	public void Active()
	{
		_uiInput = ManagerCenter.UI.GetEntityUI<UIHomeLandInput>();
		isActive = true;
		LeanTouch.OnGesture += OnTouchGesture;
		LeanTouch.OnFingerTap += OnTouchTap;
		LeanTouch.OnFingerUp += OnTouchUp;
		LeanTouch.OnFingerDown += OnTouchDown;
		AddJoystickListener();
	}

	public void AddJoystickListener()
	{
		if (_uiInput != null)
		{
			_uiInput.Show();
			_uiInput.AddJoystickListener(OnJoystickMove, OnJoystickUp);
		}
	}

	private void OnTouchGesture(List<LeanFinger> fingers)
	{
		if (isActive)
		{
			onTouchGesture?.Invoke(fingers);
		}
	}

	private void OnTouchTap(LeanFinger leanFinger)
	{
		if (isActive)
		{
			onTouchTap?.Invoke(leanFinger);
		}
	}

	private void OnTouchDown(LeanFinger leanFinger)
	{
		if (isActive)
		{
			onTouchDown?.Invoke(leanFinger);
		}
	}

	private void OnTouchUp(LeanFinger leanFinger)
	{
		if (isActive)
		{
			onTouchUp?.Invoke(leanFinger);
		}
	}

	public void OnJoystickMove(JoystickData joystickData)
	{
		_fakerPlayerEntity.MoveStep(joystickData.angle, joystickData.power);
		isMoving = true;
		curJoyStickAngle = joystickData.angle;
	}

	public void OnJoystickUp()
	{
		if (isActive)
		{
			StopCharacterMove();
		}
	}

	private void StopCharacterMove(bool isImmediately = false)
	{
		isMoving = false;
		curJoyStickAngle = 0f;
	}
}
