using System.Collections.Generic;
using UnityEngine;

public class Skill40180Buff : PassiveSkillCtrl
{
	private int _percent;

	private int _addPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId || !(_unit.UnitAI is ISPGMode iSPGMode))
		{
			return;
		}
		if (iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
			{
				SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
				if (skillCheckParam.SkillInfo.ID == 20100)
				{
					AddBuffAndRepair(battleUnitActEndAddBuff.PerformData);
				}
			}
		}
		else if (battleUnitActEndAddBuff.Type == PerformProcessType.Idle)
		{
			AddBuffAndRepair(battleUnitActEndAddBuff.PerformData);
		}
	}

	private void AddBuffAndRepair(PerformData performData)
	{
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		for (int i = 0; i < skillTargets.Count; i++)
		{
			int num = ((skillTargets.get_Item(i).model.DefenceArea != DefenceArea.XiBoLiYa) ? _percent : (_percent + _addPercent));
			int value = Mathf.RoundToInt((float)((int)_unit.model.WeaponForce * num) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(performData, _unit, skillTargets.get_Item(i), value, onlyArmor: false);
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
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
