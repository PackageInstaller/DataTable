using System.Collections.Generic;

public class FrontDefenseStrategyPointCheck
{
	private Dictionary<UnitForces, int> _forceGetStrategyPoint = new Dictionary<UnitForces, int>
	{
		{
			UnitForcesManager.Inst.playerUnitForces,
			0
		},
		{
			UnitForcesManager.Inst.enemyUnitForces,
			0
		}
	};

	private List<MapGridItemCtrl> _strategyPointList = new List<MapGridItemCtrl>();

	private Dictionary<int, UnitForces> _strategyPointForce = new Dictionary<int, UnitForces>();

	public FrontDefenseStrategyPointCheck(List<MapGridItemCtrl> strategyPointList)
	{
		_strategyPointList = strategyPointList;
		for (int i = 0; i < _strategyPointList.Count; i++)
		{
			_strategyPointForce.Add(i, UnitForces.Forces1);
		}
		BattleEventSystem.Inst.AddEventListener(29, OnUnitOccupyStrategyPoint, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
	}

	private void OnUnitOccupyStrategyPoint(int id, IParam param)
	{
		int dynamicId = (param as OnlyUnitIdEvtParam).dynamicId;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		GridVector pos = unitCtrl.model.pos;
		for (int i = 0; i < _strategyPointList.Count; i++)
		{
			if (_strategyPointList.get_Item(i).gridPos.x != pos.x || _strategyPointList.get_Item(i).gridPos.y != pos.y)
			{
				continue;
			}
			UnitForces unitForces = _strategyPointForce.get_Item(i);
			if (unitForces != unitCtrl.model.unitForce)
			{
				if (unitForces != UnitForces.None)
				{
					_forceGetStrategyPoint.get_Item(unitForces)--;
				}
				_forceGetStrategyPoint.get_Item(unitCtrl.model.unitForce)++;
				_strategyPointForce.set_Item(i, unitCtrl.model.unitForce);
			}
		}
		if (_forceGetStrategyPoint.get_Item(UnitForcesManager.Inst.enemyUnitForces) == _strategyPointList.Count)
		{
			BattleFinish(isCharacterWin: false);
		}
	}

	private void OnRoundEnd(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == RoundManager.inst.MaxRound)
		{
			BattleFinish(isCharacterWin: true);
		}
	}

	private void BattleFinish(bool isCharacterWin)
	{
		BattleCompleteEventParam battleCompleteEventParam = GameCtrl.inst.GetBattleCompleteEventParam(isCharacterWin);
		GameCtrl.inst.SetBattleFinish(battleCompleteEventParam);
	}

	public void OnDestroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(29, OnUnitOccupyStrategyPoint, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
	}

	public bool CheckPointIsOccupied(GridVector pos, UnitForces force)
	{
		for (int i = 0; i < _strategyPointList.Count; i++)
		{
			if (_strategyPointList.get_Item(i).gridPos.x == pos.x && _strategyPointList.get_Item(i).gridPos.y == pos.y)
			{
				return _strategyPointForce.get_Item(i) == force;
			}
		}
		return false;
	}
}
