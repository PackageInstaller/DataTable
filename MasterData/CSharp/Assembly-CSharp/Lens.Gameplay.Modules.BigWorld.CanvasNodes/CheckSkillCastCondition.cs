using System.Collections.Generic;
using System.Runtime.InteropServices;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检测技能是否可用", 0)]
[Category("Entity/技能")]
[Icon("InvQuestion", false, "")]
[Color("ddaa42")]
public class CheckSkillCastCondition : ConditionTask
{
	public enum CheckType
	{
		[InspectorName("指定槽位")]
		SpecificSlot,
		[InspectorName("低于指定槽位的所有")]
		SlotLowerThan,
		[InspectorName("自定义列表")]
		CustomList,
		[InspectorName("技能标签")]
		SkillTag
	}

	public enum SkillCastPriority
	{
		[InspectorName("低")]
		Low,
		[InspectorName("中")]
		Middle,
		[InspectorName("高")]
		High
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct SkillPriorityComparer : IComparer<KeyValuePair<int, SkillProperty.Skill>>
	{
		public int Compare(KeyValuePair<int, SkillProperty.Skill> x, KeyValuePair<int, SkillProperty.Skill> y)
		{
			return y.Value.aiCastPriority.CompareTo(x.Value.aiCastPriority);
		}
	}

	[BlackboardOnly]
	[Name("目标", 0)]
	public BBParameter<EntityWrap> target;

