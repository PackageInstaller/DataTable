using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GetFirstHeroSceneGamePad : TModuleController
{
	private UIGetFirstHeroMain _uiInput;

	private EntityMoveComponent _moveComponent;

	private MainCityAnimationComponent _animComponent;

	public bool isActive { get; private set; }

	public bool isMovable => isActive;

	public bool isMoving { get; private set; }

	private GetFirstHeroController mainController => Singleton<GetFirstHeroModule>.Instance.mainController;

	private GetFirstHeroScenePlayerAvatar playerAvatarEntity => mainController.playerAvatar;

	public event Action onClickInteract;

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	public async UniTask Active()
	{
		await ManagerCenter.UI.ShowWindowAsync<UIGetFirstHeroMain>();
		_uiInput = ManagerCenter.UI.GetEntityUI<UIGetFirstHeroMain>();
		_uiInput.AddJoystickListener(OnJoystickMove, OnJoystickUp);
		_uiInput.onClickInteract += OnClickInteract;
		isActive = true;
		_moveComponent = playerAvatarEntity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove);
		_animComponent = playerAvatarEntity.GetComponent<MainCityAnimationComponent>(ETComponentType.EntityAnimation);
	}

	public void Disable()
	{
		isActive = false;
	}

	public void OnJoystickMove(JoystickData joystickData)
	{
		if (isMovable)
		{
			_moveComponent.MoveStep(joystickData.angle, joystickData.power);
			_animComponent?.SetJoyStickPower(joystickData.power);
			bool startMove = false;
			if (!isMoving)
			{
				startMove = true;
			}
			_animComponent?.SetStartMove(startMove);
			isMoving = true;
			if (joystickData.angle > 0f && joystickData.angle < 180f)
			{
				BackWallFollow();
			}
			if (playerAvatarEntity.transform.position.z < -3.6f)
			{
				_uiInput.ShowInteractBtn();
			}
		}
	}

	public void OnJoystickUp()
	{
		if (isActive)
		{
			_animComponent?.SetJoyStickPower(0f);
			StopCharacterMove();
		}
	}

	private void StopCharacterMove(bool isImmediately = false)
	{
		if (playerAvatarEntity != null)
		{
			_moveComponent.StopMove(isImmediately);
		}
		isMoving = false;
	}

	public void BackWallFollow()
	{
		Vector3 position = playerAvatarEntity.transform.position;
		Vector3 position2 = mainController.backWall.transform.position;
		position2.z = position.z + 0.44f;
		mainController.backWall.transform.position = position2;
	}

	public void OnClickInteract()
	{
		onClickInteract?.Invoke();
	}

	protected override void OnDispose()
	{
		ManagerCenter.UI.CloseWindow<UIGetFirstHeroMain>();
	}
}
