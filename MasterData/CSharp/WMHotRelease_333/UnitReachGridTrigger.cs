using UnityEngine;

public class UnitReachGridTrigger : BaseTrigger
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 3);
		return PerformData.NextPerform[0];
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!battleReachGridEvtParam.isChangePos)
		{
			return;
		}
		if (_grid == null)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("UnitReachGridTrigger暂时只支持给格子用，如需要给单位，提给程序添加");
			}
		}
		else if (!(battleReachGridEvtParam.toPos != _grid.gridPos) && _skillDriver != null)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Target = unitCtrl;
			_skillDriver.DriverExcute(battleReachGridEvtParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 3);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
