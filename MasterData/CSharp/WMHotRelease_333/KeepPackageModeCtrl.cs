using System;
using System.Collections.Generic;
using UnityEngine;

public class KeepPackageModeCtrl : BaseBattleModeCtrl
{
	private List<UnitForcesData> _towerForcesDatas;

	private int _maxCount;

	private int _destroyPackageCount;

	private int _destoryCountForOneStar;

	private int _destoryCountForTwoStar;

	private int _destoryCountForThreeStar;

	public KeepPackageModeCtrl()
	{
		Init();
		_towerForcesDatas = UnitForcesManager.Inst.blockForcesDatas;
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		_maxCount = UnitManager.Inst.GetAliveCountInCorps(_towerForcesDatas);
		try
		{
			MapData mapData = MapCtrl.inst.mapData;
			string[] startParam = mapData.startParam;
			if (startParam.Length == 3)
			{
				_destoryCountForOneStar = ((!string.IsNullOrEmpty(startParam[0])) ? int.Parse(startParam[0]) : 0);
				_destoryCountForTwoStar = ((!string.IsNullOrEmpty(startParam[1])) ? int.Parse(startParam[1]) : 0);
				_destoryCountForThreeStar = ((!string.IsNullOrEmpty(startParam[2])) ? int.Parse(startParam[2]) : 0);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("关卡配置表星级参数配置错误 star_param，" + ex.ToString());
		}
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (_destroyPackageCount == _maxCount)
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = false;
		}
		else if (!BattleEndCheckByBattleEdit(battleEndCheckParam))
		{
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		int dynamicId = param.IntList.get_Item(0);
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		if (_towerForcesDatas.Contains(unitCtrl.model.unitForcesData))
		{
			_destroyPackageCount++;
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
		RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleModel, 0, 0, battleData, finishOnTrigger: false);
	}

	protected override int GetStarCount()
	{
		int result = 3;
		if (_destroyPackageCount <= _destoryCountForThreeStar)
		{
			result = 3;
		}
		else if (_destroyPackageCount <= _destoryCountForTwoStar)
		{
			result = 2;
		}
		else if (_destroyPackageCount <= _destoryCountForOneStar)
		{
			result = 1;
		}
		return result;
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
	}
}
