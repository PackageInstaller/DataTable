using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/模拟输入序列")]
[Description("模拟输入序列")]
[Name("模拟输入序列", 0)]
public class SimulateInput : ActionTask
{
	private const string RecordPath = "Assets/ResourcesAssets/Config/Other/InputRecord/ast_inputRecordConfig_{0}.asset";

	public BBParameter<int> RecordID;

	private InputRecordConfig _recordValues;

	private AssetOperation _handle;

	private float _duration;

	private int _axisFrameIndex;

	private int _boolFrameIndex;

	private int _singleAxisFrameIndex;

	private InputManager _inputManager;

	private bool _skill1HoldFromPress;

	private float _skill1HoldTriggerTime;

	private bool _attackKeyDown;

	private bool _attackKeyPressed;

	private float _attackPressedTime;

	private EInputKeyType _lastInputKey;

	private bool _lastInputPressed;

	private Vector2 _curUpdateAxis = Vector2.zero;

	protected override void OnExecute()
	{
		if (RecordID.isNoneOrNull)
		{
			EndAction(success: false);
			return;
		}
		_inputManager = InputManager.GetSelfInstance();
		CacheSkill1HoldConfig();
		entity.GetEntity<HeroEntity>()?.handler.onHeroAutoFightModeChange.Add(OnAutoFightModeChange);
		ExternalManager.LoadAssetSyncNew<InputRecordConfig>($"Assets/ResourcesAssets/Config/Other/InputRecord/ast_inputRecordConfig_{RecordID.value}.asset", OnLoadEnd);
	}

	private void OnLoadEnd(Object o, AssetOperation h)
	{
		_handle = h;
		_recordValues = o as InputRecordConfig;
		if (_recordValues == null)
		{
			EndAction(success: false);
		}
	}

	protected override void OnUpdate()
	{
		if (_curUpdateAxis != Vector2.zero)
		{
			entity.GetEntity<AliveEntity>().state.globalData.movementInput = _curUpdateAxis;
		}
		_duration += TimeManager.globalDeltaTime;
		int num = 0;
		for (num = _axisFrameIndex; num < _recordValues.recordAxisValues.Count && !(_recordValues.recordAxisValues.get_Item(num).frameTime > _duration); num++)
		{
			RecordAxisValue recordAxisValue = _recordValues.recordAxisValues.get_Item(num);
			_axisFrameIndex++;
			if (!recordAxisValue.TryGetKeyType(out var keyType))
			{
				Debug.LogError("Skip invalid simulated axis action '" + recordAxisValue.actionName + "'.");
			}
			else if (keyType == InputManager.EInputAxisType.EMainMoveMent)
			{
				_curUpdateAxis = recordAxisValue.value;
				entity.GetEntity<AliveEntity>().state.globalData.movementInput = _curUpdateAxis;
			}
		}
		for (num = _boolFrameIndex; num < _recordValues.recordBoolValues.Count && !(_recordValues.recordBoolValues.get_Item(num).frameTime > _duration); num++)
		{
			RecordBoolValue recordBoolValue = _recordValues.recordBoolValues.get_Item(num);
			_boolFrameIndex++;
			if (!recordBoolValue.TryGetKeyType(out var keyType2))
			{
				Debug.LogError("Skip invalid simulated input action '" + recordBoolValue.actionName + "'.");
				continue;
			}
			_lastInputKey = keyType2;
			_lastInputPressed = recordBoolValue.value;
			if (!recordBoolValue.value)
			{
				ReleaseSimulatedInput(keyType2);
				continue;
			}
			if (keyType2 == EInputKeyType.EMainAttack)
			{
				OnSimulatedAttackKey(isPress: true);
				continue;
			}
			ESkillSlotType skillSlotType = GetSkillSlotType(keyType2);
			if (skillSlotType != ESkillSlotType.None)
			{
				CastSkill(GetInputEventType(keyType2), skillSlotType);
				continue;
			}
			switch (keyType2)
			{
			case EInputKeyType.EMainJump:
				Jump();
				break;
			case EInputKeyType.EMainCountermeasures:
				Countermeasures();
				break;
			case EInputKeyType.EMainPetSkill:
				PetSkillAction();
				break;
			case EInputKeyType.EMainPetSkillWithoutBattle:
				PetSkillAction();
				break;
			}
		}
		if (_attackKeyPressed && _skill1HoldFromPress)
		{
			_attackPressedTime += TimeManager.globalDeltaTime;
			if (TryOnKeyPressSkill1(_attackPressedTime))
			{
				_attackKeyPressed = false;
			}
		}
		if (_axisFrameIndex >= _recordValues.recordAxisValues.Count && _boolFrameIndex >= _recordValues.recordBoolValues.Count && entity.GetEntity<AliveEntity>().data.skillSyncInfo.nextSkillId <= 0)
		{
			EndAction();
		}
	}

