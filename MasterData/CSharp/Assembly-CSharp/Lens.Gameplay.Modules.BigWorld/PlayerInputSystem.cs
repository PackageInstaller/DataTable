using System.Collections.Generic;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld;
using Gameplay.Modules.BigWorld.Entity.Player.WorldPlayer.Input.InputAction;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerInputSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_playerEntity;

	private InputShareData m_inputShareData;

	private Dictionary<int, float> m_continuePress;

	private List<PlayerInputAction> m_playerInputActions = new List<PlayerInputAction>(16);

	private bool unfocusInterrupt;

	private ESkillSlotType attackSlotType;

	public override string className { get; set; } = "PlayerInputSystem";

	public override bool isUpdateFrameAble { get; }

	public EntityHandle controllingHeroEntity
	{
		get
		{
			if (m_playerEntity?.GetEntity<PlayerEntity>() == null)
			{
				return null;
			}
			if (m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity == null)
			{
				return null;
			}
			if (m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.entity.data.entityType == EEntityType.Mount)
			{
				return m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<MountEntity>()?.data.rider;
			}
			return m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity;
		}
	}

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		m_inputShareData = ClassManager.Get<InputShareData>();
		m_inputShareData.Init(entity);
		RegisterInputKey(EInputKeyType.None);
		RegisterInputKey(EInputKeyType.EMainJump);
		RegisterInputKey(EInputKeyType.EMainAttack);
		RegisterInputKey(EInputKeyType.EMainEvade);
		RegisterInputKey(EInputKeyType.EMainCountermeasures);
		RegisterInputKey(EInputKeyType.EMainSkill);
		RegisterInputKey(EInputKeyType.EMainUltimateSkill);
		RegisterInputKey(EInputKeyType.EMainMouseLock);
		RegisterInputKey(EInputKeyType.EPopperPartyClickMouseLook);
		RegisterInputKey(EInputKeyType.ESkillCancel);
		RegisterInputKey(EInputKeyType.EMainMouseLockAlways);
		RegisterInputKey(EInputKeyType.EMainPetSkill);
		RegisterInputKey(EInputKeyType.EMainPetSkillWithoutBattle);
		RegisterInputKey(EInputKeyType.EMainPopperPartySkill);
		RegisterInputKey(EInputKeyType.EMainHideShowPet);
		RegisterInputKey(EInputKeyType.EMainPetBreakSkill);
		RegisterInputKey(EInputKeyType.EMainSwitchWalkMove);
		RegisterInputKey(EInputKeyType.EMainLockTarget);
		RegisterInputKey(EInputKeyType.EMainSwimSprint);
		RegisterInputKey(EInputKeyType.EMainMountFly);
		RegisterInputKey(EInputKeyType.EMainFlyUp);
		RegisterInputKey(EInputKeyType.EMainFlyFall);
		RegisterInputKey(EInputKeyType.EMainFlySprint);
		RegisterInputKey(EInputKeyType.EMainPetCatch);
		RegisterInputKey(EInputKeyType.EMainPetStartCatch);
		RegisterInputKey(EInputKeyType.EMainPetCatchLeft);
		RegisterInputKey(EInputKeyType.EMainPetCatchRight);
		RegisterAxisInput(InputManager.EInputAxisType.EMainMoveMent);
		RegisterInputKey(EInputKeyType.EPageSkyBattleAttack);
		RegisterInputKey(EInputKeyType.EPageSkyBattleStoreAttack);
		RegisterInputKey(EInputKeyType.EPageSkyBattleRollSkill);
		RegisterInputKey(EInputKeyType.EPageSkyBattleRushSkill);
		RegisterInputKey(EInputKeyType.EPageCoolRunningSkill);
		m_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Add(OnControllingEntitySwitch);
		UIManager.uiListenerMiddleware?.SyncPlayerInputLock();
		InputManager.RefreshMouseControl();
	}

	private void OnControllingEntitySwitch(EntityHandle lastEntity, EntityHandle nextEntity)
	{
	}

	private void RegisterInputKey(EInputKeyType inputKeyType)
	{
		InputTypeParama inputTypeParama = new InputTypeParama
		{
			inputKeyType = inputKeyType
		};
		PlayerInputAction playerInputAction = null;
		switch (inputKeyType)
		{
		case EInputKeyType.None:
			playerInputAction = ClassManager.Get<PlayerSkillInputAction>();
			break;
		case EInputKeyType.EMainJump:
			playerInputAction = ClassManager.Get<JumpInputAction>();
			break;
		case EInputKeyType.EMainAttack:
			playerInputAction = ClassManager.Get<AttackInputAction>();
			break;
		case EInputKeyType.EMainEvade:
			playerInputAction = ClassManager.Get<EvadeInputAction>();
			break;
		case EInputKeyType.EMainCountermeasures:
			playerInputAction = ClassManager.Get<CountermeasuresInputAction>();
			break;
		case EInputKeyType.EMainSkill:
			playerInputAction = ClassManager.Get<SkillTwoInputAction>();
			break;
		case EInputKeyType.EMainUltimateSkill:
			playerInputAction = ClassManager.Get<UltimateSkillInputAction>();
			break;
		case EInputKeyType.EMainMouseLock:
		case EInputKeyType.EPopperPartyClickMouseLook:
			playerInputAction = ClassManager.Get<MouseLockInputAction>();
			break;
		case EInputKeyType.EMainMouseLockAlways:
			playerInputAction = ClassManager.Get<MouseLockAlwaysInputAction>();
			break;
		case EInputKeyType.EMainPetSkill:
			playerInputAction = ClassManager.Get<PetSkillInputAction>();
			break;
		case EInputKeyType.EMainPetSkillWithoutBattle:
			playerInputAction = ClassManager.Get<PetSkillInputAction>();
			break;
		case EInputKeyType.EMainHideShowPet:
			playerInputAction = ClassManager.Get<HideShowPetInputAction>();
			break;
		case EInputKeyType.EMainPetBreakSkill:
			playerInputAction = ClassManager.Get<JointStrikeInputAction>();
			break;
		case EInputKeyType.EMainSwitchWalkMove:
			playerInputAction = ClassManager.Get<WalkInputAction>();
			break;
		case EInputKeyType.EMainLockTarget:
			playerInputAction = ClassManager.Get<LockTargetInputAction>();
			break;
		case EInputKeyType.EMainSwimSprint:
			playerInputAction = ClassManager.Get<SwimSprintInputAction>();
			break;
		case EInputKeyType.EMainFlyUp:
			playerInputAction = ClassManager.Get<FlyUpInputAction>();
			break;
		case EInputKeyType.EMainFlyFall:
			playerInputAction = ClassManager.Get<FlyFallInputAction>();
			break;
		case EInputKeyType.EMainFlySprint:
			playerInputAction = ClassManager.Get<FlySprintInputAction>();
			break;
		case EInputKeyType.EMainPetCatch:
			playerInputAction = ClassManager.Get<PetCatchInputAction>();
			break;
		case EInputKeyType.EMainPetStartCatch:
			playerInputAction = ClassManager.Get<StartPetCatchInputAction>();
			break;
		case EInputKeyType.EMainPetCatchLeft:
			playerInputAction = ClassManager.Get<PetCatchLeftSelectInputAction>();
			break;
		case EInputKeyType.EMainPetCatchRight:
			playerInputAction = ClassManager.Get<PetCatchRightSelectInputAction>();
			break;
		case EInputKeyType.EMainPopperPartySkill:
			playerInputAction = ClassManager.Get<PopperPartySkillInputAction>();
			break;
		case EInputKeyType.EPageSkyBattleAttack:
			playerInputAction = ClassManager.Get<FlightSkillInputAction>();
			break;
		case EInputKeyType.EPageSkyBattleStoreAttack:
			playerInputAction = ClassManager.Get<FlightUltimateSkillInputAction>();
			break;
		case EInputKeyType.EPageSkyBattleRushSkill:
			playerInputAction = ClassManager.Get<FlightTravelRushAction>();
			break;
		case EInputKeyType.EPageSkyBattleRollSkill:
			playerInputAction = ClassManager.Get<FlightTravelEvadeAction>();
			break;
		case EInputKeyType.EPageCoolRunningSkill:
			playerInputAction = ClassManager.Get<CoolRunningSkillAction>();
			break;
		case EInputKeyType.ESkillCancel:
			playerInputAction = ClassManager.Get<SkillCancelInputAction>();
			break;
		}
		if (playerInputAction != null)
		{
			playerInputAction.RegisterInput(inputTypeParama, m_playerEntity, m_inputShareData);
			m_playerInputActions.Add(playerInputAction);
		}
	}

	private void RegisterAxisInput(InputManager.EInputAxisType inputAxisType)
	{
		InputTypeParama inputTypeParama = new InputTypeParama
		{
			inputAxisType = inputAxisType
		};
		PlayerInputAction playerInputAction = null;
		switch (inputAxisType)
		{
		case InputManager.EInputAxisType.EMainMoveMent:
			playerInputAction = ClassManager.Get<MoveInputAction>();
			break;
		}
		if (playerInputAction != null)
		{
			playerInputAction.RegisterInput(inputTypeParama, m_playerEntity, m_inputShareData);
			m_playerInputActions.Add(playerInputAction);
		}
	}

	public override void OnReset()
	{
		InputManager.ReleaseTemporaryGMMouse();
		for (int i = 0; i < m_playerInputActions.Count; i++)
		{
			m_playerInputActions.get_Item(i).UnRegisterInput();
			ClassManager.Free(m_playerInputActions.get_Item(i));
		}
		m_playerInputActions.Clear();
		m_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
		m_playerEntity = null;
		if (Macro.SKILL_OPT_VALUE && m_inputShareData != null)
		{
			ClassManager.Free(m_inputShareData);
			m_inputShareData = null;
		}
		base.OnReset();
	}

	private void RefreshAttackStatus()
	{
		if (!(controllingHeroEntity?.entity is AliveEntity aliveEntity))
		{
			return;
		}
		ESkillSlotType eSkillSlotType = ESkillSlotType.Attack;
		if (aliveEntity.state.GetCurrentStateType() == EFsmStateType.Evade)
		{
			eSkillSlotType = ESkillSlotType.EvadeAttack;
			if (aliveEntity.data.entityType == EEntityType.Hero && (aliveEntity.data as HeroData).InWitchTime)
			{
				eSkillSlotType = ESkillSlotType.EvadeBoostAttack;
			}
		}
		else if (aliveEntity.data.entityType == EEntityType.Hero && (aliveEntity.data as HeroData).InWitchTime)
		{
			eSkillSlotType = ESkillSlotType.EvadeBoostAttack;
		}
		if (eSkillSlotType != attackSlotType)
		{
			attackSlotType = eSkillSlotType;
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = (int)attackSlotType;
			ExternalManager.DispatchEvent(EExternalEventType.RefreshAttackStatus, e);
			ClassManager.Free(e);
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	private PlayerInputAction GetInput<T>() where T : PlayerInputAction
	{
		for (int i = 0; i < m_playerInputActions.Count; i++)
		{
			PlayerInputAction playerInputAction = m_playerInputActions.get_Item(i);
			if (typeof(T) == playerInputAction.GetType())
			{
				return playerInputAction;
			}
		}
		return null;
	}

	public bool TryConsumeAttackPreInput()
	{
		if (m_inputShareData == null || !m_inputShareData.CheckCanPreInput() || m_inputShareData.preInputType != EInputEventType.Attack || Macro.openAIControlMove)
		{
			return false;
		}
		PlayerData playerData = m_playerEntity.GetEntity<PlayerEntity>()?.data;
		if (playerData == null || IsInputLocked(playerData) || (TimeManager.pause && !WorldAdapter.GetIsDetectSkillOn()))
		{
			return false;
		}
		if (!(playerData.controllingEntity?.entity is AliveEntity aliveEntity) || !(GetInput<AttackInputAction>() is AttackInputAction attackInputAction))
		{
			return false;
		}
		bool flag = false;
		switch (m_inputShareData.inputTriggerType)
		{
		case EInputTriggerType.Down:
			flag = attackInputAction.CastKeyDown(aliveEntity.BindHandle, record: false);
			break;
		case EInputTriggerType.Up:
			flag = attackInputAction.CastKeyUp(aliveEntity.BindHandle, record: false);
			break;
		}
		if (flag)
		{
			m_inputShareData.ResetInput();
		}
		return flag;
	}

	private static bool IsInputLocked(PlayerData playerData)
	{
		if (playerData.playerMouseLock)
		{
			return !InputManager.ignoreLock;
		}
		return false;
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("FSMGraphSystem::OnUpdate"))
		{
			if (!Application.isFocused)
			{
				if (!unfocusInterrupt)
				{
					unfocusInterrupt = true;
					InputManager.ClearPlayerMoveAxisInputForFocusLoss();
					for (int i = 0; i < m_playerInputActions.Count; i++)
					{
						m_playerInputActions.get_Item(i).OnFocused(isFocused: false);
					}
					if (m_playerEntity != null && m_playerEntity.IsValid())
					{
						_ = m_playerEntity.GetEntity<PlayerEntity>()?.data.isAFK ?? false;
					}
					else
						_ = 0;
				}
			}
			else
			{
				if (unfocusInterrupt)
				{
					InputManager.NotifyPlayerMoveInputRefocused();
				}
				unfocusInterrupt = false;
			}
			for (int j = 0; j < m_playerInputActions.Count; j++)
			{
				PlayerInputAction playerInputAction = m_playerInputActions.get_Item(j);
				if (!(playerInputAction is IInputUpdate inputUpdate))
				{
					continue;
				}
				if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity && aliveEntity.data.controlMode != BaseData.ControlMode.NormalControl)
				{
					using (Singleton<RecordInputManager>.Instance.EnterInputUpdate(aliveEntity, playerInputAction.GetType().FullName))
					{
						inputUpdate.Update(deltaTime);
					}
				}
				else
				{
					inputUpdate.Update(deltaTime);
				}
			}
			m_inputShareData.Update();
			RefreshAttackStatus();
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		return m_playerEntity != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.UIControlSkill:
		{
			UIControlSkillTransmitArgs uIControlSkillTransmitArgs = args as UIControlSkillTransmitArgs;
			PlayerInputAction input5 = GetInput<PlayerSkillInputAction>();
			if (input5 != null && input5 is PlayerSkillInputAction playerSkillInputAction)
			{
				playerSkillInputAction.OnSkill(uIControlSkillTransmitArgs.inputEventType, playerSkillInputAction.GetSkillSlotType(uIControlSkillTransmitArgs.inputEventType), EInputTriggerType.Down, record: false);
			}
			break;
		}
		case ETransmitType.SimulationMove:
		{
			MoveTransmitArgs moveTransmitArgs = args as MoveTransmitArgs;
			PlayerInputAction input4 = GetInput<MoveInputAction>();
			if (input4 != null && input4 is MoveInputAction moveInputAction2 && moveTransmitArgs != null)
			{
				moveInputAction2.OnCharacterMove(moveTransmitArgs.dir);
			}
			break;
		}
		case ETransmitType.SimulationJump:
		{
			PlayerInputAction input = GetInput<JumpInputAction>();
			if (input != null && input is JumpInputAction jumpInputAction)
			{
				jumpInputAction.OnCharacterJump(isPress: true);
			}
			break;
		}
		case ETransmitType.SimulateFallDown:
		{
			PlayerInputAction input2 = GetInput<FlyFallInputAction>();
			if (input2 != null && input2 is FlyFallInputAction flyFallInputAction)
			{
				bool value = (args as CommonArgs).GetValue<bool>("SIMULATE_FALL_DOWN");
				flyFallInputAction.OnMainFlyFall(value);
			}
			break;
		}
		case ETransmitType.SimulationAttack:
		{
			PlayerInputAction input3 = GetInput<AttackInputAction>();
			if (input3 != null && input3 is AttackInputAction attackInputAction && !attackInputAction.CastKeyDown(controllingHeroEntity, record: false))
			{
				attackInputAction.CastKeyUp(controllingHeroEntity, record: false);
			}
			break;
		}
		case ETransmitType.ResetMountAutoMove:
			if (GetInput<MoveInputAction>() is MoveInputAction moveInputAction)
			{
				moveInputAction.ResetMountAutoMove();
			}
			break;
		case ETransmitType.ResetPreInputCache:
			if (m_inputShareData != null)
			{
				m_inputShareData.ResetInput();
			}
			break;
		}
	}
}
