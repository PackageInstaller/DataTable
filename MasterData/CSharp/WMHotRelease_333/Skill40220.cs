using System.Collections.Generic;
using UnityEngine;

public class Skill40220 : PassiveSkillCtrl
{
	private int _chargeSkillId = 10155;

	private int _chargePower = 2;

	private int _repairArmorPercent = 20;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_chargeSkillId = int.Parse(skill.skBase.SkillParameter[0]);
		_chargePower = int.Parse(skill.skBase.SkillParameter[1]);
		_repairArmorPercent = int.Parse(skill.skBase.SkillParameter[2]);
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
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		foreach (BaseUnitCtrl item in skillTargets)
		{
			int value = Mathf.FloorToInt((float)((int)item.model.MaxArmor * _repairArmorPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, item, value, onlyArmor: true);
			List<BaseSkillStatus> canDisperseStatus = item.BuffContainer.GetCanDisperseStatus(isPositive: false);
			if (canDisperseStatus.Count != 0)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleUnitActEndAddBuff.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
				RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, item, null, canDisperseStatus.get_Item(randomInt).StatusId);
			}
		}
		if (battleUnitActEndAddBuff.Type != PerformProcessType.Idle && battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.skBase.SkillType == SkillType.Attack || skillCheckParam.SkillInfo.ID == 20101)
			{
				return;
			}
		}
		if (MapCtrl.inst.mapData.battleMode != BattleMode.AdvancedWars)
		{
			if (!(_unit.UnitAI is ISPGMode iSPGMode) || (battleUnitActEndAddBuff.Type == PerformProcessType.Idle && iSPGMode.GetSPGMode() != SelfPropelledArtilleryMode.SetUp))
			{
				return;
			}
		}
		else if (_unit.view.animCtrl.GetCurAnimCtrollerType() != AnimCtrollerType.SFG_Attack)
		{
			return;
		}
		ChargePowerData.RawChargePower(battleUnitActEndAddBuff.PerformData, _unit, _chargeSkillId, _chargePower);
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