	[Name("检测来源", 0)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> source;

	[Name("检测类型", 0)]
	public CheckType checkType;

	[Name("技能标签", 0)]
	[ShowIf("checkType", 3, false)]
	public EResponseSkillEventId responseSkill;

	[ShowIf("checkType", 0, false)]
	[Name("技能槽位", 0)]
	public BBParameter<int> slot;

	[ShowIf("checkType", 1, false)]
	public int maxSlot = 100;

	[ShowIf("checkType", 2, false)]
	public List<int> list;

	[RequiredField]
	[BlackboardOnly]
	[Name("检测结果(槽位)", 0)]
	public BBParameter<int> skillCheckResult;

	[Name("忽略检查条件", 0)]
	public EAIErrorCode IgnoreCheckMask;

	[Name("判断普攻打断", 0)]
	public bool isNormalAttackInterruptCheck;

	[Name("是否获取背后范围", 0)]
	public bool isAngleBehind;

	[ShowIf("isAngleBehind", 1, false)]
	public List<int> behindList;

	[Name("技能动画资源是否加载完成", 0)]
	public bool isCheckSkillAnimationClip;

	[Name("技能释放优先级", 0)]
	public SkillCastPriority skillCastPriority;

	private Dictionary<int, EAIErrorCode> errorCodes;

	private float dis;

	private int lastHitDisTargetEntityId;

	private bool lastHitDisCheck;

	private float lastAbsDis;

	private float angle;

	private List<KeyValuePair<int, SkillProperty.Skill>> skills;

	private List<KeyValuePair<int, SkillProperty.Skill>> _reusableSortedList;

	private EntityHandle m_checkSource;

	private SkillPriorityComparer _comparer;

	protected override string info => "技能可用";

	protected override string OnInit()
	{
		if (skills == null)
		{
			skills = new List<KeyValuePair<int, SkillProperty.Skill>>();
		}
		if (_reusableSortedList == null)
		{
			_reusableSortedList = new List<KeyValuePair<int, SkillProperty.Skill>>();
		}
		lastHitDisCheck = false;
		lastHitDisTargetEntityId = 0;
		lastAbsDis = 0f;
		return base.OnInit();
	}

	private void GetSortedList(Dictionary<int, SkillProperty.Skill> map)
	{
		if (m_checkSource.entity.data.entityType != EEntityType.Monster || _reusableSortedList.Count != map.Count)
		{
			_reusableSortedList.Clear();
			_reusableSortedList.AddRange(map);
			if (_reusableSortedList.Count > 1)
			{
				_reusableSortedList.Sort(_comparer);
			}
		}
	}

	protected override bool OnCheck()
	{
		if (source == null || source.isNoneOrNull || source.value.entity == null)
		{
			m_checkSource = entity;
		}
		else
		{
			_ = EntityManager.GetAliveEntity(source.value.entity.GetEntity<AliveEntity>().data.entityId)?.entity;
			m_checkSource = source.value.entity ?? entity;
		}
		errorCodes?.Clear();
		skills.Clear();
		int num = -1;
		Dictionary<int, SkillProperty.Skill> dictionary = m_checkSource.GetEntity<AliveEntity>()?.data.skillProperty.GetSkillSlotMap();
		if (dictionary == null)
		{
			return false;
		}
		int num2 = -1;
		float num3 = 0f;
		switch (checkType)
		{
		case CheckType.SpecificSlot:
			if (CheckSkill(slot.value) == EAIErrorCode.NONE)
			{
				num = slot.value;
			}
			break;
		case CheckType.SlotLowerThan:
			GetSortedList(dictionary);
			foreach (KeyValuePair<int, SkillProperty.Skill> reusableSorted in _reusableSortedList)
			{
				if (reusableSorted.Key <= maxSlot && reusableSorted.Key != 0 && reusableSorted.Value.aiCastPriority >= num2 && CheckSkill(reusableSorted.Key) == EAIErrorCode.NONE)
				{
					num2 = reusableSorted.Value.aiCastPriority;
					skills.Add(reusableSorted);
					num3 += reusableSorted.Value.aiCastWeight;
				}
			}
			if (skills.Count == 1)
			{
				num = skills.get_Item(0).Key;
			}
			else
			{
				if (skills.Count <= 1)
				{
					break;
				}
				MyFloat myFloat3 = RandomUtility.Range(MyFloat.Zero, num3);
				foreach (KeyValuePair<int, SkillProperty.Skill> skill in skills)
				{
					myFloat3 -= skill.Value.aiCastWeight;
					if (myFloat3 <= 0)
					{
						num = skill.Key;
						break;
					}
				}
			}
			break;
		case CheckType.CustomList:
			GetSortedList(dictionary);
			foreach (KeyValuePair<int, SkillProperty.Skill> reusableSorted2 in _reusableSortedList)
			{
				if (list.Contains(reusableSorted2.Key) && reusableSorted2.Value.aiCastPriority >= num2 && CheckSkill(reusableSorted2.Key) == EAIErrorCode.NONE)
				{
					num2 = reusableSorted2.Value.aiCastPriority;
					skills.Add(reusableSorted2);
					num3 += reusableSorted2.Value.aiCastWeight;
				}
			}
			if (skills.Count == 1)
			{
				num = skills.get_Item(0).Key;
			}
			else
			{
				if (skills.Count <= 1)
				{
					break;
				}
				MyFloat myFloat2 = RandomUtility.Range(MyFloat.Zero, num3);
				foreach (KeyValuePair<int, SkillProperty.Skill> skill2 in skills)
				{
					myFloat2 -= skill2.Value.aiCastWeight;
					if (myFloat2 <= 0)
					{
						num = skill2.Key;
						break;
					}
				}
			}
			break;
		case CheckType.SkillTag:
			GetSortedList(dictionary);
			foreach (KeyValuePair<int, SkillProperty.Skill> reusableSorted3 in _reusableSortedList)
			{
				if (reusableSorted3.Value.aiCastPriority >= num2 && reusableSorted3.Value.config.GetPetSkillLogicTag() != null && reusableSorted3.Value.config.GetPetSkillLogicTag().ContainsKey((int)responseSkill) && CheckSkill(reusableSorted3.Key) == EAIErrorCode.NONE)
				{
					num2 = reusableSorted3.Value.aiCastPriority;
					skills.Add(reusableSorted3);
					num3 += reusableSorted3.Value.aiCastWeight;
				}
			}
			if (skills.Count == 1)
			{
				num = skills.get_Item(0).Key;
			}
			else
			{
				if (skills.Count <= 1)
				{
					break;
				}
				MyFloat myFloat = RandomUtility.Range(MyFloat.Zero, num3);
				foreach (KeyValuePair<int, SkillProperty.Skill> skill3 in skills)
				{
					myFloat -= skill3.Value.aiCastWeight;
					if (myFloat <= 0)
					{
						num = skill3.Key;
						break;
					}
				}
			}
			break;
		}
		bool flag = true;
		if ((IgnoreCheckMask & EAIErrorCode.CASTING_SKILL) != 0)
		{
			isNormalAttackInterruptCheck = false;
		}
		if (isNormalAttackInterruptCheck && m_checkSource.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId > 0)
		{
			flag = m_checkSource.GetEntity<AliveEntity>().data.skillSyncInfo.IsNormalAttackInterrupt;
		}
		if ((num > 0) & flag)
		{
			skillCheckResult.value = num;
			return true;
		}
		return false;
	}

	internal override string GetWarningOrError()
	{
		return base.GetWarningOrError();
	}

	private EAIErrorCode CheckSkill(int _slot)
	{
		SkillProperty.Skill skillBySlot = m_checkSource.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(_slot);
		return IsAICanCastSkill(m_checkSource, skillBySlot, target.value.entity, IgnoreCheckMask);
	}

	private EAIErrorCode IsAICanCastSkill(EntityHandle entity, SkillProperty.Skill skill, EntityHandle target, EAIErrorCode ignoreMask = EAIErrorCode.NONE)
	{
		if (skill == null && (ignoreMask & EAIErrorCode.SKILL_NOT_EXIST) == 0)
		{
			return EAIErrorCode.SKILL_NOT_EXIST;
		}
		if (!skill.coolDown.Ready() && (ignoreMask & EAIErrorCode.SKILL_IN_CD) == 0)
		{
			return EAIErrorCode.SKILL_IN_CD;
		}
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId > 0 && (ignoreMask & EAIErrorCode.CASTING_SKILL) == 0 && !entity.GetEntity<AliveEntity>().data.skillSyncInfo.IsNormalAttackInterrupt)
		{
			return EAIErrorCode.CASTING_SKILL;
		}
		if (!entity.GetEntity<AliveEntity>().data.controlProperty.canSkill && (ignoreMask & EAIErrorCode.CONTROLLED_CANT_CAST_SKILL) == 0)
		{
			return EAIErrorCode.CONTROLLED_CANT_CAST_SKILL;
		}
		if (entity.GetEntity<AliveEntity>().data.campType == ECampType.Monster || entity.GetEntity<AliveEntity>().data.campType == ECampType.Red || entity.GetEntity<AliveEntity>().data.campType == ECampType.Blue)
		{
			if (!IsSkillInGlobalCoolDown(entity, skill) && (ignoreMask & EAIErrorCode.SKILL_IN_GLOBAL_COOLDOWN) == 0)
			{
				return EAIErrorCode.SKILL_IN_GLOBAL_COOLDOWN;
			}
			if (AttackTokenManager.GetTokenValue((ETokenType)skill.config.aiTokenType) <= 0 && skill.config.aiToken > 0 && (ignoreMask & EAIErrorCode.SKILL_TOKEN_NOT_ENOUGH) == 0)
			{
				return EAIErrorCode.SKILL_TOKEN_NOT_ENOUGH;
			}
		}
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet && !IsSkillInGlobalCoolDown(entity, skill) && (ignoreMask & EAIErrorCode.SKILL_IN_GLOBAL_COOLDOWN) == 0)
		{
			return EAIErrorCode.SKILL_IN_GLOBAL_COOLDOWN;
		}
		int targetType = skill.config.targetType;
		if (targetType == 1 || targetType == 2)
		{
			if (target == null || target.GetEntity<AliveEntity>().IsDataNull())
			{
				if ((ignoreMask & EAIErrorCode.NO_AI_TARGET) == 0)
				{
					return EAIErrorCode.NO_AI_TARGET;
				}
			}
			else
			{
				Vector3 to = target.GetEntity<AliveEntity>().data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position;
				Vector3 forward = entity.GetEntity<AliveEntity>().data.transform.forward;
				float num = 0f;
				if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
				{
					num = Mathf.Abs(target.GetEntity<AliveEntity>().data.transform.position.y - entity.GetEntity<AliveEntity>().data.transform.position.y);
				}
				angle = Vector3.SignedAngle(forward, to, Vector3.up);
				bool flag = false;
				if (isAngleBehind && behindList != null && behindList.Count > 0)
				{
					foreach (int behind in behindList)
					{
						if (entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(behind) == skill)
						{
							if (((angle < 0f && angle > skill.config.attackCheckAngleL) || (angle > 0f && angle < skill.config.attackCheckAngleR)) && (ignoreMask & EAIErrorCode.OUT_OF_SKILL_CAST_RANGE) == 0)
							{
								return EAIErrorCode.OUT_OF_SKILL_CAST_RANGE;
							}
							flag = true;
							break;
						}
					}
				}
				if (!flag && (angle < skill.config.attackCheckAngleL || angle > skill.config.attackCheckAngleR) && (ignoreMask & EAIErrorCode.OUT_OF_SKILL_CAST_RANGE) == 0)
				{
					return EAIErrorCode.OUT_OF_SKILL_CAST_RANGE;
				}
				float attackCheckMaxDirection = skill.config.attackCheckMaxDirection;
				float attackCheckMinDirection = skill.config.attackCheckMinDirection;
				bool flag2 = false;
				float num2 = Vector3.SqrMagnitude(target.GetEntity<AliveEntity>().transform.position - entity.entity.transform.position);
				int entityId = target.GetEntity<AliveEntity>().data.entityId;
				if (!lastHitDisCheck || entityId != lastHitDisTargetEntityId || ((!(dis > attackCheckMaxDirection) && !(dis < attackCheckMinDirection)) ? (Mathf.Abs(num2 - lastAbsDis) > 0.04f) : ((!(dis > attackCheckMaxDirection)) ? (Mathf.Abs(num2 - lastAbsDis) >= Mathf.Abs(Mathf.Sqrt(dis) - Mathf.Sqrt(attackCheckMinDirection))) : (Mathf.Abs(num2 - lastAbsDis) >= Mathf.Abs(Mathf.Sqrt(dis) - Mathf.Sqrt(attackCheckMaxDirection))))))
				{
					lastAbsDis = num2;
					lastHitDisCheck = true;
					lastHitDisTargetEntityId = entityId;
					dis = entity.HitDistanceWith(target);
				}
				if ((dis > attackCheckMaxDirection || dis < attackCheckMinDirection || num > 1.2f) && (ignoreMask & EAIErrorCode.OUT_OF_SKILL_CAST_RANGE) == 0)
				{
					return EAIErrorCode.OUT_OF_SKILL_CAST_RANGE;
				}
			}
		}
		if (!skill.CanReleaseSkill(entity.GetEntity<AliveEntity>().data) && (ignoreMask & EAIErrorCode.SKILL_CONDITION_NOT_MATCH) == 0)
		{
			return EAIErrorCode.SKILL_CONDITION_NOT_MATCH;
		}
		if (isCheckSkillAnimationClip && (ignoreMask & EAIErrorCode.SKILL_ANIMATION_CLIP_UNLOADED) == 0 && !SkillUtility.CheckSkillAnimationClipLoaded(entity, skill.id))
		{
			return EAIErrorCode.SKILL_ANIMATION_CLIP_UNLOADED;
		}
		return EAIErrorCode.NONE;
	}

	private bool IsSkillInGlobalCoolDown(EntityHandle entity, SkillProperty.Skill skill)
	{
		return !SkillCDManager.IsSkillBlockedByGroupCD(entity, skill);
	}
}
