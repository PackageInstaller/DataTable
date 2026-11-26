using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class JumpInputAction : PlayerInputAction, IInputUpdate
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnCharacterJump(isPress);
	}

	public void OnCharacterJump(bool isPress)
	{
		if (Macro.FORBID_PLAYER_INPUT || !CheckCanInput() || !(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || !m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreJump) || m_playerEntity.GetEntity<PlayerEntity>().data.replaying || !isPress)
		{
			return;
		}
		bool flag = WorldHelper.IsInFlyForbidArea() && aliveEntity is MountEntity mountEntity && mountEntity.data.controlProperty.IsAreaLimitedFly;
		if (CheckCanJump())
		{
			if (!StateSkillLagTimeCheck(aliveEntity.state, ESkillSlotType.Jump))
			{
				m_shareInputData.RecordPreInput(EInputEventType.Jump, 114, EInputTriggerType.Down);
				return;
			}
			m_shareInputData.ResetInput();
			DispatchInterruptEvent(EInputEventType.Jump);
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			if (aliveEntity.data.animator.GetCurrentAnimatorStateInfo(0).name == "FastRun")
			{
				if (aliveEntity.data.aliveProperty.moveSpeed < 1f || aliveEntity.data.aliveProperty.fastRunSpeedFactor < 1f)
				{
					aliveEntity.data.characterControlProperty.jumpLateralSpeed = 7.15f;
					Jump(aliveEntity.BindHandle);
				}
				else
				{
					float jumpLateralSpeed = aliveEntity.data.aliveProperty.moveSpeed * aliveEntity.data.aliveProperty.fastRunSpeedFactor;
					aliveEntity.data.characterControlProperty.jumpLateralSpeed = jumpLateralSpeed;
					Jump(aliveEntity.BindHandle);
				}
			}
			else if (aliveEntity.data.aliveProperty.moveSpeed < 1f)
			{
				aliveEntity.data.characterControlProperty.jumpLateralSpeed = 5.5f;
				Jump(aliveEntity.BindHandle);
			}
			else
			{
				aliveEntity.data.characterControlProperty.jumpLateralSpeed = aliveEntity.data.aliveProperty.moveSpeed;
				Jump(aliveEntity.BindHandle);
			}
			return;
		}
		if (CheckCanDoubleJump())
		{
			if (!StateSkillLagTimeCheck(aliveEntity.state, ESkillSlotType.DoubleJump))
			{
				m_shareInputData.RecordPreInput(EInputEventType.Jump, 114, EInputTriggerType.Down);
				return;
			}
			m_shareInputData.ResetInput();
			DispatchInterruptEvent(EInputEventType.Jump);
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			DoubleJumpOrFly(aliveEntity.BindHandle);
			return;
		}
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null || !realTimePetCatchInstance.IsActive)
		{
			if (!flag && AzurWorld.mountMgr.CheckCanSwitchFlyableMount(MountStore.EMountFastTakeType.TripleJump))
			{
				AzurWorld.mountMgr.SwitchNextFlyableMount();
			}
			m_shareInputData.RecordPreInput(EInputEventType.Jump, 114, EInputTriggerType.Down);
		}
	}

	private void Jump(EntityHandle entity)
	{
		Singleton<RecordInputManager>.Instance.OnJump(m_playerEntity.GetEntity<PlayerEntity>(), isDouble: false);
		entity.entity.state.SetTrigger(entity.entity.state.globalData.Jump);
		entity.entity.Transmit(ETransmitType.Jump, null);
		CastSkillArgs castSkillArgs = ClassManager.Get<CastSkillArgs>();
		castSkillArgs.entityId = entity.entity.data.entityId;
		EventManager.Dispatch(EEventType.Jump, castSkillArgs);
		ClassManager.Free(castSkillArgs);
	}

	private bool CheckCanJump()
	{
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (aliveEntity.data.entityType == EEntityType.Mount && (aliveEntity as MountEntity).data.canOperateJumpState == 0)
		{
			return false;
		}
		if (!aliveEntity.data.controlProperty.canJump || !aliveEntity.data.moveProperty.OnAnyGround)
		{
			return aliveEntity.data.controlProperty.CanForceReceiveInputType(EInputEventType.Jump);
		}
		return true;
	}

	private void DoubleJumpOrFly(EntityHandle entity)
	{
		Singleton<RecordInputManager>.Instance.OnJump(m_playerEntity.GetEntity<PlayerEntity>(), isDouble: true);
		if (entity?.entity is MountEntity mountEntity && mountEntity.data.controlProperty.CanAir)
		{
			if (EntityManager.CheckCanOperateFly())
			{
				if (Macro.IsBattleSimulator)
				{
					BattleSimulatorFly();
				}
				else
				{
					mountEntity.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstFly);
				}
			}
		}
		else
		{
			entity.entity.state.SetTrigger(entity.entity.state.globalData.DoubleJump);
			entity.entity.Transmit(ETransmitType.Jump, null);
		}
	}

	private void BattleSimulatorFly()
	{
		if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity)
		{
			EntityHandle mountEntity = aliveEntity.GetPlayer().GetEntity<PlayerEntity>().data.mountEntity;
			if (mountEntity?.GetEntity<AliveEntity>() == aliveEntity && !mountEntity.entity.state.IsFlying() && Macro.IsBattleSimulator && EntityManager.CheckCanOperateFly())
			{
				MountFlyElementArgs mountFlyElementArgs = ClassManager.Get<MountFlyElementArgs>();
				mountFlyElementArgs.isForce = false;
				mountEntity.entity.DispatchEventL2C(EL2CType.GetMountFly, mountFlyElementArgs);
				ClassManager.Free(mountFlyElementArgs);
				MountStateChangeEventArgs e = ClassManager.Get<MountStateChangeEventArgs>();
				e.state = WorldMapPlayerMountStatusType.WmpmstFly;
				ExternalManager.DispatchEvent(EExternalEventType.MountStateChange, e);
				ClassManager.Free(e);
			}
		}
	}

	private bool MountCheck()
	{
		if (AzurWorld.mountMgr.GetRideMountId() == 0L)
		{
			return true;
		}
		if (CheckSatietyCanJump())
		{
			return true;
		}
		WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_mount_jump"));
		return false;
	}

	private bool CheckSatietyCanJump()
	{
		ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
		if (rideMountId == 0L || Macro.IgnoreMountSatiety)
		{
			return true;
		}
		float mountSatietyCostByType = AzurWorld.mountMgr.GetMountSatietyCostByType(rideMountId, EMountSatietyType.Jump);
		float num = 0f;
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(rideMountId);
		if (pet != null)
		{
			num = pet.satietyVal;
		}
		return num >= mountSatietyCostByType;
	}

	private bool CheckCanDoubleJump()
	{
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		PlayerEntity playerEntity = aliveEntity.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity != null)
		{
			bool doubleJump = playerEntity.data.doubleJump;
			bool canDoubleJump = playerEntity.data.controlProperty.canDoubleJump;
			if (doubleJump || !canDoubleJump)
			{
				return false;
			}
		}
		if (aliveEntity.data.entityType == EEntityType.Mount)
		{
			MountEntity mountEntity = aliveEntity as MountEntity;
			if (mountEntity.data.controlProperty.CanAir)
			{
				if (WorldHelper.IsInFlyForbidArea())
				{
					if (EntityManager.CheckCanOperateFly() && !aliveEntity.data.characterControlProperty.IsGrounded())
					{
						WorldAdapter.ShowFlyMsg("ui_notice_mount_fly", isWordsKey: true);
					}
					return false;
				}
				if (EntityManager.CheckCanOperateFly())
				{
					return !aliveEntity.data.characterControlProperty.IsGrounded();
				}
			}
			if (mountEntity.data.canOperateJumpState != 2)
			{
				return false;
			}
		}
		if ((aliveEntity.data.controlProperty.canJump || aliveEntity.data.controlProperty.CanForceReceiveInputType(EInputEventType.Jump)) && !aliveEntity.data.characterControlProperty.IsGrounded())
		{
			return aliveEntity.data.controlProperty.canDoubleJump;
		}
		return false;
	}

	public void Update(float deltaTime)
	{
		if (m_shareInputData.CheckCanPreInput() && m_shareInputData.preInputType == EInputEventType.Jump)
		{
			OnCharacterJump(isPress: true);
			m_shareInputData.ResetInput();
		}
	}
}
