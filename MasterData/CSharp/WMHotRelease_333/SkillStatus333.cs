using System.Collections.Generic;

public class SkillStatus333 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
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
		if (Target.model.dynamicId == battleUnitDeadEvtParam.victimDynamicId)
		{
			Mini88PaoAroundGridAddBuff(battleUnitDeadEvtParam.PerformData);
		}
	}

	private void Mini88PaoAroundGridAddBuff(PerformData performData)
	{
		SkillSearchUnitAroundPos skillSearchUnitAroundPos = new SkillSearchUnitAroundPos(1, isManhattan: true);
		List<MapGridItemCtrl> list = skillSearchUnitAroundPos.OnSearchGrid(Target.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(performData, Target, list.get_Item(i), statusInfo.AppendStatus.get_Item(0));
		}
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(Target.model.pos);
		RawAddBuffCommand.CreateAndExcute(performData, Target, byPos, statusInfo.AppendStatus.get_Item(0));
	}
}
