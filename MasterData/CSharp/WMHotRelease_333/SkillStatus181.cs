using System.Collections.Generic;
using UnityEngine;

public class SkillStatus181 : BaseSkillStatus
{
	private SkillSearchUnitAroundPos _searchComponent;

	private int _repairPercent = 15;

	private int _maxSelfBombDuration = 2;

	private int _selfBombDuration;

	private List<int> _selfRecords = new List<int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(119, OnBeforeDeadUnitDestroy, this);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
		_searchComponent = new SkillSearchUnitAroundPos(1, isManhattan: true);
		if (_attacker.skillCtrl.GetActiveSkill(10051) is Skill10051 skill)
		{
			_repairPercent = skill.RepairPercent;
			_maxSelfBombDuration = skill.MaxDuration + 1;
		}
		_selfBombDuration = _maxSelfBombDuration;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 119);
		AddEventListener(performData, 88);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 119);
		RemoveEventListener(performData, 88);
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == Target.model.dynamicId)
		{
			MiniHuangchongAroundRepair(Target, battleUnitDeadEvtParam.PerformData);
		}
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		if (_selfBombDuration != 0)
		{
			BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
			_selfBombDuration--;
			if (_selfBombDuration == 0)
			{
				RawUnitDeadCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, Target.model.dynamicId, DamageType.None, forceDead: true);
			}
		}
	}

	private void MiniHuangchongAroundRepair(BaseUnitCtrl miniHuangchong, PerformData performData)
	{
		List<int> list = _searchComponent.OnSearch(miniHuangchong.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && !miniHuangchong.model.IsEnemyForce(unitCtrl.model) && RepairCheck.CanBeRepairByBuff(unitCtrl.model))
			{
				int value = Mathf.RoundToInt((float)((int)unitCtrl.model.MaxArmor * _repairPercent) * 0.01f);
				RawPassiveRepairCommand.CreateAndExcute(performData, miniHuangchong, unitCtrl, value, onlyArmor: true);
			}
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_selfBombDuration = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_selfBombDuration);
	}
}
