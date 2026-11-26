using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Modules.BigWorld;

public class MoveInputAction : PlayerInputAction, IInputUpdate
{
	public const float WALK_MAGNITUDE = 0.5f;

	private float mountMovingTime;

	private bool isMountMoving;

	private bool mountAutoMove;

	private Vector2 moveAxis;

	private bool mountCanAutoMove;

	private bool m_cacheInputIsGamepad;

	private bool m_cachePlayerOnWalk;

	private AliveEntity m_fsmBoundEntity;

	public override void RegisterInput(InputTypeParama inputTypeParama, EntityHandle playerEntity, InputShareData shareData)
	{
		base.RegisterInput(inputTypeParama, playerEntity, shareData);
		m_cachePlayerOnWalk = playerEntity.GetData<PlayerData>().onWalk;
		m_cacheInputIsGamepad = InputManager.IsEnableGamePad;
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Add(SetMainControl);
	}

	public override void UnRegisterInput()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (m_playerEntity != null)
		{
			if (Macro.SKILL_OPT_VALUE)
			{
				m_fsmBoundEntity?.handler?.onFsmStateChange.Remove(OnFsmStateChanged);
				m_fsmBoundEntity = null;
			}
			else
			{
				(m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity)?.handler?.onFsmStateChange.Remove(OnFsmStateChanged);
			}
			m_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Remove(SetMainControl);
		}
		base.UnRegisterInput();
	}

	protected override void OnInputAxis(Vector2 axis)
	{
		base.OnInputAxis(axis);
		OnCharacterMove(axis);
	}

	public void OnCharacterMove(Vector2 axis)
	{
		PlayerData data = m_playerEntity.GetEntity<PlayerEntity>().data;
		if (!data.replaying && (InputManager.IsEnableGamePad || AppConfigManager.IsMobilePlatformForInput) && !CheckLock() && !Macro.FORBID_PLAYER_INPUT)
		{
			SetupPlayerOnWalk(axis.sqrMagnitude <= 0.5f);
		}
		moveAxis = axis;
		data.SetPlayerOriginMoveAxis(axis);
		if (CheckLock() || Macro.FORBID_PLAYER_INPUT)
		{
			if (data.playerMoveAxis != MyVector2.zero)
			{
				data.SetPlayerMoveAxis(Vector2.zero);
				NotifyCharacterControlDirty();
			}
			return;
		}
		if (!m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreMove))
		{
			if (axis != Vector2.zero)
			{
				m_playerEntity.GetEntity<PlayerEntity>().data.SetRemovePlayerSkillInputIgnoreCallback(OnCharacterMoveDelay, axis);
				return;
			}
			m_playerEntity.GetEntity<PlayerEntity>().data.SetRemovePlayerSkillInputIgnoreCallback(null, axis);
		}
		Lens.Gameplay.Modules.BigWorld.Entity entity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity;
		if (entity == null)
		{
			return;
		}
		if (entity.data.entityType == EEntityType.Mount)
		{
			if (mountAutoMove)
			{
				if (!(axis.sqrMagnitude > 0.3f))
				{
					return;
				}
				mountAutoMove = false;
				mountCanAutoMove = false;
				isMountMoving = false;
			}
			if (!isMountMoving)
			{
				if (axis.y > 0.5f)
				{
					isMountMoving = true;
					mountMovingTime = 0f;
				}
			}
			else if (axis.y <= 0.5f)
			{
				isMountMoving = false;
			}
			if (mountCanAutoMove && !mountAutoMove && axis.sqrMagnitude <= 0.25f)
			{
				mountAutoMove = true;
				m_playerEntity.GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(Vector2.up);
				NotifyCharacterControlDirty();
				CastSkillArgs castSkillArgs = ClassManager.Get<CastSkillArgs>();
				castSkillArgs.entityId = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.entity.data.entityId;
				EventManager.Dispatch(EEventType.Move, castSkillArgs);
				ClassManager.Free(castSkillArgs);
				return;
			}
		}
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		m_playerEntity.GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(axis);
		NotifyCharacterControlDirty();
		CastSkillArgs castSkillArgs2 = ClassManager.Get<CastSkillArgs>();
		castSkillArgs2.entityId = entity.data.entityId;
		EventManager.Dispatch(EEventType.Move, castSkillArgs2);
		ClassManager.Free(castSkillArgs2);
	}

	public override void OnFocused(bool isFocused)
	{
		PlayerData playerData = m_playerEntity.GetEntity<PlayerEntity>()?.data;
		if ((playerData == null || !playerData.isAFK) && !isFocused)
		{
			OnCharacterMove(Vector2.zero);
		}
	}

	public void OnCharacterMoveDelay(Vector2 axis)
	{
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		if (entityHandle != null)
		{
			m_playerEntity.GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(axis);
			NotifyCharacterControlDirty();
			CastSkillArgs castSkillArgs = ClassManager.Get<CastSkillArgs>();
			castSkillArgs.entityId = entityHandle.entity.data.entityId;
			EventManager.Dispatch(EEventType.Move, castSkillArgs);
			ClassManager.Free(castSkillArgs);
		}
	}

	public void Update(float deltaTime)
	{
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || !aliveEntity.IsValid())
		{
			return;
		}
		if (aliveEntity.data.entityType == EEntityType.Mount && isMountMoving && !mountCanAutoMove && !BattleManager.IsInBattle(aliveEntity.BindHandle))
		{
			if (mountMovingTime >= BattleConfigManager.Data.mountAutoMoveTime)
			{
				mountCanAutoMove = true;
			}
			else
			{
				mountMovingTime += deltaTime;
			}
		}
		if (mountCanAutoMove)
		{
			if (aliveEntity.state.IsMountMoving())
			{
				EEntityType? eEntityType = aliveEntity?.data.entityType;
				if (eEntityType.HasValue && eEntityType == EEntityType.Mount && !BattleManager.IsInBattle(aliveEntity.BindHandle))
				{
					goto IL_00ef;
				}
			}
			ResetMountAutoMove();
		}
		goto IL_00ef;
		IL_00ef:
		bool isMoving = aliveEntity.state.EnableCameraDirectionAssist() && moveAxis.magnitude > 0.2f && !CheckLock();
		SingletonMono<CameraManager>.Instance.OnCharacterMoveChanged(isMoving);
	}

	public void ResetMountAutoMove()
	{
		bool num = mountAutoMove || mountCanAutoMove || isMountMoving;
		mountAutoMove = false;
		mountCanAutoMove = false;
		isMountMoving = false;
		if (num)
		{
			m_playerEntity.GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(moveAxis);
			NotifyCharacterControlDirty();
			if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity != null && m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity.entity?.data != null)
			{
				CastSkillArgs castSkillArgs = ClassManager.Get<CastSkillArgs>();
				castSkillArgs.entityId = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.entity.data.entityId;
				EventManager.Dispatch(EEventType.Move, castSkillArgs);
				ClassManager.Free(castSkillArgs);
			}
		}
	}

	private void NotifyCharacterControlDirty()
	{
		m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity?.GetSystem<CharacterControlSystem>()?.MarkDirty();
	}

	private void SetupPlayerOnWalk(bool isOnWalk)
	{
		PlayerEntity playerEntity = m_playerEntity?.GetEntity<PlayerEntity>();
		if (playerEntity != null && !playerEntity.data.replaying && !playerEntity.data.playerWalkMoveLock)
		{
			Lens.Gameplay.Modules.BigWorld.Entity entity = playerEntity.data.controllingEntity?.entity;
			if (entity != null && (entity.state.GetCurrentStateType() == EFsmStateType.Idle || entity.state.GetCurrentStateType() == EFsmStateType.Run))
			{
				WalkMoveUtility.SwitchWalkState(playerEntity, isOnWalk);
			}
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		if (InputManager.IsEnableGamePad == m_cacheInputIsGamepad)
		{
			return;
		}
		if (!m_cacheInputIsGamepad)
		{
			if (InputManager.IsEnableGamePad)
			{
				m_cachePlayerOnWalk = m_playerEntity.GetData<PlayerData>().onWalk;
			}
		}
		else if (!InputManager.IsEnableGamePad)
		{
			SetupPlayerOnWalk(m_cachePlayerOnWalk);
		}
		m_cacheInputIsGamepad = InputManager.IsEnableGamePad;
	}

	private void SetMainControl(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		if (lastEntity != null && lastEntity.IsValid() && lastEntity != nextEntity)
		{
			lastEntity.entity.handler.onFsmStateChange.Remove(OnFsmStateChanged);
		}
		if (Macro.SKILL_OPT_VALUE)
		{
			m_fsmBoundEntity?.handler?.onFsmStateChange.Remove(OnFsmStateChanged);
			m_fsmBoundEntity = null;
			m_fsmBoundEntity = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity as AliveEntity;
			m_fsmBoundEntity?.handler?.onFsmStateChange.Add(OnFsmStateChanged);
		}
		else
		{
			(m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity)?.handler.onFsmStateChange.Add(OnFsmStateChanged);
		}
	}

	private void OnFsmStateChanged(EFsmStateType prev, EFsmStateType curr)
	{
		PlayerEntity playerEntity = m_playerEntity?.GetEntity<PlayerEntity>();
		if (playerEntity != null && !playerEntity.data.replaying && (InputManager.IsEnableGamePad || AppConfigManager.IsMobilePlatformForInput) && (curr == EFsmStateType.Idle || curr == EFsmStateType.Run) && prev == EFsmStateType.Skill)
		{
			SetupPlayerOnWalk(moveAxis.sqrMagnitude <= 0.5f);
		}
	}
}
