using System.Collections.Generic;

public class SkillStatus406 : BaseSkillStatus
{
	private int _targetSkillId = 20095;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSkillId = int.Parse(_statusInfo.ParamArr[0]);
		int range = int.Parse(_statusInfo.ParamArr[1]);
		_searchComponent = new SkillSearchUnitAroundPos(range, isManhattan: true);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.Skill || performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID != _targetSkillId)
		{
			return;
		}
		List<int> list = _searchComponent.OnSearch(Target.model.pos);
		if (!list.Contains(Target.model.dynamicId))
		{
			list.Add(Target.model.dynamicId);
		}
		foreach (int item in list)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item, onlyAlive: true);
			if (!(unitCtrl == null) && !Target.model.IsEnemyForce(unitCtrl.model.unitForce) && unitCtrl.model.ArmySpecify == ArmySpecify.Medium && unitCtrl.model.ArmySoldier == ArmySoldier.LandTanks)
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, Target, unitCtrl, _statusInfo.AppendStatus.get_Item(0));
			}
		}
	}
}
