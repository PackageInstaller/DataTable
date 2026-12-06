using System.Collections.Generic;
using UnityEngine;

public class EnemyBornPointBuffV2 : BaseSkillStatus
{
	private int _startRound;

	private int _roundInterval;

	private int _nextRound;

	private List<GridVector> _birthPos;

	private string _unitParams;

	private List<int> _recordNextRound = new List<int>();

	public EnemyBornPointBuffV2(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		StatusId = 10046;
		GridTarget = gridTarget;
		Tags.Add(BuffTag.EnemyBornPoint);
		string[] array = param.Split(';');
		_startRound = int.Parse(array[0]);
		_roundInterval = int.Parse(array[1]);
		_unitParams = array[2];
		_nextRound = _startRound;
		_birthPos = new List<GridVector>();
		string[] array2 = array[3].Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			_birthPos.Add(GridVector.FromString(array2[i]));
		}
		InitEventListenerInfo(10, OnBattleTurn, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 10);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		if (BattleEventSystem.Inst != null)
		{
			RemoveEventListener(performData, 10);
		}
	}

	private void OnBattleTurn(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (RoundManager.inst.CurCorpsTurn.forces != UnitForcesManager.Inst.enemyUnitForces || RoundManager.inst.CurRound != _nextRound)
		{
			return;
		}
		int num = Random.Range(0, _birthPos.Count);
		int num2 = 0;
		while (num2 < _birthPos.Count)
		{
			GridVector pos = _birthPos.get_Item((num + num2) % _birthPos.Count);
			num2++;
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			if (byPos.hasUnit)
			{
				continue;
			}
			TriggerBorn(battleTurnEvtParam.PerformData);
			break;
		}
		_nextRound += _roundInterval;
	}

	private void TriggerBorn(PerformData performData)
	{
		if (!(_unitParams == "0"))
		{
			RawSummonByGridParamCommand.CreateAndExcute(performData, _unitParams, GridTarget.gridPos);
		}
	}

	public override void Record()
	{
		base.Record();
		_recordNextRound.Record(_nextRound);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _recordNextRound.Undo();
		if (num != -1)
		{
			_nextRound = num;
		}
	}
}
