using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ControlProperty : BaseProperty
{
	public enum EMoveType
	{
		None,
		[InspectorName("地面")]
		Ground,
		[InspectorName("空中")]
		Air,
		[InspectorName("游泳")]
		WaterSurface,
		[InspectorName("水下")]
		WaterUnder,
		[InspectorName("滑翔")]
		Glide,
		[InspectorName("空中悬挂飞行")]
		HookAir
	}

	[Flags]
	public enum ECanMoveType
	{
		CanGround = 2,
		CanAir = 4,
		CanWaterSurface = 8,
		CanGlide = 0x20,
		CanHookAir = 0x40
	}

	public bool useRootmotion = true;

	public bool blockMoveSync;

	private int useRootmotionCounter;

	private int canBeInterruptedCounter;

	private int canMoveCounter;

	private int canSkillMoveCounter;

	private int canMoveInSKillingCounter;

	private int canRotateCounter;

	private int canAttackCounter;

	private int canSkillCounter;

	private int cannotBreakCounter;

	private int canPopperPartySkillCounter;

	private int immuneWeakPointDamageCouter;

	private EWeakBreakState m_weakState;

	private int showCounter;

	private int timelineCounter;

	private int canUseGravityCounter;

	private int m_interruptSkillCounter;

	private int m_ignoreSkillReleaseCheckCounter;

	private int m_stealthCounter;

	private bool m_forceLowQuality;

	private int m_passiveSkillEffectVisibleCount;

	private int m_waterAreaRestrictions = 1;

	public float currentAltitudeLimit;

	private bool m_canSwitchIn;

	private Dictionary<int, int> m_skillSlotFreezeMap = new Dictionary<int, int>(6);

	private MyDictionary<int, int> m_foreReveiveInputMap = new MyDictionary<int, int>(6);

	public bool underFrozen;

	private int m_moveType;

	private bool m_RoadFirst;

	private EMoveType m_DefaultMoveType;

	private EMoveType m_currentMoveType;

	private new int entityId;

	public bool isEvadeKeyPressOverTime;

	public EntityVisibleData m_entityLogicActiveData { get; private set; }

	public EntityVisibleData m_entityShowActiveData { get; private set; }

	public EntityVisibleData m_entityColldierActiveData { get; private set; }

	public EffectHiddenData EffectHideData { get; } = new EffectHiddenData();

	public MyFloat dodgeRecoverTime { get; private set; }

	public bool waterAreaRestrictions => m_waterAreaRestrictions > 0;

	public int stealthCounter => m_stealthCounter;

	public StealthElementTempData stealthElementTempData { get; set; }

	public float stealthFade { get; set; } = -1f;

	public int rageCounter { get; set; }

	public bool timelineTarget => timelineCounter > 0;

	public bool logicActive => m_entityLogicActiveData.show;

	public bool show => m_entityShowActiveData.show;

	public bool colliderActive => m_entityColldierActiveData.show;

	public bool inWeakState
	{
		get
		{
			EWeakBreakState weakState = m_weakState;
			return weakState == EWeakBreakState.WeakBreaking || weakState == EWeakBreakState.WeakBreakEnding;
		}
	}

	public bool inLittleWeakState
	{
		get
		{
			EWeakBreakState weakState = m_weakState;
			return weakState == EWeakBreakState.LittleWeakBreaking || weakState == EWeakBreakState.LittleWeakBreakEnding;
		}
	}

	public bool canBeInterrupted => canBeInterruptedCounter == 0;

	public bool interruptSkill => m_interruptSkillCounter > 0;

	public bool ignoreSkillReleaseCheck => m_ignoreSkillReleaseCheckCounter > 0;

	public bool passiveSkillEffectVisible => m_passiveSkillEffectVisibleCount > 0;

	public bool canMove => canMoveCounter <= 0;

	public bool canSkillMove => canSkillMoveCounter <= 0;

	public bool canMoveInSkilling => canMoveInSKillingCounter > 0;

	public bool canSkill => canSkillCounter == 0;

	public bool canBreak => cannotBreakCounter == 0;

	public bool canPopperPartySkill => canPopperPartySkillCounter == 0;

	public bool isStealth => m_stealthCounter > 0;

	public bool isForceLowQuality => m_forceLowQuality;

	public bool isRage => rageCounter > 0;

	public bool canRotate => canRotateCounter <= 0;

	public bool useGravity => canUseGravityCounter <= 0;

	public bool canJump => m_skillSlotFreezeMap.get_Item(114) == 0;

	public bool canDoubleJump => m_skillSlotFreezeMap.get_Item(115) == 0;

	public bool canDodge
	{
		get
		{
			if (m_skillSlotFreezeMap.get_Item(101) == 0)
			{
				return m_skillSlotFreezeMap.get_Item(756) == 0;
			}
			return false;
		}
	}

	public bool canSkillSlot2 => m_skillSlotFreezeMap.get_Item(2) == 0;

	public bool canSkillSlot3 => m_skillSlotFreezeMap.get_Item(3) == 0;

	public bool canSkillSlot4 => m_skillSlotFreezeMap.get_Item(4) == 0;

	public bool canSwitchIn
	{
		get
		{
			return m_canSwitchIn;
		}
		set
		{
			m_canSwitchIn = value;
		}
	}

	public int fallFreezeFrame { get; private set; }

	public MyFloat moveSpeed { get; private set; }

	public int controlElementsMask { get; private set; }

	public float knockUpStartHeight { get; private set; }

	public bool inAir { get; private set; }

	public bool background { get; private set; }

	public EMovementDirectionType movementDirectionType { get; private set; }

	public bool CanFly
	{
		get
		{
			if (!CanAir && !CanGlide)
			{
				return CanHookAir;
			}
			return true;
		}
	}

	public bool IsAreaLimitedFly
	{
		get
		{
			if (!CanAir)
			{
				return CanHookAir;
			}
			return true;
		}
	}

	public bool CanAir => (m_moveType & 4) > 0;

	public bool CanGround => (m_moveType & 2) > 0;

	public bool CanWaterSurface => (m_moveType & 8) > 0;

	public bool CanGlide => (m_moveType & 0x20) > 0;

	public bool CanHookAir => (m_moveType & 0x40) > 0;

	public bool IsRoadFirst => m_RoadFirst;

	public EMoveType defaultMoveType => m_DefaultMoveType;

	public EMoveType currentMoveType
	{
		get
		{
			return m_currentMoveType;
		}
		set
		{
			m_currentMoveType = value;
			AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.characterMovement != null)
			{
				aliveEntity.characterMovement.currentMoveType = (int)m_currentMoveType;
			}
		}
	}

	public event Action<bool> onCanMoveChanged;

	public bool cannotSearch(AliveData data)
	{
		if (WorldAdapter.GetPlayerIsUnbelievable())
		{
			if (data.entityType != EEntityType.Hero)
			{
				return data.entityType == EEntityType.Monster;
			}
			return true;
		}
		return false;
	}

	public bool IsValidMoveType(EMoveType moveType)
	{
		int num = 1 << (int)moveType;
		return (m_moveType & num) > 0;
	}

	public void SetAllowMoveType(EMoveType moveType)
	{
		m_moveType |= 1 << (int)moveType;
	}

	public void SetIsRoadFirst(bool isRoadFirst)
	{
		m_RoadFirst = isRoadFirst;
	}

	public void SetDefaultMoveType(EMoveType moveType)
	{
		m_DefaultMoveType = moveType;
	}

	public void SetStealthCounter(int stealthCounter)
	{
		m_stealthCounter = stealthCounter;
	}

	public void SetForceLowQuality(bool force)
	{
		m_forceLowQuality = force;
	}

	public ControlProperty()
	{
		dodgeRecoverTime = -1;
		fallFreezeFrame = 0;
		underFrozen = false;
		useRootmotion = true;
		canRotateCounter = 0;
		canMoveCounter = 0;
		canSkillMoveCounter = 0;
		canMoveInSKillingCounter = 0;
		canAttackCounter = 0;
		canSkillCounter = 0;
		controlElementsMask = 0;
		m_interruptSkillCounter = 0;
		canPopperPartySkillCounter = 0;
		canUseGravityCounter = 0;
		immuneWeakPointDamageCouter = 0;
		m_moveType = 0;
		m_RoadFirst = false;
		m_weakState = EWeakBreakState.None;
		movementDirectionType = EMovementDirectionType.Rocker;
		m_DefaultMoveType = EMoveType.Ground;
		currentMoveType = EMoveType.Ground;
		showCounter = 0;
		timelineCounter = 0;
		m_ignoreSkillReleaseCheckCounter = 0;
		inAir = false;
		m_skillSlotFreezeMap.Clear();
		m_skillSlotFreezeMap.Add(1, 0);
		m_skillSlotFreezeMap.Add(2, 0);
		m_skillSlotFreezeMap.Add(3, 0);
		m_skillSlotFreezeMap.Add(4, 0);
		m_skillSlotFreezeMap.Add(114, 0);
		m_skillSlotFreezeMap.Add(115, 0);
		m_skillSlotFreezeMap.Add(101, 0);
		m_skillSlotFreezeMap.Add(102, 0);
		m_skillSlotFreezeMap.Add(301, 0);
		m_skillSlotFreezeMap.Add(756, 0);
		m_skillSlotFreezeMap.Add(755, 0);
		m_skillSlotFreezeMap.Add(201, 0);
		m_skillSlotFreezeMap.Add(203, 0);
		m_foreReveiveInputMap.Clear();
		m_foreReveiveInputMap.Add(1, 0);
		m_foreReveiveInputMap.Add(2, 0);
		m_foreReveiveInputMap.Add(3, 0);
		m_foreReveiveInputMap.Add(4, 0);
		m_foreReveiveInputMap.Add(6, 0);
		m_foreReveiveInputMap.Add(7, 0);
		m_foreReveiveInputMap.Add(5, 0);
		m_foreReveiveInputMap.Add(11, 0);
		m_foreReveiveInputMap.Add(15, 0);
		m_entityShowActiveData = new EntityVisibleData();
		m_entityLogicActiveData = new EntityVisibleData();
		m_entityColldierActiveData = new EntityVisibleData();
		isEvadeKeyPressOverTime = false;
		canSwitchIn = true;
	}

	public void SetEntityId(int entityId)
	{
		this.entityId = entityId;
	}

	public void SetLogicActive(bool b, EntityVisibleData.EEntityVisibleSourceType sourceType = EntityVisibleData.EEntityVisibleSourceType.None, int priority = 0, int operaCount = 1)
	{
		m_entityLogicActiveData.OperatorStruct(sourceType, b, priority);
	}

	public void ClearLogicSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		m_entityLogicActiveData.ClearSourceType(sourceType, priority);
	}

	public bool CheckLogicSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		return m_entityLogicActiveData.CheckSourceType(sourceType, priority);
	}

	public void SetShow(bool b, EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0, int operaCount = 1)
	{
		if (aliveData.entityType != EEntityType.Hero)
		{
			_ = aliveData.entityType;
			_ = 13;
		}
		m_entityShowActiveData.OperatorStruct(sourceType, b, priority);
	}

	public void ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		m_entityShowActiveData.ClearSourceType(sourceType, priority);
	}

	public bool CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		return m_entityShowActiveData.CheckSourceType(sourceType, priority);
	}

	public int GetSourceTypeCount(EntityVisibleData.EEntityVisibleSourceType sourceType, out bool flag, int priority = 0)
	{
		return m_entityShowActiveData.GetSourceTypeCount(sourceType, out flag, priority);
	}

	public void SetColliderActive(bool b, EntityVisibleData.EEntityVisibleSourceType sourceType = EntityVisibleData.EEntityVisibleSourceType.None, int priority = 0, int operaCount = 1)
	{
		EEntityType entityType = aliveData.entityType;
		if (entityType != EEntityType.Hero)
		{
			_ = 13;
		}
		m_entityColldierActiveData.OperatorStruct(sourceType, b, priority);
	}

	public void ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		m_entityColldierActiveData.ClearSourceType(sourceType, priority);
	}

	public bool CheckColliderSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		return m_entityColldierActiveData.CheckSourceType(sourceType, priority);
	}

	public void SetBackground(EntityVisibleData.EEntityVisibleSourceType visibleSourceType, bool background)
	{
		if (!background)
		{
			this.background = false;
		}
		else if ((aliveData.entityType != EEntityType.Pet || !((!(EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>()?.data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.WorldControl))) ?? false)) && (visibleSourceType == EntityVisibleData.EEntityVisibleSourceType.Formation || visibleSourceType == EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl || visibleSourceType == EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch || visibleSourceType == EntityVisibleData.EEntityVisibleSourceType.OnLookTimeline))
		{
			this.background = true;
		}
	}

	public void SetPassiveSkillEffectVisible(bool active)
	{
		if (active)
		{
			m_passiveSkillEffectVisibleCount++;
		}
		else
		{
			m_passiveSkillEffectVisibleCount = MyMath.Max(0, m_passiveSkillEffectVisibleCount - 1);
		}
	}

	public void SetIgnoreSkillReleaseCheck(bool b)
	{
		if (b)
		{
			m_ignoreSkillReleaseCheckCounter++;
		}
		else
		{
			m_ignoreSkillReleaseCheckCounter--;
		}
	}

	public void SetTimelineTarget(bool b)
	{
		if (b)
		{
			timelineCounter++;
		}
		else
		{
			timelineCounter--;
		}
	}

	public void SetCannotBreak(bool b)
	{
		if (b)
		{
			cannotBreakCounter++;
		}
		else
		{
			cannotBreakCounter--;
		}
	}

	public void SetDodgeRecoverTime(MyFloat a)
	{
		dodgeRecoverTime = a;
	}

	public void SetFallFreezeFrame(int v)
	{
		fallFreezeFrame = v;
	}

	public void SetInAir(bool value)
	{
		inAir = value;
	}

	public void SetKnockUpStartHeight(float v)
	{
		knockUpStartHeight = v;
	}

	public void SetCanRotate(bool canRotate)
	{
		if (canRotate)
		{
			canRotateCounter--;
		}
		else
		{
			canRotateCounter++;
		}
	}

	public void SetFreezeSkillSlot(ESkillSlotType slotType, bool canUse)
	{
		if (m_skillSlotFreezeMap.ContainsKey((int)slotType))
		{
			if (canUse)
			{
				m_skillSlotFreezeMap.get_Item((int)slotType)--;
			}
			else
			{
				m_skillSlotFreezeMap.get_Item((int)slotType)++;
			}
		}
	}

	public void SetRelieveWaterAreaRestrictions(bool relieve)
	{
		if (relieve)
		{
			m_waterAreaRestrictions--;
		}
		else
		{
			m_waterAreaRestrictions++;
		}
	}

	public bool CanForceReceiveInputType(EInputEventType type)
	{
		return m_foreReveiveInputMap[(int)type] != 0;
	}

	public void AddStealthCounter()
	{
		m_stealthCounter++;
	}

	public void RemoveStealthCounter()
	{
		m_stealthCounter--;
	}

	public int GetFreezeSkillSlotCounter(int slotType)
	{
		int value = 0;
		m_skillSlotFreezeMap.TryGetValue(slotType, out value);
		return value;
	}

	public void SetCanBeInterrupted(bool canBeInterrupted)
	{
		if (canBeInterrupted)
		{
			canBeInterruptedCounter--;
		}
		else
		{
			canBeInterruptedCounter++;
		}
	}

	public void SetForceReceiveInput(EInputEventType type, bool b)
	{
		if (b)
		{
			m_foreReveiveInputMap[(int)type]++;
		}
		else
		{
			m_foreReveiveInputMap[(int)type]--;
		}
	}

	public void SetInterruptSkill(bool b)
	{
		if (b)
		{
			m_interruptSkillCounter++;
		}
		else
		{
			m_interruptSkillCounter--;
		}
	}

	public void SetCanMove(bool canMove)
	{
		bool flag = this.canMove;
		if (canMove)
		{
			canMoveCounter--;
		}
		else
		{
			canMoveCounter++;
		}
		bool flag2 = this.canMove;
		if (flag != flag2)
		{
			onCanMoveChanged?.Invoke(flag2);
		}
	}

	public void SetCanSkillMove(bool canMove)
	{
		if (canMove)
		{
			canSkillMoveCounter--;
		}
		else
		{
			canSkillMoveCounter++;
		}
	}

	public void SetCanMoveInSkilling(bool canMove)
	{
		if (canMove)
		{
			canMoveInSKillingCounter++;
		}
		else
		{
			canMoveInSKillingCounter--;
		}
	}

	public void SetWeakState(EWeakBreakState state)
	{
		bool flag = state == EWeakBreakState.None != (m_weakState == EWeakBreakState.None);
		m_weakState = state;
		if (flag)
		{
			entityHandle?.GetEntity<AliveEntity>()?.handler.onWeakStateChangeHandler?.Invoke(state != EWeakBreakState.None);
		}
	}

	public EWeakBreakState GetWeakState()
	{
		return m_weakState;
	}

	public void SetCanAttack(bool canAttack)
	{
		SetFreezeSkillSlot(ESkillSlotType.Attack, canAttack);
	}

	public void SetCanSkill(bool canSkill)
	{
		if (canSkill)
		{
			canSkillCounter--;
		}
		else
		{
			canSkillCounter++;
		}
	}

	public void SetCanPopperPartySkill(bool canSkill)
	{
		bool flag = canPopperPartySkill;
		if (canSkill)
		{
			canPopperPartySkillCounter--;
		}
		else
		{
			canPopperPartySkillCounter++;
		}
		if (flag != canPopperPartySkill)
		{
			if (canPopperPartySkill)
			{
				EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.ActiveSkill);
			}
			else
			{
				EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.UnActiveSkill);
			}
		}
	}

	public void SetCanUseGravity(bool canUseGravity)
	{
		if (canUseGravity)
		{
			canUseGravityCounter--;
		}
		else
		{
			canUseGravityCounter++;
		}
	}

	public void SetMovementDirectionType(EMovementDirectionType movementDirectionType)
	{
		this.movementDirectionType = movementDirectionType;
	}

	public void SetMoveSpeed(MyFloat speed)
	{
		moveSpeed = speed;
	}

	public void AddControlElementMask(EControlElementType type)
	{
		controlElementsMask |= 1 << (int)type;
	}

	public void RemoveControlElementMask(EControlElementType type)
	{
		if (HasControlElement(type))
		{
			controlElementsMask -= 1 << (int)type;
		}
	}

	public bool HasControlElement(EControlElementType type)
	{
		int num = 1 << (int)type;
		return (controlElementsMask & num) > 0;
	}

	public bool UnderControl()
	{
		if (!HasControlElement(EControlElementType.KnockUp) && !HasControlElement(EControlElementType.Down) && !HasControlElement(EControlElementType.KnockBack) && !HasControlElement(EControlElementType.Stun) && !HasControlElement(EControlElementType.Bond) && !HasControlElement(EControlElementType.Sleep))
		{
			return HasControlElement(EControlElementType.MindControl);
		}
		return true;
	}

	public override void OnReset()
	{
		SetWeakState(EWeakBreakState.None);
		base.OnReset();
		blockMoveSync = false;
		timelineCounter = 0;
		immuneWeakPointDamageCouter = 0;
		dodgeRecoverTime = -1;
		canBeInterruptedCounter = 0;
		canMoveCounter = 0;
		canSkillMoveCounter = 0;
		m_moveType = 0;
		canRotateCounter = 0;
		canSkillCounter = 0;
		canPopperPartySkillCounter = 0;
		canAttackCounter = 0;
		controlElementsMask = 0;
		m_interruptSkillCounter = 0;
		cannotBreakCounter = 0;
		canUseGravityCounter = 0;
		rageCounter = 0;
		m_waterAreaRestrictions = 1;
		m_ignoreSkillReleaseCheckCounter = 0;
		canMoveInSKillingCounter = 0;
		m_stealthCounter = 0;
		useRootmotionCounter = 0;
		movementDirectionType = EMovementDirectionType.Rocker;
		m_DefaultMoveType = EMoveType.Ground;
		currentMoveType = EMoveType.Ground;
		m_forceLowQuality = false;
		m_skillSlotFreezeMap.Clear();
		m_skillSlotFreezeMap.Add(1, 0);
		m_skillSlotFreezeMap.Add(2, 0);
		m_skillSlotFreezeMap.Add(3, 0);
		m_skillSlotFreezeMap.Add(4, 0);
		m_skillSlotFreezeMap.Add(114, 0);
		m_skillSlotFreezeMap.Add(115, 0);
		m_skillSlotFreezeMap.Add(101, 0);
		m_skillSlotFreezeMap.Add(102, 0);
		m_skillSlotFreezeMap.Add(301, 0);
		m_skillSlotFreezeMap.Add(756, 0);
		m_skillSlotFreezeMap.Add(755, 0);
		m_skillSlotFreezeMap.Add(201, 0);
		m_skillSlotFreezeMap.Add(203, 0);
		inAir = false;
		useRootmotion = true;
		m_foreReveiveInputMap.Clear();
		m_foreReveiveInputMap.Add(1, 0);
		m_foreReveiveInputMap.Add(2, 0);
		m_foreReveiveInputMap.Add(3, 0);
		m_foreReveiveInputMap.Add(4, 0);
		m_foreReveiveInputMap.Add(6, 0);
		m_foreReveiveInputMap.Add(7, 0);
		m_foreReveiveInputMap.Add(5, 0);
		m_foreReveiveInputMap.Add(11, 0);
		m_foreReveiveInputMap.Add(15, 0);
		m_entityShowActiveData.OnReset();
		m_entityLogicActiveData.OnReset();
		m_entityColldierActiveData.OnReset();
		useRootmotionCounter = 0;
		showCounter = 0;
		canMoveInSKillingCounter = 0;
		fallFreezeFrame = 0;
		moveSpeed = 0;
		knockUpStartHeight = 0f;
		currentAltitudeLimit = 0f;
		EffectHideData?.Clear();
		m_ignoreSkillReleaseCheckCounter = 0;
		m_stealthCounter = 0;
		stealthElementTempData = default;
		stealthFade = -1f;
		onCanMoveChanged = null;
		m_RoadFirst = false;
		background = false;
		m_passiveSkillEffectVisibleCount = 0;
		isEvadeKeyPressOverTime = false;
		underFrozen = false;
	}

	public void OnReborn()
	{
		SetWeakState(EWeakBreakState.None);
		timelineCounter = 0;
		immuneWeakPointDamageCouter = 0;
		dodgeRecoverTime = -1;
		canBeInterruptedCounter = 0;
		canMoveCounter = 0;
		m_moveType = 0;
		canRotateCounter = 0;
		canSkillCounter = 0;
		canPopperPartySkillCounter = 0;
		canAttackCounter = 0;
		controlElementsMask = 0;
		m_interruptSkillCounter = 0;
		cannotBreakCounter = 0;
		canUseGravityCounter = 0;
		stealthElementTempData = default;
		m_ignoreSkillReleaseCheckCounter = 0;
		canMoveInSKillingCounter = 0;
		m_stealthCounter = 0;
		useRootmotionCounter = 0;
		movementDirectionType = EMovementDirectionType.Rocker;
		m_DefaultMoveType = EMoveType.Ground;
		m_forceLowQuality = false;
		m_skillSlotFreezeMap.Clear();
		m_skillSlotFreezeMap.Add(1, 0);
		m_skillSlotFreezeMap.Add(2, 0);
		m_skillSlotFreezeMap.Add(3, 0);
		m_skillSlotFreezeMap.Add(4, 0);
		m_skillSlotFreezeMap.Add(114, 0);
		m_skillSlotFreezeMap.Add(115, 0);
		m_skillSlotFreezeMap.Add(101, 0);
		m_skillSlotFreezeMap.Add(102, 0);
		m_skillSlotFreezeMap.Add(301, 0);
		m_skillSlotFreezeMap.Add(756, 0);
		m_skillSlotFreezeMap.Add(755, 0);
		m_skillSlotFreezeMap.Add(201, 0);
		m_skillSlotFreezeMap.Add(203, 0);
		inAir = false;
		useRootmotion = true;
		m_foreReveiveInputMap.Clear();
		m_foreReveiveInputMap.Add(1, 0);
		m_foreReveiveInputMap.Add(2, 0);
		m_foreReveiveInputMap.Add(3, 0);
		m_foreReveiveInputMap.Add(4, 0);
		m_foreReveiveInputMap.Add(6, 0);
		m_foreReveiveInputMap.Add(7, 0);
		m_foreReveiveInputMap.Add(5, 0);
		m_foreReveiveInputMap.Add(11, 0);
		m_foreReveiveInputMap.Add(15, 0);
		underFrozen = false;
	}
}
