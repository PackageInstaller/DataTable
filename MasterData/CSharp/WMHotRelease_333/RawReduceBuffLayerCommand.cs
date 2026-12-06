using UnityEngine;

public class RawReduceBuffLayerCommand : RawPerformCommand
{
	private BaseUnitCtrl _unit;

	private int _statusId;

	private int _reduceLayer;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl target, int statusId, int reduceLayer)
	{
		RawReduceBuffLayerCommand battleData = BattleDataPool.Inst.GetBattleData<RawReduceBuffLayerCommand>();
		battleData.Init(target, statusId, reduceLayer);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl target, int statusID, int reduceLayer)
	{
		_unit = target;
		_statusId = statusID;
		_reduceLayer = reduceLayer;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_statusId = 0;
		_reduceLayer = 0;
	}

	public override void PreExcute(PerformData performData)
	{
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError(_unit.model.NumberBasic + "没有指定的buff,Id:" + _statusId + ",有可能是战场销毁时清理顺序引起");
			}
		}
		else
		{
			int layer = status.GetLayer();
			if (layer > _reduceLayer)
			{
				ReduceBuffLayer(performData);
			}
			else
			{
				RemoveBuff(performData, status);
			}
		}
	}

	private void RemoveBuff(PerformData performData, BaseSkillStatus buff)
	{
		buff.OnDisable(performData);
		RemoveBuffData battleData = BattleDataPool.Inst.GetBattleData<RemoveBuffData>();
		battleData.StatusID = _statusId;
		battleData.StatusTarget = _unit;
		battleData.StatusGridTarget = null;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		UnitGetOrLossBuffParam eventParamData = BattleDataPool.Inst.GetEventParamData<UnitGetOrLossBuffParam>();
		eventParamData.buffId = _statusId;
		eventParamData.unit = _unit;
		eventParamData.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(114, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		OnStatusEndParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<OnStatusEndParam>();
		eventParamData2.Target = _unit;
		eventParamData2.GridTarget = null;
		eventParamData2.StatusId = _statusId;
		eventParamData2.StatusAttackerId = buff.CasterId;
		eventParamData2.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(68, eventParamData2);
		BattleDataPool.Inst.ClearEventParamData(eventParamData2);
	}

	private void ReduceBuffLayer(PerformData performData)
	{
		ReduceBuffLayerData battleData = BattleDataPool.Inst.GetBattleData<ReduceBuffLayerData>();
		battleData.Unit = _unit;
		battleData.StatusId = _statusId;
		battleData.ReduceLayer = _reduceLayer;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		UnitGetOrLossBuffParam eventParamData = BattleDataPool.Inst.GetEventParamData<UnitGetOrLossBuffParam>();
		eventParamData.buffId = _statusId;
		eventParamData.unit = _unit;
		eventParamData.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(114, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
	}
}
