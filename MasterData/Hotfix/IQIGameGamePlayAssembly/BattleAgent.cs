using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

public class BattleAgent : BaseEntityAgent
{
	private Unit mUnit;

	private Dictionary<int, int> mSkillPriority = new Dictionary<int, int>();

	private Unit unit => mUnit ?? (mUnit = (subject as AIComponent)?.unit);

	public Dictionary<int, int> skillPriority => mSkillPriority;

	public int CountUnit(float area, ETargetRelation centerRelation, ETargetRelation targetRelation)
	{
		LFloat area2 = area.ToLFloat();
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(area2, centerRelation, targetRelation, list);
		int count = list.Count;
		ListPool<Unit>.Put(list);
		return count;
	}

	public int CountWeak(float area, ETargetRelation centerRelation, ETargetRelation targetRelation)
	{
		LFloat area2 = area.ToLFloat();
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(area2, centerRelation, targetRelation, list, (Unit rUnit) => rUnit.weaknessType != EDamageType.None && rUnit.weaknessPoint <= 0);
		int count = list.Count;
		ListPool<Unit>.Put(list);
		return count;
	}

	public int CountWeakType(float area, ETargetRelation centerRelation, ETargetRelation targetRelation, EDamageType weakType)
	{
		LFloat area2 = area.ToLFloat();
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(area2, centerRelation, targetRelation, list, (Unit rUnit) => (rUnit.weaknessType & weakType) > EDamageType.None);
		int count = list.Count;
		ListPool<Unit>.Put(list);
		return count;
	}

	public int CountHPBelow(float area, ETargetRelation centerRelation, ETargetRelation targetRelation, float rate)
	{
		LFloat area2 = area.ToLFloat();
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(area2, centerRelation, targetRelation, list, (Unit rUnit) =>
		{
			AttributeComponent component = rUnit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			return (float)(long)(component.Get(EAttributeType.Hp) / Math.Max(1, component.Get(EAttributeType.MaxHp))) <= rate;
		});
		int count = list.Count;
		ListPool<Unit>.Put(list);
		return count;
	}

	public int CountHPAbove(float area, ETargetRelation centerRelation, ETargetRelation targetRelation, float rate)
	{
		LFloat area2 = area.ToLFloat();
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(area2, centerRelation, targetRelation, list, (Unit rUnit) =>
		{
			AttributeComponent component = rUnit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			return (float)(long)(component.Get(EAttributeType.Hp) / Math.Max(1, component.Get(EAttributeType.MaxHp))) >= rate;
		});
		int count = list.Count;
		ListPool<Unit>.Put(list);
		return count;
	}

	public void AddPriority(int skillID, int priority)
	{
		if (!mSkillPriority.ContainsKey(skillID))
		{
			mSkillPriority.set_Item(skillID, 0);
		}
		mSkillPriority.get_Item(skillID) += priority;
	}

	public int CountBuffUnit(float area, ETargetRelation centerRelation, ETargetRelation targetRelation, int buffID)
	{
		LFloat area2 = area.ToLFloat();
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(area2, centerRelation, targetRelation, list, (Unit rUnit) =>
		{
			BuffComponent component = rUnit.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
			return component != null && component.buffList.FindIndex((BuffHandler x) => x.buffID == buffID) != -1;
		});
		int count = list.Count;
		ListPool<Unit>.Put(list);
		return count;
	}

	public float GetSP(EBattleTarget target, ETargetRelation relation)
	{
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(0, ETargetRelation.Self, relation, list);
		Unit targetByTargetType = GetTargetByTargetType(list, target);
		LFloat lFloat = LFloat.zero;
		if (targetByTargetType != null)
		{
			lFloat = targetByTargetType.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Get(EAttributeType.SP);
		}
		ListPool<Unit>.Put(list);
		return lFloat.ToFloat();
	}

