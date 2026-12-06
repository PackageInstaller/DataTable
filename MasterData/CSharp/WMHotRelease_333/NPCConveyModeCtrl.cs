using System;
using System.Collections.Generic;
using UnityEngine;

public class NPCConveyModeCtrl : BaseBattleModeCtrl
{
	private List<MapGridItemCtrl> _targetPointList = new List<MapGridItemCtrl>();

	private List<BaseUnitCtrl> _NPCs = new List<BaseUnitCtrl>();

	private int _maxNPCCount;

	private int _fallbackCount;

	private int _npcDeadCount;

	private int _countForStar1;

	private int _countForStar2;

	private int _countForStar3;

	public NPCConveyModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.AddEventListener(18, OnUnitRetreate, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		_NPCs = UnitManager.Inst.GetNeedFallbackUnits();
		_maxNPCCount = _NPCs.Count;
		try
		{
			MapData mapData = MapCtrl.inst.mapData;
			string[] startParam = mapData.startParam;
			if (startParam.Length == 3)
			{
				_countForStar1 = ((!string.IsNullOrEmpty(startParam[0])) ? int.Parse(startParam[0]) : 0);
				_countForStar2 = ((!string.IsNullOrEmpty(startParam[1])) ? int.Parse(startParam[1]) : 0);
				_countForStar3 = ((!string.IsNullOrEmpty(startParam[2])) ? int.Parse(startParam[2]) : 0);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("关卡配置表星级参数配置错误 star_param，" + ex.ToString());
		}
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam data = param as BattleEndCheckParam;
		if (!BattleEndCheckByBattleEdit(data))
		{
		}
	}

	protected override void OnRoundEnd(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == RoundManager.inst.MaxRound)
		{
			BattleFinish(1f);
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		int dynamicId = param.IntList.get_Item(0);
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		if (_NPCs.Contains(unitCtrl))
		{
			_npcDeadCount++;
			if (_npcDeadCount > _maxNPCCount - _countForStar1)
			{
				BattleFinish(2f);
			}
			else if (_npcDeadCount + _fallbackCount == _maxNPCCount && _checkForceArmyAllDead.CheckArmyAllDead(UnitForcesManager.Inst.enemyUnitForces))
			{
				BattleFinish(2f);
			}
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
		RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleModel, 0, 0, battleData, finishOnTrigger: false);
	}

	private void OnUnitRetreate(int eventId, IParam param)
	{
		BattleUnitRetreatEvtParam battleUnitRetreatEvtParam = param as BattleUnitRetreatEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitRetreatEvtParam.dynamicId);
		if (_NPCs.Contains(unitCtrl))
		{
			_fallbackCount++;
			if (GetStarCount() == 3)
			{
				BattleFinish(2f);
			}
			else if (_npcDeadCount + _fallbackCount == _maxNPCCount && _checkForceArmyAllDead.CheckArmyAllDead(UnitForcesManager.Inst.enemyUnitForces))
			{
				BattleFinish(2f);
			}
		}
	}

	protected override int GetStarCount()
	{
		int num = 3;
		if (_fallbackCount >= _countForStar3)
		{
			return 3;
		}
		if (_fallbackCount >= _countForStar2)
		{
			return 2;
		}
		if (_fallbackCount >= _countForStar1)
		{
			return 1;
		}
		return 0;
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.RemoveEventListener(18, OnUnitRetreate, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
	}
}
