using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class InteractStateOperational : InteractStateBase
{
	private float _checkTime;

	private LevelCharacterEntity _mainCharacter;

	private LevelMoveComponent _moveComponent;

	private Vector3 _lastSyncPos;

	private float _syncMoveElapsedTime;

	private int interactEntityId;

	private bool _isShowStandBubble;

	public override LevelInteractState stateId => LevelInteractState.Operational;

	private UILevelInput uiLevelInput => regionCtrl?.uilevelInput;

	public bool isMovable
	{
		get
		{
			if (active && !_isShowStandBubble && !Singleton<GuideModule>.Instance.isGuideBlockingInput)
			{
				return !regionCtrl.levelPlayCtrl.levelPlayer.isPreparEnterBattle;
			}
			return false;
		}
	}

	public bool isMoving { get; private set; }

	public InteractJump interactJump { get; protected set; }

	private byte interactEntityState
	{
		get
		{
			if (_mainCharacter != null)
			{
				return _mainCharacter.InteractTypeWithEntity;
			}
			return 0;
		}
		set
		{
			_mainCharacter.InteractTypeWithEntity = value;
		}
	}

	public event Action<LeanFinger> onTouchTap;

	public event Action<List<LeanFinger>> onTouchGesture;

	public event Action<LeanFinger> onTouchUp;

	public InteractStateOperational(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnInit()
	{
		LeanTouch.OnGesture += OnTouchGesture;
		LeanTouch.OnFingerTap += OnTouchTap;
		LeanTouch.OnFingerUp += OnTouchUp;
		interactJump = new InteractJump(this);
		MsgDispatcher.AddListener(MsgEventType.EntityEnterStateBubble, EnterStateBubble);
		MsgDispatcher.AddListener(MsgEventType.EntityExitStateBubble, ExitStateBubble);
		MsgDispatcher.AddListener<EntityParamLedgeData, LevelPlayBaseEntity>(MsgEventType.Level_AddJumpLedge, AddJumpLedgeData);
		MsgDispatcher.AddListener<EntityParamLedgeData, LevelPlayBaseEntity>(MsgEventType.Level_RemoveJumpLedge, RemoveJumpLedgeData);
	}

	public override void OnEnter(LevelInteractState prevStateId)
	{
		_mainCharacter = regionCtrl.entityCtrl.GetMainCharacter();
	}

	public override void OnExit()
	{
		StopCharacterMove(stopAnimationNow: true);
		_mainCharacter = null;
		_syncMoveElapsedTime = 0f;
	}

	public override void Dispose()
	{
		LeanTouch.OnGesture -= OnTouchGesture;
		LeanTouch.OnFingerTap -= OnTouchTap;
		LeanTouch.OnFingerUp -= OnTouchUp;
		onTouchGesture = null;
		onTouchTap = null;
		onTouchUp = null;
		MsgDispatcher.RemoveListener(MsgEventType.EntityEnterStateBubble, EnterStateBubble);
		MsgDispatcher.RemoveListener(MsgEventType.EntityExitStateBubble, ExitStateBubble);
		MsgDispatcher.RemoveListener<EntityParamLedgeData, LevelPlayBaseEntity>(MsgEventType.Level_AddJumpLedge, AddJumpLedgeData);
		MsgDispatcher.RemoveListener<EntityParamLedgeData, LevelPlayBaseEntity>(MsgEventType.Level_RemoveJumpLedge, RemoveJumpLedgeData);
	}

	public override bool IsNextStateValid(LevelInteractState nextId)
	{
		return true;
	}

	public void AddJoystickListener()
	{
		if (uiLevelInput != null)
		{
			uiLevelInput.Show();
			uiLevelInput.SetJoystickListener(OnJoystickMove, OnJoystickUp);
			uiLevelInput.onClickInteract += OnClickInteract;
		}
	}

	protected void AddJumpLedgeData(EntityParamLedgeData ledgeData, LevelPlayBaseEntity entity)
	{
		interactJump.AddFromLedgeData(ledgeData, entity);
	}

	protected void RemoveJumpLedgeData(EntityParamLedgeData ledgeData, LevelPlayBaseEntity entity)
	{
		interactJump.RemoveFromLedgeData(ledgeData, entity);
	}

	protected void EnterStateBubble()
	{
		_isShowStandBubble = true;
		if (active)
		{
			_mainCharacter.StopMoveAnimImmediately();
		}
	}

	protected void ExitStateBubble()
	{
		_isShowStandBubble = false;
	}

	public override void OnUpdate(float deltaTime)
	{
		if (!active)
		{
			return;
		}
		_checkTime += deltaTime;
		if (_checkTime >= 0.1f)
		{
			_checkTime = 0f;
			CheckEntityInteract();
		}
		if (interactEntityState == 0)
		{
			uiLevelInput?.SetInteractState(999);
		}
		else
		{
			uiLevelInput?.SetInteractState(interactEntityState);
		}
		interactJump?.Update(deltaTime);
		if (isMoving)
		{
			_syncMoveElapsedTime += deltaTime;
			if (_syncMoveElapsedTime >= 0.2f)
			{
				SyncPosToServer();
			}
		}
		regionCtrl.mapRoomCtrl.UpdatePlayerRoom(deltaTime);
	}

	public void OnJoystickMove(JoystickData joystickData)
	{
		if (!isMovable || isForbiddenMove())
		{
			return;
		}
		if (_moveComponent == null)
		{
			_moveComponent = _mainCharacter.GetMoveComponent();
		}
		if (_moveComponent.isCharacterControllerPrepared)
		{
			LevelAnimationComponent animationComponent = _mainCharacter.GetAnimationComponent();
			animationComponent.SetJoyStickPower(joystickData.power);
			_moveComponent.MoveStep(joystickData.angle, joystickData.power);
			bool startMove = false;
			if (!isMoving)
			{
				startMove = true;
				MsgDispatcher.Broadcast(MsgEventType.PlayerEntityStartMove, joystickData.power);
			}
			animationComponent.SetStartMove(startMove);
			isMoving = true;
		}
	}

	private bool isForbiddenMove()
	{
		LevelCharacterEntity mainCharacter = regionCtrl.entityCtrl.GetMainCharacter();
		if (mainCharacter == null)
		{
			return true;
		}
		if (mainCharacter.dynLevelHero.occupationStatus == 0L)
		{
			return false;
		}
		EntityOccupationStatus[] forbiddenMoveOcArr = ShareLevelConst.ForbiddenMoveOcArr;
		foreach (EntityOccupationStatus status in forbiddenMoveOcArr)
		{
			if (mainCharacter.dynLevelHero.IsInOccupation(status))
			{
				return true;
			}
		}
		return false;
	}

	public void OnJoystickUp()
	{
		if (active)
		{
			_mainCharacter.GetAnimationComponent().SetJoyStickPower(0f);
			StopCharacterMove();
		}
	}

	public void StopCharacterMove(bool stopAnimationNow = false)
	{
		_mainCharacter.GetMoveComponent().StopMove(stopAnimationNow);
		SyncPosToServer();
		isMoving = false;
	}

	private void SyncPosToServer()
	{
		DynLevelHeroEntity dynEntity = _mainCharacter.dynEntity;
		if (!dynEntity.isInMainPhasing)
		{
			return;
		}
		if (_moveComponent == null)
		{
			_moveComponent = _mainCharacter.GetMoveComponent();
		}
		if (_moveComponent.isPlayerMoveUseless)
		{
			_syncMoveElapsedTime = 0f;
			return;
		}
		Vector3 lastSyncPos = new Vector3(dynEntity.x, dynEntity.y, dynEntity.z);
		if (lastSyncPos.x != _lastSyncPos.x || lastSyncPos.z != _lastSyncPos.z)
		{
			_lastSyncPos = lastSyncPos;
			if (Singleton<LevelPlayModule>.Instance.inLevelPlay && regionCtrl.levelPlayCtrl.isLevelPlayStarted)
			{
				CLevelLogicModule.NetCore.CS_Move(dynEntity.x, dynEntity.y, dynEntity.z);
			}
			_syncMoveElapsedTime = 0f;
		}
	}

	private void ClickInteractLogic()
	{
		try
		{
			if (!active)
			{
				if (regionCtrl == null || regionCtrl.entityCtrl == null)
				{
					LogGame.LogError($"regionCtrl == {regionCtrl} || regionCtrl.entityCtrl == {regionCtrl.entityCtrl}");
				}
				LevelCharacterEntity mainCharacter = regionCtrl.entityCtrl.GetMainCharacter();
				if (mainCharacter == null)
				{
					LogGame.LogError("mainCharacter == null");
				}
				if (mainCharacter.InteractTypeWithEntity == 0)
				{
					fsm.BroadcastEvent(LevelInteractEvent.ClickInteract);
				}
			}
			else
			{
				CheckEntityInteract();
				if (_mainCharacter != null)
				{
					ChangeState(LevelInteractState.InteractWithNPC);
				}
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			throw;
		}
	}

	public void OnClickInteract()
	{
		ClickInteractLogic();
	}

	public void OnTouchGesture(List<LeanFinger> fingers)
	{
		if (active)
		{
			onTouchGesture?.Invoke(fingers);
		}
	}

	public void OnTouchTap(LeanFinger leanFinger)
	{
		if (active)
		{
			onTouchTap?.Invoke(leanFinger);
		}
	}

	public void OnTouchUp(LeanFinger leanFinger)
	{
		if (active)
		{
			onTouchUp?.Invoke(leanFinger);
		}
	}

	public void CheckEntityInteract()
	{
		LevelCharacterEntity mainCharacter = _mainCharacter;
		if (mainCharacter == null)
		{
			return;
		}
		Vector3 unityVec3Pos = mainCharacter.GetUnityVec3Pos();
		List<LevelPlayBaseEntity> list = ListPool<LevelPlayBaseEntity>.Get();
		mainCharacter.GetTransformPosXZ(out var x, out var z);
		Rect rectRangeV = GameMathUtil.GetRectRangeV2(x, z, 5f);
		regionCtrl.entityCtrl.QTRetrieveObjects(list, rectRangeV);
		byte b = interactEntityState;
		int num = interactEntityId;
		interactEntityState = 0;
		LevelPlayBaseEntity levelPlayBaseEntity = null;
		float num2 = float.MaxValue;
		foreach (LevelPlayBaseEntity item in list)
		{
			byte interactType = item.interactType;
			if (interactType != 0 && (item.cfgEntity == null || !item.cfgEntity.InteractRequireHeroInSight || item.IsEntityInSight(mainCharacter, defaultIn: true)))
			{
				Vector3 forward = mainCharacter.transform.forward;
				forward.y = 0f;
				float entityInteractPriority = GameScenePlayUtil.GetEntityInteractPriority(mainCharacter.cfgEntity.InteractExtendedRange, unityVec3Pos, forward, interactType, item.GetUnityVec3Pos(), item.GetDynLevelEntity().levelEntityConfig.obstacle, (item.cfgEntity == null) ? 0f : GameMathUtil.LogicValue2Float(item.cfgEntity.ExtraInteractionDistance));
				if (entityInteractPriority < num2)
				{
					num2 = entityInteractPriority;
					levelPlayBaseEntity = item;
				}
			}
		}
		bool flag = false;
		if (levelPlayBaseEntity != null)
		{
			interactEntityState = levelPlayBaseEntity.interactType;
			interactEntityId = levelPlayBaseEntity.id;
			if (interactEntityState != b || interactEntityId != num)
			{
				flag = true;
			}
		}
		else if (b != 0)
		{
			flag = true;
		}
		if (flag)
		{
			regionCtrl.entityCtrl.RefreshInteactHeadIndicator(levelPlayBaseEntity as LevelNormalEntity);
		}
		ListPool<LevelPlayBaseEntity>.Put(list);
	}
}
