using System.Collections.Generic;
using UnityEngine;

public class Skill45153 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private SkillFlag _hasTriggerFlag;

	private SkillFlag _nextTriggerFlag;

	private int _cardId = 10087;

	private int _count = 2;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_hasTriggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_nextTriggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasTriggerFlag.SetFlag(flag: false);
		_nextTriggerFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType) || onAfterDamageEventParam.target.model.dynamicId != _dynamicId)
		{
			return;
		}
		if (_nextTriggerFlag.GetFlag())
		{
			_nextTriggerFlag.RawSetFlag(onAfterDamageEventParam.PerformData, value: false);
			_hasTriggerFlag.RawSetFlag(onAfterDamageEventParam.PerformData, value: false);
		}
		else
		{
			if (_hasTriggerFlag.GetFlag())
			{
				return;
			}
			List<MapGridItemCtrl> skillGridTargets = SkillTargetsHelper.GetSkillGridTargets(_unit.model, _unit.model.pos, _skill.skBase);
			if (skillGridTargets.Count == 0)
			{
				return;
			}
			if (skillGridTargets.Count <= _count)
			{
				for (int i = 0; i < skillGridTargets.Count; i++)
				{
					RawSummonCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, skillGridTargets.get_Item(i).gridPos, _skill.ID, _cardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
				}
			}
			else
			{
				for (int j = 0; j < _count; j++)
				{
					int index = Random.Range(0, skillGridTargets.Count);
					RawSummonCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, skillGridTargets.get_Item(index).gridPos, _skill.ID, _cardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
					skillGridTargets.RemoveAt(index);
				}
			}
			_hasTriggerFlag.RawSetFlag(onAfterDamageEventParam.PerformData, value: true);
		}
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
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_hasTriggerFlag.Clear();
		_nextTriggerFlag.Clear();
	}

	public void SetTrigger(bool value)
	{
		if (_hasTriggerFlag.GetFlag())
		{
			_nextTriggerFlag.SetFlag(value);
		}
	}
}
