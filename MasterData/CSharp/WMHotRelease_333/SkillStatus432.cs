public class SkillStatus432 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(8, OnRoleEnter, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 8);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 8);
	}

	public void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if (battleRoleEnterEvtParam.CasterDynamicId == Target.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, Target, UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId), _statusInfo.AppendStatus.get_Item(0));
		}
	}
}
