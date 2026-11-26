using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMovementBlockBase : UIModule
{
	protected enum EMovementBtnType
	{
		Jump = 1,
		Dodge = 2,
		Atk = 3,
		Fall = 5,
		MountFlyUp = 6,
		MountFlyDown = 7,
		MountDodge = 8,
		MountAtk = 9,
		MountJump = 10,
		MountSkill = 11,
		MountSkillSmall = 12,
		MountSkillBig = 13,
		PetSkill = 14
	}

	protected enum EMovementBlockType
	{
		Default = 1,
		Crop,
		Fly,
		Mount
	}

	protected TimerComponent _timer;

	protected EMovementBlockType _ctrlType = EMovementBlockType.Default;

	protected Dictionary<EMovementBtnType, Transform> _btnRects = new Dictionary<EMovementBtnType, Transform>();

	protected bool _defaultHide;

	protected Dictionary<EMovementBlockType, Dictionary<EMovementBtnType, bool>> _blockBtnMap = new Dictionary<EMovementBlockType, Dictionary<EMovementBtnType, bool>>();

	private LuaTable _playerStore = LuaShitManager.GetTable("L_PlayerStore");

	protected bool m_MountFlyBtnLocked;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		InitBtnMap();
	}

	public override void OnOpen()
	{
		_btnRects.Clear();
		string[] names = Enum.GetNames(typeof(EMovementBtnType));
		foreach (string text in names)
		{
			Transform transform = bind.GetComponent<RectTransform>("control").Find("btn" + text);
			if (transform != null)
			{
				if (Enum.TryParse<EMovementBtnType>(text, out var result))
				{
					_btnRects.Add(result, transform);
				}
				else
				{
					MJLog.LogError("InValid key = {0}", text);
				}
			}
		}
		RegisterListeners();
	}

	public override void OnShow()
	{
		Refresh();
		_defaultHide = BattleManager.IsInBattle(EntityManager.MainPlayer);
		RefreshCtrlBtnState();
	}

	protected virtual void InitBtnMap()
	{
	}

	private void Refresh()
	{
		_ctrlType = EMovementBlockType.Default;
		if (IsMountFlying() || IsMountGliding() || IsMountHookFlying())
		{
			_ctrlType = EMovementBlockType.Fly;
		}
		else if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			_ctrlType = EMovementBlockType.Mount;
		}
		RefreshCtrlType(_ctrlType);
	}

	private bool IsMountFlying()
	{
		if (!(EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		EntityHandle entityHandle = aliveEntity.GetPlayer()?.GetEntity<PlayerEntity>()?.data?.mountEntity;
		if (entityHandle == null)
		{
			return false;
		}
		MountEntity entity = entityHandle.GetEntity<MountEntity>();
		if (entity == null)
		{
			return false;
		}
		return entity.data?.mountStatus == WorldMapPlayerMountStatusType.WmpmstFly;
	}

	private bool IsMountGliding()
	{
		if (!(EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		EntityHandle entityHandle = aliveEntity.GetPlayer()?.GetEntity<PlayerEntity>()?.data?.mountEntity;
		if (entityHandle == null)
		{
			return false;
		}
		MountEntity entity = entityHandle.GetEntity<MountEntity>();
		if (entity == null)
		{
			return false;
		}
		return entity.data?.mountStatus == WorldMapPlayerMountStatusType.WmpmstGlide;
	}

	private bool IsMountHookFlying()
	{
		if (!(EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		EntityHandle entityHandle = aliveEntity.GetPlayer()?.GetEntity<PlayerEntity>()?.data?.mountEntity;
		if (entityHandle == null)
		{
			return false;
		}
		MountEntity entity = entityHandle.GetEntity<MountEntity>();
		if (entity == null)
		{
			return false;
		}
		return entity.data?.mountStatus == WorldMapPlayerMountStatusType.WmpmstHookfly;
	}

	private void RefreshCtrlType(EMovementBlockType ctrlType)
	{
		ResetFlyVerticalInput();
		_ctrlType = ctrlType;
		RefreshCtrlBtnState();
	}

	private void ResetFlyVerticalInput()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyUp, isPress: false);
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyFall, isPress: false);
	}

	protected virtual void RefreshCtrlBtnState()
	{
	}

	protected void RefreshPetPuzzleBtnState(bool isRealTimeCatch)
	{
		if (_btnRects.TryGetValue(EMovementBtnType.PetSkill, out var value) && value != null)
		{
			bool flag = _blockBtnMap.get_Item(_ctrlType).get_Item(EMovementBtnType.PetSkill);
			value.gameObject.ActiveTrans((!isRealTimeCatch & flag) && GetBtnTypeLock(_ctrlType, EMovementBtnType.PetSkill));
		}
	}

	protected bool GetBtnTypeLock(EMovementBlockType ctrlType, EMovementBtnType btnType)
	{
		if (btnType == EMovementBtnType.PetSkill && AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive)
		{
			return false;
		}
		if (ctrlType == EMovementBlockType.Mount || ctrlType == EMovementBlockType.Fly)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity?.GetEntity<MountEntity>() == null)
			{
				return false;
			}
			switch (btnType)
			{
			case EMovementBtnType.MountJump:
				return MountUtil.GetCanOperateJump(controllingEntity);
			case EMovementBtnType.MountFlyUp:
			case EMovementBtnType.MountFlyDown:
				if (controllingEntity.GetEntity<MountEntity>().data.controlProperty.CanFly)
				{
					return !m_MountFlyBtnLocked;
				}
				return false;
			case EMovementBtnType.MountDodge:
				return controllingEntity.GetEntity<MountEntity>().data.controlProperty.canDodge;
			case EMovementBtnType.PetSkill:
				return PuzzleManager.HaveCanTriggerPuzzle();
			}
			_ = 11;
		}
		return true;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		Refresh();
	}

	private void OnMountFlyBtnLock(EFunctionModuleForbidEvent id, VarList args)
	{
		if (id == EFunctionModuleForbidEvent.LockMountFlyUIBtn)
		{
			bool flag = args.GetBool(0);
			if (m_MountFlyBtnLocked != flag)
			{
				m_MountFlyBtnLocked = flag;
				RefreshCtrlBtnState();
			}
		}
	}

	private void OnMountStateChange(BaseEventArgs arg)
	{
		MountStateChangeEventArgs e = arg as MountStateChangeEventArgs;
		EMovementBlockType ctrlType = EMovementBlockType.Default;
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			ctrlType = ((!e.state.Equals(WorldMapPlayerMountStatusType.WmpmstFly) && !e.state.Equals(WorldMapPlayerMountStatusType.WmpmstGlide) && !e.state.Equals(WorldMapPlayerMountStatusType.WmpmstHookfly)) ? EMovementBlockType.Mount : EMovementBlockType.Fly);
		}
		RefreshCtrlType(ctrlType);
	}

	public void ShowOrHideBtnRoot(bool flag)
	{
		bind.GetComponent<RectTransform>("goControl").gameObject.ActiveTrans(flag);
	}

	private void OnRefreshMountStatus()
	{
		Refresh();
	}

	private void RegisterListeners()
	{
		_playerStore.DoStoreListenCallFunc("refreshMountStatus", OnRefreshMountStatus);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.FunctionModuleForbidMgr.RegisterEvent(EFunctionModuleForbidEvent.LockMountFlyUIBtn, OnMountFlyBtnLock);
	}

	private void RemoveListeners()
	{
		_playerStore.DoStoreUnListenCallFunc("refreshMountStatus", OnRefreshMountStatus);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.FunctionModuleForbidMgr.UnregisterEvent(EFunctionModuleForbidEvent.LockMountFlyUIBtn, OnMountFlyBtnLock);
		m_MountFlyBtnLocked = false;
	}

	public override void OnClose()
	{
		ResetFlyVerticalInput();
		RemoveListeners();
	}

	protected void DoJump()
	{
		if (_ctrlType != EMovementBlockType.Fly)
		{
			if (_timer.FindTimer("FireJump"))
			{
				InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: false);
				_timer.RemoveTimer("FireJump");
			}
			InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: true);
			_timer.AddTimerOnce("FireJump", (float deltaTime) =>
			{
				InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: false);
			}, 0.1f);
		}
	}

	protected void DoDodge()
	{
		if (_ctrlType == EMovementBlockType.Mount || _ctrlType == EMovementBlockType.Fly)
		{
			InputManager.OnUITriggerKey(EInputKeyType.EMainFlySprint, isPress: false);
		}
		else
		{
			InputManager.OnUITriggerKey(EInputKeyType.EMainEvade, isPress: true);
		}
	}

	protected void DoFireAttackClick()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: true);
		InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: false);
	}

	protected void DoFireSkill()
	{
	}

	protected void DoFireSkillDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainSkill, isPress: true);
	}

	protected void DoFireSkillUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainSkill, isPress: false);
	}

	protected void DoFireFlyUpDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyUp, isPress: true);
	}

	protected void DoFireFlyUpUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyUp, isPress: false);
	}

	protected void DoFireFlyFallDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyFall, isPress: true);
	}

	protected void DoFireFlyFallUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyFall, isPress: false);
	}

	protected bool GetCanOperateJumpToFly(EntityHandle contrlEntity)
	{
		if (contrlEntity == null)
		{
			contrlEntity = EntityManager.ControllingEntity;
		}
		if (contrlEntity == null)
		{
			return false;
		}
		ControlProperty controlProperty = contrlEntity.GetEntity<MountEntity>()?.data?.controlProperty;
		if (controlProperty == null)
		{
			return false;
		}
		if (!controlProperty.CanAir && !controlProperty.CanGlide && !controlProperty.CanHookAir)
		{
			return false;
		}
		if (m_MountFlyBtnLocked)
		{
			return false;
		}
		return !MountUtil.CheckMountCanJump(contrlEntity);
	}

	private void OnEHaveCanTriggerPuzzleStateChange(EWorldEvent id, VarList args)
	{
		RefreshCtrlBtnState();
	}

	protected void ManulSetCurStateBtnShow(EMovementBtnType btnType, bool isShow)
	{
		foreach (KeyValuePair<EMovementBtnType, Transform> btnRect in _btnRects)
		{
			if (btnType == btnRect.Key)
			{
				bool flag = _blockBtnMap.get_Item(_ctrlType).get_Item(btnType);
				if (btnRect.Value != null)
				{
					btnRect.Value.gameObject.ActiveTrans(flag && GetBtnTypeLock(_ctrlType, btnRect.Key));
				}
			}
		}
	}
}
