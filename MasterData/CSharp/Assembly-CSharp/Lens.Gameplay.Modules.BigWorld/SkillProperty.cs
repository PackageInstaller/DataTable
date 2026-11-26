using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillProperty : BaseProperty
{
	public class PassiveSkill : Skill
	{
		public enum PassiveSkillState
		{
			None,
			Validitying
		}

		public PassiveSkillState passiveSkillState { get; private set; }

		public SkillValidityConditionArrayObject skillValidityConditionArrayObject { get; private set; }

		public void SetSkillValidityConditionArrayObject(SkillValidityConditionArrayObject _skillValidityConditionArrayObject)
		{
			skillValidityConditionArrayObject = _skillValidityConditionArrayObject;
		}

		public void SetPassiveSkillState(PassiveSkillState _passiveSkillState)
		{
			passiveSkillState = _passiveSkillState;
		}

		public override void OnReset()
		{
			base.OnReset();
			passiveSkillState = PassiveSkillState.None;
			if (skillValidityConditionArrayObject != null)
			{
				ClassManager.Free(skillValidityConditionArrayObject);
				skillValidityConditionArrayObject = null;
			}
		}
	}

	public class Skill : IClass
	{
		public bool hasLockTarget;

		public int id { get; set; } = 1001;

		public CoolDown coolDown { get; set; } = new CoolDown();

		public ESkillConditionType conditionType { get; set; }

		public List<int> conditionValue { get; set; } = new List<int>(2);

		public int priority { get; set; }

		public MyFloat skillDistance { get; set; }

		public bool isPassive { get; set; }

		public TDSkill skillConfig { get; set; }

		public TDSkillsubLogic config { get; set; }

		public int selfCDGroup { get; set; }

		public MyFloat selfCD { get; set; }

		public int publicCDGroup { get; set; }

		public MyFloat publicCD { get; set; }

		public MyFloat GCD { get; set; }

		public int aiCastPriority { get; set; }

		public MyFloat aiCastWeight { get; set; }

		public MyFloat attackTokenNeeded { get; set; }

		public MyVector3 lockTargetPosition { get; set; }

		public MyVector3 lockTargetForward { get; set; }

		public float petResponseSp { get; set; }

		public int skillLevel { get; private set; }

		public int emotionIndex { get; set; }

		public EntityHandle owner { get; private set; }

		public bool CanReleaseState { get; private set; }

		public bool needPlayTimeline { get; set; }

		public SkillPlayer skillPlayer { get; private set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void SetSkillPlayer(SkillPlayer skillPlayer)
		{
			this.skillPlayer = skillPlayer;
		}

		public void ResetCDToDefault()
		{
			coolDown.SetCoolTime(config.coolDownDefault.ToFloat() / 1000.ToFloat());
			coolDown.currentChargeCount = config.coolDownCountDefault;
		}

		public bool Ready()
		{
			return coolDown.Ready();
		}

		public void SetLevel(int level)
		{
			skillLevel = level;
		}

		public virtual void OnReset()
		{
			if (owner.GetEntity<AliveEntity>().data.isMainControl)
			{
				using OnSkillStopTransmitArgs onSkillStopTransmitArgs = ClassManager.Get<OnSkillStopTransmitArgs>();
				onSkillStopTransmitArgs.skillId = skillConfig.id;
				using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
				transmitTriggerParams.entity = owner;
				transmitTriggerParams.args = onSkillStopTransmitArgs;
				SmartTriggerManager.Trigger(ETriggerType.OnSkillUnload, transmitTriggerParams);
			}
			skillPlayer = null;
			owner.GetEntity<AliveEntity>().data.aliveProperty.RemoveSpHpChangeEvent(OnSpHpChange);
			coolDown.OnReset();
			conditionValue.Clear();
			priority = 0;
			petResponseSp = 0f;
			skillDistance = 0;
			isPassive = false;
			skillConfig = default;
			config = default;
			aiCastWeight = 0;
			aiCastPriority = 0;
			conditionType = ESkillConditionType.None;
			selfCDGroup = 0;
			selfCD = 0;
			publicCDGroup = 0;
			publicCD = 0;
			GCD = 0;
			attackTokenNeeded = 0;
			id = 0;
			lockTargetPosition = MyVector3.zero;
			hasLockTarget = false;
			lockTargetForward = MyVector3.forward;
			owner = null;
			CanReleaseState = false;
			skillLevel = 0;
			emotionIndex = 0;
			needPlayTimeline = false;
		}

		public void SetOwner(EntityHandle entity)
		{
			owner = entity;
			AliveData data = owner.GetEntity<AliveEntity>().data;
			coolDown.ownerEntityId = data.skillProperty.entityId;
			data.aliveProperty.RegisterSpHpChangeEvent(OnSpHpChange);
		}

		public void Update(MyFloat dt)
		{
			if (!coolDown.InCD())
			{
				return;
			}
			CanReleaseState = false;
			AliveData aliveData = owner?.GetEntity<AliveEntity>()?.data;
			if (aliveData == null || !aliveData.skillProperty.isSkillCDPaused)
			{
				if (Singleton<RecordInputManager>.Instance.IsRecordOrReplayEntity(coolDown.ownerEntityId))
				{
					coolDown.RefreshCoolTimeRecord(dt);
				}
				else
				{
					coolDown.RefreshCoolTime(dt);
				}
			}
			CheckCanUse();
		}

		private void CheckCanUse()
		{
			int num = (BattleManager.IsInKiBoBattle() ? config.kiBoSpMax : config.spCost);
			bool flag = owner.GetEntity<AliveEntity>().data.aliveProperty.sp >= (float)num && !coolDown.InCD();
			if (flag == CanReleaseState)
			{
				return;
			}
			CanReleaseState = flag;
			if (CanReleaseState)
			{
				using (CDReadyTriggerParams cDReadyTriggerParams = ClassManager.Get<CDReadyTriggerParams>())
				{
					cDReadyTriggerParams.entity = owner;
					cDReadyTriggerParams.skill = this;
					SmartTriggerManager.Trigger(ETriggerType.CDReady, cDReadyTriggerParams);
				}
			}
		}

		private void OnSpHpChange(EAliveSpHpChangeType arg1, int arg2)
		{
			CheckCanUse();
		}
	}

	public EventListHandler<int> addSkillDynamicHandler = new EventListHandler<int>();

	private readonly HashSet<int> m_dynamicSkillIds = new HashSet<int>();

	private Dictionary<int, int> m_skinSkillIdMap = new Dictionary<int, int>();

	private Dictionary<int, int> m_gradeSkillMap = new Dictionary<int, int>();

	private Dictionary<int, int> m_skinSkillIdReverseMap = new Dictionary<int, int>();

	private Dictionary<int, int> m_gradeSkillReverseMap = new Dictionary<int, int>();

	private int m_pauseSkillCDCount;

	public ulong ownerUUID => aliveData?.UUID ?? 0;

	private Dictionary<int, Skill> m_baseSkillMapBySlot { get; set; }

	private Dictionary<int, Skill> m_skillMapBySlot { get; set; }

	private Dictionary<int, Skill> m_noSlotSkillMapBySkillId { get; set; }

	private Dictionary<int, bool> m_skillInTimerState { get; set; }

	public Vector3 translateSpeed { get; set; }

	public Vector3 logicFrameStartPosition { get; set; }

	public bool hasTranslate { get; set; }

	public bool accumulatedVelocity { get; set; }

	public int lastCastNormalAttackId { get; private set; }

	public bool playedEnd { get; private set; }

	public MyVector3 lastSkillDestination { get; private set; }

	public int IndependentGroup { get; set; }

	public int targetFrame { get; set; }

	public int ultraSkillId => GetSkillBySlot(4)?.id ?? 0;

	public int attackSkillId => GetSkillBySlot(1)?.id ?? 0;

	public int evadeSkillId => GetSkillBySlot(101)?.id ?? 0;

	public List<Skill> skills { get; set; }

	public int nextSkillSlot { get; private set; }

	public MyFloat nextSkillDelayedTime { get; private set; }

	public MyVector2 nextSkillDir { get; private set; }

	public SkillInitData skillInitData { get; private set; }

	public TKnockBack knockBackConfig { get; private set; }

	public bool isSkillCDPaused => m_pauseSkillCDCount > 0;

	public event Action NextCastSkillChanged;

	public event Action SkillCooldownChanged;

	public void SetPlayedEnd(bool playedEnd)
	{
		this.playedEnd = playedEnd;
	}

	public void SetLastSkillDestination(MyVector3 v)
	{
		lastSkillDestination = v;
	}

	public void SetCastNormalAttackId(int id)
	{
		id = GetMappedSkillId(id, out var _);
		lastCastNormalAttackId = id;
	}

	public void AddSkinSkillIdMapping(int originalSkillId, int skinSkillId)
	{
		m_skinSkillIdMap.set_Item(originalSkillId, skinSkillId);
		m_skinSkillIdReverseMap.set_Item(skinSkillId, originalSkillId);
	}

	public bool TryGetSkinSkillId(int originalSkillId, out int skinSkillId)
	{
		bool flag = m_skinSkillIdMap.TryGetValue(originalSkillId, out skinSkillId);
		if (!flag)
		{
			skinSkillId = originalSkillId;
		}
		return flag;
	}

	public void ClearSkinSkillIdMapping()
	{
		m_skinSkillIdMap.Clear();
		m_skinSkillIdReverseMap.Clear();
	}

	public void AddGradeSkillIdMapping(int originalSkillId, int gradeSkillId)
	{
		m_gradeSkillMap.set_Item(originalSkillId, gradeSkillId);
		m_gradeSkillReverseMap.set_Item(gradeSkillId, originalSkillId);
	}

	public bool TryGetGradeSkillId(int originalSkillId, out int gradeSkillId)
	{
		bool flag = m_gradeSkillMap.TryGetValue(originalSkillId, out gradeSkillId);
		if (!flag)
		{
			gradeSkillId = originalSkillId;
		}
		return flag;
	}

	public void ClearGradeSkillIdMapping()
	{
		m_gradeSkillMap.Clear();
		m_gradeSkillReverseMap.Clear();
	}

	public int GetMappedSkillId(int originalSkillId, out int gradeSkillId)
	{
		TryGetGradeSkillId(originalSkillId, out gradeSkillId);
		TryGetSkinSkillId(gradeSkillId, out var skinSkillId);
		return skinSkillId;
	}

	public int GetOriginalSkillId(int mappedSkillId)
	{
		int num = mappedSkillId;
		if (m_skinSkillIdReverseMap.TryGetValue(num, out var value))
		{
			num = value;
		}
		if (m_gradeSkillReverseMap.TryGetValue(num, out var value2))
		{
			num = value2;
		}
		return num;
	}

	public SkillProperty()
	{
		skills = new List<Skill>();
		m_baseSkillMapBySlot = new Dictionary<int, Skill>();
		m_skillMapBySlot = new Dictionary<int, Skill>();
		m_noSlotSkillMapBySkillId = new Dictionary<int, Skill>();
		m_skillInTimerState = new Dictionary<int, bool>();
		nextSkillSlot = -1;
		nextSkillDelayedTime = 0;
		lastSkillDestination = MyVector3.zero;
		skillInitData = new SkillInitData();
		skillInitData.skillList = new List<SkillBaseData>();
		skillInitData.passiveSkillList = new List<SkillBaseData>();
		skillInitData.backupSkillList = new List<SkillBaseData>();
		skillInitData.kiBoVersusSkillList = new List<SkillBaseData>();
		skillInitData.popperPartySkillList = new List<SkillBaseData>();
		addSkillDynamicHandler = new EventListHandler<int>();
		knockBackConfig = new TKnockBack();
	}

	public int GetSlotBySkillID(int skillId, bool ignoreMapped = false)
	{
		if (!ignoreMapped)
		{
			skillId = GetMappedSkillId(skillId, out var _);
		}
		foreach (KeyValuePair<int, Skill> item in m_skillMapBySlot)
		{
			if (item.Value.id == skillId)
			{
				return item.Key;
			}
		}
		foreach (KeyValuePair<int, Skill> item2 in m_baseSkillMapBySlot)
		{
			if (item2.Value.id == skillId)
			{
				return item2.Key;
			}
		}
		return 0;
	}

	public void SetSkills(List<Skill> value)
	{
		skills = value;
	}

	public void ResetSkillsCoolDown()
	{
		foreach (Skill skill in skills)
		{
			if (aliveData != null)
			{
				SkillCDManager.CastSkillCD(aliveData, skill.id);
			}
			else
			{
				skill.coolDown.Cast();
			}
		}
		NotifySkillCooldownChanged();
	}

	[BlackList]
	public void SetSkillIsInfiniteCooldown(bool isInfiniteCooldown)
	{
		foreach (Skill skill in skills)
		{
			skill.coolDown.isInfiniteCooldown = isInfiniteCooldown;
		}
	}

	public void ResetSkillCoolDown(int id)
	{
		id = GetMappedSkillId(id, out var _);
		for (int i = 0; i < skills.Count; i++)
		{
			if (skills.get_Item(i).id == id)
			{
				if (aliveData != null)
				{
					SkillCDManager.CastSkillCD(aliveData, id);
				}
				else
				{
					skills.get_Item(i).coolDown.Cast();
				}
				NotifySkillCooldownChanged();
				break;
			}
		}
	}

	public void NotifySkillCooldownChanged()
	{
		SkillCooldownChanged?.Invoke();
	}

	public void RegisterSkillCooldownChangeEvent(Action action)
	{
		SkillCooldownChanged += action;
	}

	public void RemoveSkillCooldownChangeEvent(Action action)
	{
		SkillCooldownChanged -= action;
	}

	public void AddSkillCDPause()
	{
		m_pauseSkillCDCount++;
	}

	public void RemoveSkillCDPause()
	{
		if (m_pauseSkillCDCount > 0)
		{
			m_pauseSkillCDCount--;
		}
	}

	public int GetSkillPriority(int id)
	{
		id = GetMappedSkillId(id, out var _);
		for (int i = 0; i < skills.Count; i++)
		{
			if (skills.get_Item(i).id == id)
			{
				return skills.get_Item(i).priority;
			}
		}
		return 1;
	}

	public Skill GetSkill(int id, bool ignoreMapped = false)
	{
		if (!ignoreMapped)
		{
			id = GetMappedSkillId(id, out var _);
		}
		for (int i = 0; i < skills.Count; i++)
		{
			if (skills.get_Item(i).id == id)
			{
				return skills.get_Item(i);
			}
		}
		return null;
	}

	public Dictionary<int, Skill> GetSkillBaseSlotMap()
	{
		return m_baseSkillMapBySlot;
	}

	public Dictionary<int, Skill> GetSkillSlotMap()
	{
		return m_skillMapBySlot;
	}

	public Skill GetSkillBySlot(int slotType)
	{
		if (m_skillMapBySlot.TryGetValue(slotType, out var value) && value != null)
		{
			return GetSkill(value.id) ?? value;
		}
		if (m_baseSkillMapBySlot.TryGetValue(slotType, out value))
		{
			object obj;
			if (value != null)
			{
				obj = GetSkill(value.id);
				if (obj == null)
				{
					return value;
				}
			}
			else
			{
				obj = null;
			}
			return (Skill)obj;
		}
		return null;
	}

	public bool GetInTimerBySlot(int slotType)
	{
		return m_skillInTimerState.GetValueOrDefault(slotType, defaultValue: false);
	}

	public void SetSkillBySlot(Skill skill, int slotType)
	{
		if (skill != null)
		{
			m_baseSkillMapBySlot.set_Item(slotType, skill);
			m_skillMapBySlot.set_Item(slotType, skill);
		}
	}

	public void SetNoSlotSkill(Skill skill)
	{
		if (skill != null)
		{
			int mappedSkillId = GetMappedSkillId(skill.id, out var _);
			m_noSlotSkillMapBySkillId.set_Item(mappedSkillId, skill);
		}
	}

	public Skill GetNoSlotSkill(int skillId)
	{
		skillId = GetMappedSkillId(skillId, out var _);
		if (m_noSlotSkillMapBySkillId.TryGetValue(skillId, out var value))
		{
			return value;
		}
		return null;
	}

	public void BindSkillSlot(int slot, Skill skill)
	{
		m_skillMapBySlot.set_Item(slot, skill);
	}

	public void UnbindSkillSlot(int slot)
	{
		m_skillMapBySlot.Remove(slot);
	}

	public bool ChangeSkillBySlot(int slot, Skill skill)
	{
		if (skill == null)
		{
			return false;
		}
		m_skillMapBySlot.set_Item(slot, skill);
		return true;
	}

	public void SetInTimerBySlot(int slotType, bool value)
	{
		m_skillInTimerState.set_Item(slotType, value);
	}

	public void SetNextCastSkill(int slot, MyFloat delay = default(MyFloat), MyVector2 dir = default(MyVector2))
	{
		nextSkillSlot = slot;
		nextSkillDelayedTime = delay;
		nextSkillDir = dir;
		NextCastSkillChanged?.Invoke();
	}

	public void DecNextSkillDelayTime(MyFloat value)
	{
		nextSkillDelayedTime -= value;
	}

	public void RemoveSkillMapBySlot(int slot)
	{
		if (m_baseSkillMapBySlot != null)
		{
			m_baseSkillMapBySlot.Remove(slot);
		}
		if (m_skillMapBySlot != null)
		{
			m_skillMapBySlot.Remove(slot);
		}
	}

	public void RemoveSkillMapBySkillId(int skillId)
	{
		skillId = GetMappedSkillId(skillId, out var _);
		if (m_baseSkillMapBySlot != null)
		{
			foreach (KeyValuePair<int, Skill> item in m_baseSkillMapBySlot)
			{
				if (item.Value.id == skillId)
				{
					m_baseSkillMapBySlot.Remove(item.Key);
					break;
				}
			}
		}
		if (m_skillMapBySlot == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Skill> item2 in m_skillMapBySlot)
		{
			if (item2.Value.id == skillId)
			{
				m_skillMapBySlot.Remove(item2.Key);
				break;
			}
		}
	}

	public void AddDynamicSkill(int skillId)
	{
		if (skillId > 0)
		{
			m_dynamicSkillIds.Add(skillId);
		}
	}

	public bool IsDynamicSkill(int skillId)
	{
		return m_dynamicSkillIds.Contains(skillId);
	}

	public void RemoveSkill(int id)
	{
		if (Macro.SKILL_OPT_VALUE)
		{
			id = GetMappedSkillId(id, out var _);
			Skill skill = null;
			for (int i = 0; i < skills.Count; i++)
			{
				if (skills.get_Item(i).id == id)
				{
					skill = skills.get_Item(i);
					skills.RemoveAt(i);
					break;
				}
			}
			if (skill != null)
			{
				m_dynamicSkillIds.Remove(skill.id);
				RemoveFromMap(m_baseSkillMapBySlot, skill);
				RemoveFromMap(m_skillMapBySlot, skill);
				m_noSlotSkillMapBySkillId.Remove(id);
				ClassManager.Free(skill);
			}
			return;
		}
		id = GetMappedSkillId(id, out var _);
		for (int j = 0; j < skills.Count; j++)
		{
			if (skills.get_Item(j).id == id)
			{
				m_dynamicSkillIds.Remove(skills.get_Item(j).id);
				ClassManager.Free(skills.get_Item(j));
				skills.RemoveAt(j);
				break;
			}
		}
	}

	private static void RemoveFromMap(Dictionary<int, Skill> map, Skill target)
	{
		if (map == null)
		{
			return;
		}
		int num = -1;
		foreach (KeyValuePair<int, Skill> item in map)
		{
			if (item.Value == target)
			{
				num = item.Key;
				break;
			}
		}
		if (num != -1)
		{
			map.Remove(num);
		}
	}

	public void CopyKnockBackConfig(TKnockBack _knockBackConfig)
	{
		knockBackConfig.desc = _knockBackConfig.desc;
		knockBackConfig.duration = _knockBackConfig.duration;
		knockBackConfig.knockBackType = _knockBackConfig.knockBackType;
		knockBackConfig.heightCurve.CopyFrom(_knockBackConfig.heightCurve);
		knockBackConfig.distanceCurve.CopyFrom(_knockBackConfig.distanceCurve);
		knockBackConfig.isLimitHeight = _knockBackConfig.isLimitHeight;
		knockBackConfig.limitHeight = _knockBackConfig.limitHeight;
	}

	public Skill GetBaseSkillBySlot(int slotType)
	{
		if (m_baseSkillMapBySlot.TryGetValue(slotType, out var value))
		{
			return value;
		}
		return null;
	}

	public override void OnReset()
	{
		base.OnReset();
		ClearSkill();
		ClearSkinSkillIdMapping();
		ClearGradeSkillIdMapping();
		targetFrame = 0;
		addSkillDynamicHandler.Clear();
		skillInitData.OnReset();
		lastCastNormalAttackId = 0;
		playedEnd = false;
		nextSkillSlot = -1;
		nextSkillDelayedTime = 0;
		nextSkillDir = default;
		NextCastSkillChanged = null;
		SkillCooldownChanged = null;
		translateSpeed = Vector3.zero;
		logicFrameStartPosition = Vector3.zero;
		hasTranslate = false;
		accumulatedVelocity = false;
		lastSkillDestination = MyVector3.zero;
		IndependentGroup = 0;
		m_pauseSkillCDCount = 0;
	}

	public void ClearSkill()
	{
		for (int i = 0; i < skills.Count; i++)
		{
			ClassManager.Free(skills.get_Item(i));
		}
		skills.Clear();
		m_baseSkillMapBySlot.Clear();
		m_skillMapBySlot.Clear();
		m_noSlotSkillMapBySkillId.Clear();
		m_skillInTimerState.Clear();
		m_dynamicSkillIds.Clear();
	}
}
