using System;
using System.Collections.Generic;

public class Skill45191 : PassiveSkillCtrl
{
	private int _addCount = 2;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addCount = int.Parse(skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.AttackBack)
		{
			return;
		}
		AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
		if (attackCheckParam.Attacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		if (attackCheckParam.AttackBackTargets.Count != 0)
		{
			List<BaseUnitCtrl> randomIndexes = GetRandomIndexes(attackCheckParam.AttackBackTargets, _addCount);
			DamageCheck.GetDamageDataForTargets(performCheckParam.PerformData, _unit, randomIndexes, DamageType.AttackBackDamage, 100);
			return;
		}
		BaseUnitCtrl target = attackCheckParam.Target;
		if (!target.model.IsDead && (int)target.model.Hp > 0)
		{
			RawAttackCommand.CreateAndExcute(performCheckParam.PerformData, _unit, target, 100, DamageType.AttackBackDamage, string.Empty, needCheckTargetDead: true);
		}
	}

	public List<BaseUnitCtrl> GetRandomIndexes(List<BaseUnitCtrl> inputList, int count)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>(inputList.Count);
		for (int i = 0; i < inputList.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = inputList.get_Item(i);
			if (!baseUnitCtrl.model.IsDead && (int)baseUnitCtrl.model.Hp > 0)
			{
				list.Add(baseUnitCtrl);
			}
		}
		if (count > list.Count)
		{
			return list;
		}
		Random random = new Random();
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>(count);
		for (int j = 0; j < count; j++)
		{
			int index = random.Next(list.Count);
			list2.Add(list.get_Item(index));
			list.RemoveAt(index);
		}
		return list2;
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
