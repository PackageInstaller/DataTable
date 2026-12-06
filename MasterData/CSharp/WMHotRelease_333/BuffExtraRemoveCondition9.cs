using UnityEngine;

public class BuffExtraRemoveCondition9 : BuffExtraRemoveCondition
{
	private int _nextRound;

	private BaseUnitModel _self;

	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		_self = UnitManager.Inst.GetUnitCtrl(_targetDynamicId).model;
		if (_conditionParam == "0")
		{
			InitEventListenerInfo(0, OnBattleRound, this);
			return;
		}
		_nextRound = RoundManager.inst.CurRound + 1;
		InitEventListenerInfo(10, OnBattleTurnBegin, this);
	}

	public override void Active(PerformData data)
	{
		if (_conditionParam == "0")
		{
			AddEventListener(data, 0);
		}
		else
		{
			AddEventListener(data, 10);
		}
	}

	public override void InActive(PerformData data)
	{
		if (_conditionParam == "0")
		{
			RemoveEventListener(data, 0);
		}
		else
		{
			RemoveEventListener(data, 10);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_nextRound = 0;
		_self = null;
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		Debug.Log("下一个大回合开始时解除状态");
		RemoveBuff(battleRoundEvtParam.PerformData);
	}

	private void OnBattleTurnBegin(int eventId, IParam param)
	{
		if (_nextRound > RoundManager.inst.CurRound)
		{
			return;
		}
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		switch (_conditionParam)
		{
		case "1":
			if (_self.unitForce == battleTurnEvtParam.turn && _self.unitForcesData.corpsIndex == battleTurnEvtParam.corpsIndex)
			{
				Debug.Log("下一个我方行动回合开始时解除状态");
				RemoveBuff(battleTurnEvtParam.PerformData);
			}
			break;
		case "2":
			if (_self.IsEnemyForce(battleTurnEvtParam.turn))
			{
				Debug.Log("下一个敌方行动回合开始时解除状态");
				RemoveBuff(battleTurnEvtParam.PerformData);
			}
			break;
		}
	}
}
