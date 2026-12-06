using System.Collections.Generic;

public class SkillStatus411 : BaseSkillStatus
{
	private SkillSearchUnitAroundPos _searchComponent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int range = int.Parse(_statusInfo.ParamArr[0]);
		_searchComponent = new SkillSearchUnitAroundPos(range, isManhattan: true);
		InitEventListenerInfo(119, OnBeforeDeadUnitDestroy, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 119);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 119);
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId != Target.model.dynamicId || battleUnitDeadEvtParam.damageType != DamageType.Warning)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		List<BaseUnitModel> list = _searchComponent.OnSearchUnitModel(unitCtrl.model.pos);
		foreach (BaseUnitModel item in list)
		{
			if (!item.IsDead && Target.model.IsEnemyForce(item.unitForce) && item.ArmyTypes.Contains(ArmyType.Land))
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, Target, UnitManager.Inst.GetUnitCtrl(item.dynamicId), _statusInfo.AppendStatus.get_Item(0));
			}
		}
	}
}