	private bool StateSkillLagTimeCheck(Fsm state, ESkillSlotType slot)
	{
		switch (slot)
		{
		case ESkillSlotType.Attack:
		case ESkillSlotType.Skill1:
		case ESkillSlotType.Skill2:
		case ESkillSlotType.EvadeAttack:
		case ESkillSlotType.EvadeBoostAttack:
		case ESkillSlotType.AerialAttack:
			return state.CheckStateTransitionValidity(EFsmStateType.Skill);
		case ESkillSlotType.Evade:
		case ESkillSlotType.EvadeBack:
			return state.CheckStateTransitionValidity(EFsmStateType.Evade);
		case ESkillSlotType.DoubleJump:
			return state.CheckStateTransitionValidity(EFsmStateType.CurveDoubleJump);
		case ESkillSlotType.Jump:
			if (!state.CheckStateTransitionValidity(EFsmStateType.CurveJump) && !state.CheckStateTransitionValidity(EFsmStateType.CurveFastJump))
			{
				return state.CheckStateTransitionValidity(EFsmStateType.CurveStandJump);
			}
			return true;
		default:
			return true;
		}
	}

	private void DispatchInterruptEvent(EInputEventType type)
	{
		if (SkillUtility.CanInterruptSkill(entity, type, Vector2.zero))
		{
			SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
			skillEventTransmitArgs.inputControlType = type;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
			skillEventTransmitArgs.Free();
		}
	}

	private Vector2 GetSkillDirection(TDSkillsubLogic skillConfig)
	{
		return LockUtility.GetSkillLockDirection(skillConfig, entity);
	}

	private bool SkillCastCheck(EInputEventType inputEventType, ESkillSlotType slot)
	{
		if (slot == ESkillSlotType.None)
		{
			return false;
		}
		SkillProperty.Skill skillBySlot = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot((int)slot);
		if (skillBySlot != null && skillBySlot.Ready() && CheckCanCastSkill(inputEventType, (int)slot))
		{
			return skillBySlot.CanReleaseSkill(entity.GetEntity<AliveEntity>().data);
		}
		return false;
	}

	private bool CheckCanCastSkill(EInputEventType type, int slot)
	{
		bool flag = entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId > 0;
		if (!entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded() && !CanAerialAttack(slot))
		{
			return false;
		}
		bool flag2 = entity.GetEntity<AliveEntity>().data.controlProperty.CanForceReceiveInputType(type);
		if (flag | flag2)
		{
			return flag2;
		}
		if (!entity.GetEntity<AliveEntity>().data.controlProperty.canSkill && type != EInputEventType.Attack)
		{
			return false;
		}
		return entity.GetEntity<AliveEntity>().data.controlProperty.GetFreezeSkillSlotCounter(slot) == 0;
	}

