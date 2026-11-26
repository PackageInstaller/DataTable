using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World;

namespace Gameplay.Modules.BigWorld;

public class PetSkillInputAction : PlayerSkillInputAction, IInputUpdate
{
	protected override void OnInputKey(bool ispress)
	{
		base.OnInputKey(ispress);
		if (ispress)
		{
			OnPetSkill(ispress);
		}
	}

	private void OnPetSkill(bool isPress)
	{
		if (!CheckCanInput() || Macro.FORBID_PLAYER_INPUT || AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.PetSkill) || !m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignorePetSkill) || (SkillInputUtil.CheckSkillInAirShip(Lens.Gameplay.World.ESkillType.Skill1) && (!AzurWorld.mountMgr.IsRidingAnyMount() || BattleManager.IsInBattle(m_playerEntity))))
		{
			return;
		}
		if (AzurWorld.mountMgr.IsRidingAnyMount())
		{
			if (!BattleManager.IsInBattle(m_playerEntity))
			{
				OnMainPetPuzzleSkill(isPress);
			}
		}
		else if (!BattleManager.IsInBattle(m_playerEntity))
		{
			OnMainPetPuzzleSkill(isPress);
		}
		else
		{
			OnPetBattleSkill(isPress);
		}
	}

	private void OnMainPetPuzzleSkill(bool isPress)
	{
		if (AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive || !WorldAdapter.CheckCanInteract(11))
		{
			return;
		}
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || AzurWorld.HomeMgr.isInHome || BattleManager.IsInBattle(heroEntity.BindHandle) || (AzurWorld.mountMgr.IsRidingAnyMount() && !PuzzleManager.HaveCanTriggerPuzzle()))
		{
			return;
		}
		if (AzurWorld.PuzzleMgr.IsPetPuzzleRequestPending || AzurWorld.UIBattleDataMgr.CheckPetPuzzleInCD() || (AzurWorld.UIBattleDataMgr.GetPetPuzzleDoing() && !AzurWorld.UIBattleDataMgr.CheckPetPuzzleOutMaxCD()))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_puzzle_cd_tips"));
			return;
		}
		HeroData data = heroEntity.data;
		if (data == null)
		{
			return;
		}
		if (data.petEntity == null || data.petEntity.entity.IsDataNull() || data.petEntity.entity.data == null)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_petriddle_notpet"));
		}
		else
		{
			if (!AzurWorld.mountMgr.IsRidingAnyMount() && data.petEntity.GetEntity<PetEntity>().data.fluentBehaviorType == EFluentBehaviorType.SwitchExit)
			{
				return;
			}
			if (AzurWorld.mountMgr.IsRidingAnyMount())
			{
				if (isPress && PuzzleManager.HaveCanTriggerPuzzle())
				{
					PuzzleManager.CastPetDecryptSkill(data.petEntity.GetEntity<PetEntity>().data.UUID);
				}
				return;
			}
			SkillProperty.Skill skillBySlot = heroEntity.data.skillProperty.GetSkillBySlot(5);
			if (!isPress && skillBySlot.id == heroEntity.data.skillSyncInfo.curSkillId)
			{
				DispatchSkillEvent(EInputEventType.PetPuzzleSkill, ESkillEventType.Charging);
			}
			else
			{
				if (!isPress)
				{
					return;
				}
				DispatchInterruptEvent(EInputEventType.PetPuzzleSkill);
				m_shareInputData.ResetInput();
				if (PuzzleManager.SetTriggerPuzzleData(data.petEntity))
				{
					AzurWorld.UIBattleDataMgr.SetPetPuzzleDoing(isDoing: true);
					AzurWorld.UIBattleDataMgr.RecordPetPuzzleDoingEntityId(data.petEntity.entity.data.entityId);
					AzurWorld.UIBattleDataMgr.RecordPetPuzzleMaxTime();
					AzurWorld.UIBattleDataMgr.RecordPetPuzzleTime();
					HeroEntity heroEntity2 = heroEntity;
					if (heroEntity2.state.GetCurrentStateType() != EFsmStateType.KnockUp && heroEntity2.data.characterControlProperty.IsGrounded())
					{
						SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
						skillTransmitArgs.slot = 5;
						skillTransmitArgs.skillId = skillBySlot.id;
						skillTransmitArgs.isPetPuzzle = true;
						heroEntity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SkillStart, skillTransmitArgs);
						skillTransmitArgs.Free();
					}
					else
					{
						SkillTransmitArgs skillTransmitArgs2 = ClassManager.Get<SkillTransmitArgs>();
						skillTransmitArgs2.slot = 5;
						skillTransmitArgs2.skillId = skillBySlot.id;
						skillTransmitArgs2.isPetPuzzle = true;
						heroEntity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.PetSkillStart, skillTransmitArgs2);
						skillTransmitArgs2.Free();
					}
					PetHandler handler = data.petEntity.GetEntity<PetEntity>().handler;
					if (handler.onFinishPuzzle == null)
					{
						handler.onFinishPuzzle = new EventListHandler<EntityHandle, bool>();
					}
					data.petEntity.GetEntity<PetEntity>().handler.onFinishPuzzle.Add(AzurWorld.UIBattleDataMgr.OnPetDecryptRouletteWithEntity);
					data.petEntity.GetEntity<PetEntity>().data.petPuzzleStayState = data.petEntity.GetEntity<PetEntity>().data.IsPresent();
					if (!data.petEntity.GetEntity<PetEntity>().data.IsPresent())
					{
						data.petEntity.GetEntity<PetEntity>().data.SetIsTempStay(isTempStay: true);
						data.petEntity.GetEntity<PetEntity>().data.SetIsManualStopBT(isStop: false);
						data.petEntity.GetEntity<PetEntity>().SetShow();
						DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
						dissolveArgs.isShow = true;
						dissolveArgs.dissolveTime = 0f;
						data.petEntity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.DyingDissolve, dissolveArgs);
						dissolveArgs.Free();
					}
				}
				else
				{
					OnPetBattleSkill(isPress);
				}
			}
		}
	}

	private void OnPetBattleSkill(bool isPress)
	{
		if (!isPress || !CheckCanInput() || CameraManager.IsCurrentCamera(ECameraType.UltimateSkill) || AzurWorld.HomeMgr.isInHome || !(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is HeroEntity { data: not null } heroEntity) || heroEntity.data.aliveState != EEntityAliveState.Alive || heroEntity.state.IsSwimming())
		{
			return;
		}
		PetEntity petEntity = heroEntity.data.petEntity?.GetEntity<PetEntity>();
		if (petEntity == null || !petEntity.IsValid())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_petriddle_notpet"));
		}
		else
		{
			if (petEntity.data.aliveState != EEntityAliveState.Alive || petEntity.data.fluentBehaviorType == EFluentBehaviorType.JointStrikeSkill || petEntity.data.fluentBehaviorType == EFluentBehaviorType.PetUltimate)
			{
				return;
			}
			AliveProperty aliveProperty = heroEntity.data.petEntity.GetEntity<PetEntity>().data.aliveProperty;
			bool flag = false;
			if (aliveProperty != null)
			{
				float maxSp = aliveProperty.maxSp;
				if ((float)aliveProperty.luaSp < maxSp)
				{
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
			SkillProperty.Skill skillBySlot = petEntity.data.skillProperty.GetSkillBySlot(205);
			SkillProperty.Skill skillBySlot2 = petEntity.data.skillProperty.GetSkillBySlot(206);
			if (skillBySlot == null || !skillBySlot.Ready() || skillBySlot2 == null || !skillBySlot2.Ready())
			{
				return;
			}
			ESkillSlotType skillSlotType = GetSkillSlotType(EInputEventType.PetUltimate);
			SkillProperty.Skill skillBySlot3 = heroEntity.data.skillProperty.GetSkillBySlot((int)skillSlotType);
			if (skillBySlot3 != null && skillBySlot3.coolDown.Ready())
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				petEntity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SkillStop, skillStopTransmitArgs);
				skillStopTransmitArgs.Free();
				m_playerEntity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.CastInput, null);
				if (heroEntity.state.GetCurrentStateType() != EFsmStateType.KnockUp && heroEntity.data.characterControlProperty.IsGrounded())
				{
					SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
					skillTransmitArgs.slot = (int)skillSlotType;
					skillTransmitArgs.direction = GetSkillDirection(skillBySlot3.config);
					skillTransmitArgs.skillId = skillBySlot3.id;
					heroEntity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SkillStart, skillTransmitArgs);
					skillTransmitArgs.Free();
				}
				else
				{
					SkillTransmitArgs skillTransmitArgs2 = ClassManager.Get<SkillTransmitArgs>();
					skillTransmitArgs2.slot = (int)skillSlotType;
					skillTransmitArgs2.direction = GetSkillDirection(skillBySlot3.config);
					skillTransmitArgs2.skillId = skillBySlot3.id;
					heroEntity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.PetSkillStart, skillTransmitArgs2);
					skillTransmitArgs2.Free();
				}
				MediaPackUtility.CustomMediaPackPlay(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, EMediaPackBattleEvent.PetSubSkill);
			}
		}
	}

	public override void Update(float deltaTime)
	{
		if (m_shareInputData.CheckCanPreInput() && m_shareInputData.preInputType == EInputEventType.PetUltimate && SkillCastCheck(m_shareInputData.preInputType, (ESkillSlotType)m_shareInputData.preInputSlot, record: false))
		{
			OnSkill(m_shareInputData.preInputType, (ESkillSlotType)m_shareInputData.preInputSlot, EInputTriggerType.Down);
			m_shareInputData.ResetInput();
		}
	}
}
