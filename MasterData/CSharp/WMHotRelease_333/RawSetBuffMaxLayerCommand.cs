using UnityEngine;

public class RawSetBuffMaxLayerCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _unit;

	private int _statusId;

	private int _maxLayer;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int statusId, int maxLayer)
	{
		RawSetBuffMaxLayerCommand battleData = BattleDataPool.Inst.GetBattleData<RawSetBuffMaxLayerCommand>();
		battleData.Init(attacker, target, statusId, maxLayer);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, int statusID, int maxLayer)
	{
		_attacker = attacker;
		_unit = target;
		_statusId = statusID;
		_maxLayer = maxLayer;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_statusId = 0;
		_maxLayer = 0;
	}

	public override void PreExcute(PerformData performData)
	{
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			Debug.LogError(_unit.model.NumberBasic + "没有指定的buff");
			return;
		}
		SetBuffMaxLayerData battleData = BattleDataPool.Inst.GetBattleData<SetBuffMaxLayerData>();
		battleData.Unit = _unit;
		battleData.StatusId = _statusId;
		battleData.MaxLayer = _maxLayer;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