	private bool CanAerialAttack(int slot)
	{
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Mount && entity.GetEntity<AliveEntity>().state.IsFlying())
		{
			return true;
		}
		if (entity.GetEntity<AliveEntity>().data.entityType != EEntityType.Mount && slot == 301)
		{
			return true;
		}
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.ControllableEntity)
		{
			return slot == 4;
		}
		return false;
	}

	public bool CastSkill(EInputEventType inputEvent, ESkillSlotType slot)
	{
		if (!StateSkillLagTimeCheck(entity.GetEntity<AliveEntity>().state, slot))
		{
			return false;
		}
		if (!SkillCastCheck(inputEvent, slot))
		{
			return false;
		}
		DispatchInterruptEvent(inputEvent);
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.inContinuousAttack && slot != ESkillSlotType.EvadeBoostAttack)
		{
			SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs.type = ESkillEventType.ContinuousAttack;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
		}
		else if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.eventBridgeInterrupt)
		{
			SkillEventTransmitArgs skillEventTransmitArgs2 = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs2.type = ESkillEventType.InterruptSkill;
			skillEventTransmitArgs2.inputControlType = inputEvent;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs2);
		}
		else
		{
			SkillProperty.Skill skillBySlot = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot((int)slot);
			SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.slot = (int)slot;
			skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
			skillTransmitArgs.skillId = skillBySlot.id;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			skillTransmitArgs.Free();
		}
		return true;
	}

	private ESkillSlotType GetSkillSlotType(EInputKeyType type)
	{
		switch (type)
		{
		case EInputKeyType.EMainAttack:
			if (entity.GetEntity<AliveEntity>().state.Jump())
			{
				return ESkillSlotType.AerialAttack;
			}
			if (entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Evade)
			{
				if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero && (entity.GetEntity<AliveEntity>().data as HeroData).InWitchTime)
				{
					return ESkillSlotType.EvadeBoostAttack;
				}
				return ESkillSlotType.EvadeAttack;
			}
			return ESkillSlotType.Attack;
		case EInputKeyType.EMainSkill:
			return ESkillSlotType.Skill2;
		case EInputKeyType.EMainUltimateSkill:
			return ESkillSlotType.UltraSkill;
		case EInputKeyType.EMainEvade:
			if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.evadeType != EEvadeDirectionType.Back)
			{
				return ESkillSlotType.Evade;
			}
			return ESkillSlotType.EvadeBack;
		case EInputKeyType.EMainInteraction:
		case EInputKeyType.EMainPetBreakSkill:
			return ESkillSlotType.PlayerJointStrikeSkill;
		default:
			return ESkillSlotType.None;
		}
	}

	private EInputEventType GetInputEventType(EInputKeyType type)
	{
		switch (type)
		{
		case EInputKeyType.EMainAttack:
			return EInputEventType.Attack;
		case EInputKeyType.EMainSkill:
			return EInputEventType.Skill2;
		case EInputKeyType.EMainCountermeasures:
			return EInputEventType.Countermeasures;
		case EInputKeyType.EMainPetSkill:
			return EInputEventType.PetUltimate;
		case EInputKeyType.EMainUltimateSkill:
			return EInputEventType.Skill3;
		case EInputKeyType.EMainInteraction:
		case EInputKeyType.EMainPetBreakSkill:
			return EInputEventType.JointStrikeSkill;
		case EInputKeyType.EMainEvade:
		case EInputKeyType.EMainFlySprint:
		case EInputKeyType.EMainSwimSprint:
			return EInputEventType.Dodge;
		case EInputKeyType.EMainJump:
		case EInputKeyType.EMainFlyUp:
			return EInputEventType.Jump;
		default:
			return EInputEventType.None;
		}
	}

	private void Jump()
	{
		if (CheckCanDoubleJump())
		{
			if (StateSkillLagTimeCheck(entity.GetEntity<AliveEntity>().state, ESkillSlotType.DoubleJump))
			{
				DispatchInterruptEvent(EInputEventType.Jump);
				DoubleJumpOrFly();
			}
		}
		else
		{
			if (!CheckCanJump() || !StateSkillLagTimeCheck(entity.GetEntity<AliveEntity>().state, ESkillSlotType.Jump))
			{
				return;
			}
			DispatchInterruptEvent(EInputEventType.Jump);
			if (entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name == "FastRun")
			{
				if (entity.GetEntity<AliveEntity>().data.aliveProperty.moveSpeed < 1f || entity.GetEntity<AliveEntity>().data.aliveProperty.fastRunSpeedFactor < 1f)
				{
					entity.GetEntity<AliveEntity>().data.characterControlProperty.jumpLateralSpeed = 7.15f;
					DoJump();
				}
				else
				{
					float jumpLateralSpeed = entity.GetEntity<AliveEntity>().data.aliveProperty.moveSpeed * entity.GetEntity<AliveEntity>().data.aliveProperty.fastRunSpeedFactor;
					entity.GetEntity<AliveEntity>().data.characterControlProperty.jumpLateralSpeed = jumpLateralSpeed;
					DoJump();
				}
			}
			else if (entity.GetEntity<AliveEntity>().data.aliveProperty.moveSpeed < 1f)
			{
				entity.GetEntity<AliveEntity>().data.characterControlProperty.jumpLateralSpeed = 5.5f;
				DoJump();
			}
			else
			{
				entity.GetEntity<AliveEntity>().data.characterControlProperty.jumpLateralSpeed = entity.GetEntity<AliveEntity>().data.aliveProperty.moveSpeed;
				DoJump();
			}
		}
	}

	private bool CheckCanJump()
	{
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Mount && (entity.GetEntity<AliveEntity>() as MountEntity).data.canOperateJumpState == 0)
		{
			return false;
		}
		bool flag = entity.GetEntity<AliveEntity>().data.characterControlProperty.IsOnGround();
		if (!(entity.GetEntity<AliveEntity>().data.controlProperty.canJump & flag))
		{
			return entity.GetEntity<AliveEntity>().data.controlProperty.CanForceReceiveInputType(EInputEventType.Jump);
		}
		return true;
	}

	private bool CheckCanDoubleJump()
	{
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Mount)
		{
			MountEntity mountEntity = entity.GetEntity<AliveEntity>() as MountEntity;
			if (WorldHelper.IsInFlyForbidArea())
			{
				return false;
			}
			if (mountEntity.data.controlProperty.CanAir && EntityManager.CheckCanOperateFly())
			{
				return !entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded();
			}
			if (mountEntity.data.canOperateJumpState != 2)
			{
				return false;
			}
		}
		if (entity.GetEntity<AliveEntity>().data.controlProperty.canJump || entity.GetEntity<AliveEntity>().data.controlProperty.CanForceReceiveInputType(EInputEventType.Jump))
		{
			return !entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded();
		}
		return false;
	}

	private void DoJump()
	{
		entity.GetEntity<AliveEntity>().state.SetTrigger(entity.GetEntity<AliveEntity>().state.globalData.Jump);
		entity.GetEntity<AliveEntity>().Transmit(ETransmitType.Jump, null);
		CastSkillArgs castSkillArgs = ClassManager.Get<CastSkillArgs>();
		castSkillArgs.entityId = entity.GetEntity<AliveEntity>().data.entityId;
		EventManager.Dispatch(EEventType.Jump, castSkillArgs);
		ClassManager.Free(castSkillArgs);
	}

	private void DoubleJumpOrFly()
	{
		if (entity.GetEntity<AliveEntity>() is MountEntity mountEntity && mountEntity.data.controlProperty.CanAir)
		{
			mountEntity.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstFly);
			return;
		}
		entity.GetEntity<AliveEntity>().state.SetTrigger(entity.GetEntity<AliveEntity>().state.globalData.DoubleJump);
		entity.GetEntity<AliveEntity>().Transmit(ETransmitType.Jump, null);
	}

	private void Countermeasures()
	{
		if (StateSkillLagTimeCheck(entity.GetEntity<AliveEntity>().state, ESkillSlotType.Countermeasures) && SkillCastCheck(EInputEventType.Countermeasures, ESkillSlotType.Countermeasures))
		{
			DispatchInterruptEvent(EInputEventType.Countermeasures);
			SkillProperty.Skill skillBySlot = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(209);
			SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.slot = 209;
			skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
			skillTransmitArgs.skillId = skillBySlot.id;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			skillTransmitArgs.Free();
		}
	}

	private void PetSkillAction()
	{
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
		{
			SkillProperty.Skill skillBySlot = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(5);
			SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.slot = 5;
			skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
			skillTransmitArgs.skillId = skillBySlot.id;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.PetSkillStart, skillTransmitArgs);
			skillTransmitArgs.Free();
		}
	}

	protected override void OnStop()
	{
		entity.GetEntity<HeroEntity>()?.handler.onHeroAutoFightModeChange.Remove(OnAutoFightModeChange);
		ReleaseLastInput();
		OnSimulatedAttackKey(isPress: false);
		if (_handle.IsValid)
		{
			_handle.Dispose();
			_handle = default;
		}
		_recordValues = null;
		_axisFrameIndex = 0;
		_boolFrameIndex = 0;
		_singleAxisFrameIndex = 0;
		_duration = 0f;
		_inputManager = null;
		_curUpdateAxis = Vector2.zero;
		_skill1HoldFromPress = false;
		_skill1HoldTriggerTime = 0f;
		_attackKeyDown = false;
		_attackKeyPressed = false;
		_attackPressedTime = 0f;
	}

	private void CacheSkill1HoldConfig()
	{
		_skill1HoldFromPress = false;
		_skill1HoldTriggerTime = 0f;
		SkillProperty.Skill skill = entity.GetEntity<AliveEntity>()?.data.skillProperty.GetSkillBySlot(2);
		if (!(skill?.config == null) && skill.config.inputTriggerType == 1)
		{
			_skill1HoldFromPress = true;
			_skill1HoldTriggerTime = (float)skill.config.holdTriggerTime * 0.001f;
		}
	}

	private void OnSimulatedAttackKey(bool isPress)
	{
		if (isPress)
		{
			if (!_attackKeyDown)
			{
				_attackKeyDown = true;
				_attackKeyPressed = true;
				_attackPressedTime = 0f;
				CastSkill(EInputEventType.Attack, GetSkillSlotType(EInputKeyType.EMainAttack));
			}
		}
		else if (_attackKeyDown)
		{
			_attackKeyDown = false;
			if (_attackKeyPressed)
			{
				_attackKeyPressed = false;
				_attackPressedTime = 0f;
			}
			else
			{
				DispatchCharging(EInputKeyType.EMainAttack);
			}
		}
	}

	private void OnAutoFightModeChange(bool isOpen)
	{
		if (!isOpen)
		{
			ReleaseLastInput();
		}
	}

	private void ReleaseLastInput()
	{
		if (_lastInputPressed)
		{
			_lastInputPressed = false;
			ReleaseSimulatedInput(_lastInputKey);
		}
	}

	private void ReleaseSimulatedInput(EInputKeyType keyType)
	{
		if (keyType == EInputKeyType.EMainAttack)
		{
			OnSimulatedAttackKey(isPress: false);
		}
		else
		{
			DispatchCharging(keyType);
		}
	}

	private void DispatchCharging(EInputKeyType keyType)
	{
		if ((uint)(keyType - 38) > 4u)
		{
			return;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity.data.skillSyncInfo.curSkillId <= 0)
		{
			return;
		}
		SkillProperty.Skill skill = aliveEntity.data.skillProperty.GetSkill(aliveEntity.data.skillSyncInfo.curSkillId);
		if (skill?.config == null)
		{
			return;
		}
		List<int> skillTag = skill.config.GetSkillTag();
		switch (keyType)
		{
		case EInputKeyType.EMainAttack:
			if (!skillTag.Contains(23) && !skillTag.Contains(2) && !skillTag.Contains(1))
			{
				return;
			}
			break;
		case EInputKeyType.EMainSkill:
			if (!skillTag.Contains(3))
			{
				return;
			}
			break;
		}
		SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.type = ESkillEventType.Charging;
		skillEventTransmitArgs.inputControlType = GetInputEventType(keyType);
		aliveEntity.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
		skillEventTransmitArgs.Free();
	}

	private bool TryOnKeyPressSkill1(float pressedTime)
	{
		if (pressedTime < _skill1HoldTriggerTime)
		{
			return false;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot(2);
		if (skillBySlot?.config == null)
		{
			return false;
		}
		if (aliveEntity.data.skillSyncInfo.skillState == ESkillStateType.InSkill && (!aliveEntity.data.controlProperty.interruptSkill || !aliveEntity.data.controlProperty.CanForceReceiveInputType(EInputEventType.Skill1)))
		{
			return false;
		}
		if (!StateSkillLagTimeCheck(aliveEntity.state, ESkillSlotType.Skill1) || !SkillCastCheck(EInputEventType.Skill1, ESkillSlotType.Skill1))
		{
			return false;
		}
		SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
		skillEventTransmitArgs.inputControlType = EInputEventType.Skill1;
		aliveEntity.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
		skillEventTransmitArgs.Free();
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.slot = 2;
		skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
		skillTransmitArgs.skillId = skillBySlot.id;
		aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
		if (aliveEntity.data.skillSyncInfo.nextSkillId > 0)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(aliveEntity.data.skillSyncInfo.nextSkillId);
			if (data != null && data.inputTriggerType == 1)
			{
				List<int> skillTag = data.GetSkillTag();
				if (skillTag.Contains(23) || skillTag.Contains(2) || skillTag.Contains(1))
				{
					aliveEntity.Transmit(ETransmitType.TriggerNextChargeSkill, null);
				}
			}
		}
		return true;
	}
}
