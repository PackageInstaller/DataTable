using System.Collections.Generic;

public class RepairVehicleAI : BaseAI
{
	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AITeleportState, typeof(RepairVehicleTeleportState));
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AIVirtualMoveState);
		AIAddState(AIState.AIReadyAttackState, typeof(RepairVehicleReadyAttackState));
	}

	public override void ShowSelectGrid()
	{
		_unit.ShowRepairSelectGrids();
	}

	public override void FindVirtualTargets()
	{
		UnitSignCtrl.inst.ResetCanBeAttakedRightNowState();
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchVirtualRepairTargets(_unit.model);
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
		{
			item.Value.MarkCanBeAttackRightNow(_unit, item.Key);
		}
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
	}
}
