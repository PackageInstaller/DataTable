using UnityEngine;

public class UnitLeaveGridTrigger : BaseTrigger
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		InitEventListenerInfo(22, OnUnitLeave, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 22);
		return PerformData.NextPerform[0];
	}

	private void OnUnitLeave(int id, IParam param)
	{
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
		if (_grid == null)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("UnitLeaveGridTrigger暂时只支持给格子用，如需要给单位，提给程序添加");
			}
		}
		else if (!(battleUnitLeaveEvtParam.leavePos != _grid.gridPos) && _skillDriver != null)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitLeaveEvtParam.dynamicId);
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Target = unitCtrl;
			_skillDriver.DriverExcute(battleUnitLeaveEvtParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 22);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
