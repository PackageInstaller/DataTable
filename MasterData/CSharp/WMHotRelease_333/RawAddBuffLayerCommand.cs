using UnityEngine;

public class RawAddBuffLayerCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _unit;

	private MapGridItemCtrl _gridTarget;

	private int _statusId;

	private int _addLayer;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl grid, int statusId, int addLayer)
	{
		RawAddBuffLayerCommand battleData = BattleDataPool.Inst.GetBattleData<RawAddBuffLayerCommand>();
		battleData.Init(attacker, target, grid, statusId, addLayer);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl grid, int statusID, int addLayer)
	{
		_attacker = attacker;
		_unit = target;
		_gridTarget = grid;
		_statusId = statusID;
		_addLayer = addLayer;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_statusId = 0;
		_addLayer = 0;
	}

	public override void PreExcute(PerformData performData)
	{
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			Debug.LogError(_unit.model.NumberBasic + "没有指定的buff");
			return;
		}
		AddBuffLayerData battleData = BattleDataPool.Inst.GetBattleData<AddBuffLayerData>();
		battleData.Unit = _unit;
		battleData.StatusId = _statusId;
		battleData.AddLayer = _addLayer;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		OnStatusAddParam onStatusAddParam = new OnStatusAddParam();
		onStatusAddParam.Attacker = _attacker;
		onStatusAddParam.Target = _unit;
		onStatusAddParam.GridTarget = _gridTarget;
		onStatusAddParam.StatusId = _statusId;
		onStatusAddParam.IsAddLayer = true;
		onStatusAddParam.PerformData = performData;
		if (_gridTarget != null)
		{
			BattleEventSystem.Inst.DispatchEvent(130, onStatusAddParam);
		}
		else
		{
			BattleEventSystem.Inst.DispatchEvent(67, onStatusAddParam);
		}
	}
}
