using System.Collections.Generic;

public class Skill45071 : PassiveSkillCtrl
{
	private int _triggerHpPercent = 50;

	private SkillFlag _hasTriggerFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_triggerHpPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		_hasTriggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasTriggerFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 50);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		if (!_hasTriggerFlag.GetFlag())
		{
			UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
			if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && !((float)unitHpAndArmorChangeEvtParam.OldHp / (float)(int)_unit.model.MaxHp * 100f <= (float)_triggerHpPercent) && !((float)unitHpAndArmorChangeEvtParam.NewHp / (float)(int)_unit.model.MaxHp * 100f > (float)_triggerHpPercent))
			{
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				_hasTriggerFlag.RawSetFlag(unitHpAndArmorChangeEvtParam.PerformData, value: true);
			}
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		if (!_unit.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			return;
		}
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		AttackCheckParam attackCheckParam = null;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			list.Add(attackCheckParam.Target);
		}
		SkillCheckParam skillCheckParam = null;
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets != null)
			{
				list.AddRange(skillCheckParam.SkillTargets);
			}
		}
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			ActiveSkillCtrl activeSkill = performCheckParam.ProcessAttacker.skillCtrl.GetActiveSkill(skillCheckParam.SkillInfo.ID);
			if (activeSkill == null || (activeSkill != null && activeSkill.SkillInfo.skBase.SkillType != SkillType.Attack))
			{
				return;
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (_dynamicId == list.get_Item(i).model.dynamicId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			RawReduceBuffLayerCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _skill.skBase.BuffData.get_Item(0).Id, 1);
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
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
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_hasTriggerFlag.Clear();
	}
}
