using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;

namespace IQIGame.Onigao.GamePlay;

public class MiniGamePadCtrl : TModuleController
{
	private UIMiniGameInput _uiInput;

	private MiniGamePlayerAvatarEntity _playerAvatarEntity;

	private float _moveCheckElapsedTime;

	public CoreGameplayDependentMiniGame parentCtrl => parent as CoreGameplayDependentMiniGame;

	public bool isMoving { get; private set; }

	public float curJoyStickAngle { get; private set; }

	public bool isActive { get; set; }

	public bool isLock => !isActive;

	public bool isMovable => isActive;

	private MiniGamePlayerAvatarEntity playerAvatarEntity
	{
		get
		{
			if (_playerAvatarEntity == null)
			{
				_playerAvatarEntity = parentCtrl.playerAvatarEntity;
			}
			return _playerAvatarEntity;
		}
	}

	public event Action<LeanFinger> onTouchTap;

	public event Action<List<LeanFinger>> onTouchGesture;

	public event Action<LeanFinger> onTouchUp;

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	public async UniTask Active()
	{
		await ManagerCenter.UI.ShowWindowAsync<UIMiniGameInput>();
		_uiInput = ManagerCenter.UI.GetEntityUI<UIMiniGameInput>();
		isActive = true;
		LeanTouch.OnGesture += OnTouchGesture;
		LeanTouch.OnFingerTap += OnTouchTap;
		LeanTouch.OnFingerUp += OnTouchUp;
		AddJoystickListener();
		Singleton<GameplayAreaManager>.Instance.curSceneArea.cameraCtrl.AddMiniGameCameraListerner(this);
	}

	public void Deactive()
	{
		isActive = false;
		LeanTouch.OnGesture -= OnTouchGesture;
		LeanTouch.OnFingerTap -= OnTouchTap;
		LeanTouch.OnFingerUp -= OnTouchUp;
		onTouchTap = null;
		onTouchGesture = null;
		onTouchUp = null;
		ManagerCenter.UI.CloseWindow<UIMiniGameInput>();
		_uiInput = null;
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

	private void OnTouchUp(LeanFinger leanFinger)
	{
		if (isActive)
		{
			onTouchUp?.Invoke(leanFinger);
		}
	}

	public void OnJoystickMove(JoystickData joystickData)
	{
		if (!isMovable)
		{
			return;
		}
		MiniGameMoveComponent moveComponent = playerAvatarEntity.moveComponent;
		if (moveComponent.isCharacterControllerPrepared)
		{
			moveComponent.MoveStep(joystickData.angle, joystickData.power);
			MiniGameAnimationComponent animComponent = playerAvatarEntity.animComponent;
			animComponent.SetJoyStickPower(joystickData.power);
			bool startMove = false;
			if (!isMoving)
			{
				startMove = true;
			}
			animComponent.SetStartMove(startMove);
			isMoving = true;
			curJoyStickAngle = joystickData.angle;
		}
	}

	public void OnJoystickUp()
	{
		if (isActive)
		{
			playerAvatarEntity.animComponent.SetJoyStickPower(0f);
			StopCharacterMove();
		}
	}

	private void StopCharacterMove(bool isImmediately = false)
	{
		playerAvatarEntity?.moveComponent.StopMove(isImmediately);
		isMoving = false;
		curJoyStickAngle = 0f;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (isActive && isMoving)
		{
			_moveCheckElapsedTime += deltaTime;
			if (_moveCheckElapsedTime >= 0.1f)
			{
				CheckMove();
			}
		}
	}

	private void CheckMove()
	{
		parentCtrl.CheckMove();
		_moveCheckElapsedTime = 0f;
	}

	protected override void OnDispose()
	{
	}
}