	public float GetDistance(EBattleTarget target, ETargetRelation relation)
	{
		List<Unit> list = ListPool<Unit>.Get();
		GetTargetList(0, ETargetRelation.Self, relation, list);
		Unit targetByTargetType = GetTargetByTargetType(list, target);
		LFloat lFloat = LFloat.zero;
		if (targetByTargetType != null)
		{
			lFloat = (targetByTargetType.pos - unit.pos).magnitude;
		}
		ListPool<Unit>.Put(list);
		return lFloat.ToFloat();
	}

	public void Clear()
	{
		mSkillPriority.Clear();
	}

	private void GetTargetList(LFloat area, ETargetRelation centerRelation, ETargetRelation targetRelation, List<Unit> targetList, Predicate<Unit> condition = null)
	{
		List<IUnit> list = ListPool<IUnit>.Get();
		List<Unit> list2 = ListPool<Unit>.Get();
		List<IUnit> list3 = ListPool<IUnit>.Get();
		if (centerRelation == ETargetRelation.None)
		{
			centerRelation = ETargetRelation.Self;
		}
		TargetSelectUtil.GetAllTargetsByRelation(this.unit, targetRelation, list);
		int num = 0;
		TargetSelectUtil.GetAllTargetsByRelation(this.unit, centerRelation, list3);
		LFloat lFloat = area * area;
		for (int i = 0; i < list3.Count; i++)
		{
			LVector2 pos = list3.get_Item(i).pos;
			list2.Clear();
			for (int j = 0; j < list.Count; j++)
			{
				Unit unit = (Unit)list.get_Item(j);
				if ((area <= 0 || (unit.pos - pos).sqrMagnitude <= lFloat) && (condition == null || condition(unit)))
				{
					list2.Add(unit);
				}
			}
			if (num < list2.Count)
			{
				targetList.Clear();
				targetList.AddRange(list2);
				num = list2.Count;
			}
		}
		ListPool<IUnit>.Put(list);
		ListPool<Unit>.Put(list2);
		ListPool<IUnit>.Put(list3);
	}

	private Unit GetTargetByTargetType(List<Unit> unitList, EBattleTarget targetType)
	{
		LFloat lFloat = -LFloat.one;
		Unit result = null;
		switch (targetType)
		{
		case EBattleTarget.Self:
			return unit;
		case EBattleTarget.MaxAtk:
		{
			for (int j = 0; j < unitList.Count; j++)
			{
				if (!unitList.get_Item(j).IsDead())
				{
					LFloat lFloat3 = unitList.get_Item(j).GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Get(EAttributeType.Atk);
					if (lFloat < 0 || lFloat < lFloat3)
					{
						lFloat = lFloat3;
						result = unitList.get_Item(j);
					}
				}
			}
			break;
		}
		case EBattleTarget.MinHp:
		{
			for (int k = 0; k < unitList.Count; k++)
			{
				if (!unitList.get_Item(k).IsDead())
				{
					LFloat lFloat4 = unitList.get_Item(k).GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Get(EAttributeType.Hp);
					if (lFloat < 0 || lFloat > lFloat4)
					{
						lFloat = lFloat4;
						result = unitList.get_Item(k);
					}
				}
			}
			break;
		}
		case EBattleTarget.MinHpRate:
		{
			for (int i = 0; i < unitList.Count; i++)
			{
				if (!unitList.get_Item(i).IsDead())
				{
					AttributeComponent component = unitList.get_Item(i).GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
					LFloat lFloat2 = component.Get(EAttributeType.Hp) / Math.Max(1, component.Get(EAttributeType.MaxHp));
					if (lFloat < 0 || lFloat > lFloat2)
					{
						lFloat = lFloat2;
						result = unitList.get_Item(i);
					}
				}
			}
			break;
		}
		default:
			LogGame.LogWarning($"行为树为找到期待的目标[{targetType}], 备选列表数量:[{unitList.Count}]");
			return null;
		}
		return result;
	}
}
