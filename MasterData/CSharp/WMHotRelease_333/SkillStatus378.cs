using System.Collections.Generic;

public class SkillStatus378 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(116, OnGridEffectTrigger, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 116);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 116);
	}

	public void OnGridEffectTrigger(int id, IParam param)
	{
		GridEffectTriggerParam gridEffectTriggerParam = param as GridEffectTriggerParam;
		BaseUnitCtrl unit = gridEffectTriggerParam.unit;
		if (GridTarget.IsOccupyByUnit(unit) && UnitForcesManager.Inst.IsPlayerCorps(unit.model.unitForcesData))
		{
			RawRemoveBuffCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, null, GridTarget, StatusId);
			if (GridTarget.block != null)
			{
				RawUnitDeadCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
			}
			RefreshActionData.Refresh(gridEffectTriggerParam.PerformData, isEnemy: false);
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(unit.model.unitForce);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				RawPassiveRepairCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, unit, allAliveUnitByType.get_Item(i), allAliveUnitByType.get_Item(i).model.MaxArmor, onlyArmor: true);
			}
		}
	}
}
