using System.Collections.Generic;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleData
{
	public long battleId;

	public int roundNum;

	public int sceneId;

	public int realRound;

	public bool autoBattle;

	public bool skipCloseUp;

	public Random random;

	public List<UnitView> units = new List<UnitView>();

	private Dictionary<int, UnitView> _unitsMap = new Dictionary<int, UnitView>();

	public Dictionary<int, BattleTeamView> teams = new Dictionary<int, BattleTeamView>();

	private Dictionary<EntityDriver, UnitView> _driverUnitMap = new Dictionary<EntityDriver, UnitView>();

	private Dictionary<EntityDriver, UnitView> _driverUnitTempMap = new Dictionary<EntityDriver, UnitView>();

	private int _restartCount;

	public int currentRandomSeed;

	public BattleEnterPOD enterPod;

	public void Initialize(BattleEnterPOD result, int restartCount)
	{
		enterPod = result;
		_restartCount = restartCount;
		battleId = result.battleId;
		sceneId = result.battleScene;
		units.Clear();
		_unitsMap.Clear();
		teams.Clear();
		_driverUnitMap.Clear();
		_driverUnitTempMap.Clear();
		currentRandomSeed = result.randomSeed;
		random = new Random((uint)currentRandomSeed);
		for (int i = 0; i < result.teams.Count; i++)
		{
			SetTeam(result.teams.get_Item(i));
		}
		skipCloseUp = false;
	}

	public void Dispose()
	{
		for (int i = 0; i < units.Count; i++)
		{
			units.get_Item(i).Dispose();
		}
		units.Clear();
		_unitsMap.Clear();
		_driverUnitMap.Clear();
		_driverUnitTempMap.Clear();
	}

	private bool TryGetUnit(int guid, out UnitView unit)
	{
		if (guid <= 0)
		{
			unit = null;
			return false;
		}
		if (_unitsMap.TryGetValue(guid, out unit))
		{
			return true;
		}
		return false;
	}

	public UnitView GetUnit(int uid)
	{
		if (TryGetUnit(uid, out var unit))
		{
			return unit;
		}
		return null;
	}

	public void SetDriverToUnit(EntityDriver driver, UnitView unit)
	{
		_driverUnitTempMap.Clear();
		_driverUnitTempMap.AddRange(_driverUnitMap);
		foreach (KeyValuePair<EntityDriver, UnitView> item in _driverUnitTempMap)
		{
			if (item.Value == unit)
			{
				_driverUnitMap.Remove(item.Key);
			}
		}
		if ((bool)driver)
		{
			_driverUnitMap.set_Item(driver, unit);
		}
	}

	public void RemoveDriverUnitPair(EntityDriver driver)
	{
		_driverUnitMap.Remove(driver);
	}

	public bool TryGetUnitByDriver(EntityDriver driver, out UnitView unit)
	{
		if ((bool)driver)
		{
			return _driverUnitMap.TryGetValue(driver, out unit);
		}
		unit = null;
		return false;
	}

	public void RemoveMonsterTeam(BattleTeamViewPOD rBattleTeam)
	{
		if (rBattleTeam.teamIndex != 1)
		{
			return;
		}
		if (teams.TryGetValue(rBattleTeam.teamIndex, out var value))
		{
			int count = value.units.Count;
			for (int i = 0; i < count; i++)
			{
				int index = count - i - 1;
				RemoveUnit(value.units.get_Item(index));
			}
		}
		teams.Remove(rBattleTeam.teamIndex);
	}

	public void SetTeam(BattleTeamViewPOD battleTeam)
	{
		teams.set_Item((int)battleTeam.teamIndex, new BattleTeamView().Initialize(battleTeam.teamIndex));
		for (int i = 0; i < battleTeam.units.Count; i++)
		{
			UnitView rUnit = UnitViewFactory.CreateBattleUnitView(battleTeam.units.get_Item(i), battleTeam.teamIndex);
			AddUnit(rUnit);
		}
	}

	public void AddUnit(UnitView rUnit)
	{
		units.Add(rUnit);
		_unitsMap.TryAdd(rUnit.guid, rUnit);
		teams.get_Item(rUnit.teamIndex).units.Add(rUnit);
		MsgDispatcher.Broadcast(MsgEventType.BattleView_UnitAdd, rUnit);
	}

	public void RemoveUnit(UnitView rUnit)
	{
		teams.get_Item(rUnit.teamIndex).units.Remove(rUnit);
		units.Remove(rUnit);
		_unitsMap.Remove(rUnit.guid);
		MsgDispatcher.Broadcast(MsgEventType.BattleView_UnitRemove, rUnit);
		rUnit.Dispose();
	}

	public List<UnitView> GetUnitByRelation(UnitView self, ETargetRelation rRelation)
	{
		List<UnitView> list = new List<UnitView>();
		int teamIndex = self.teamIndex;
		if ((rRelation & ETargetRelation.Friend) > ETargetRelation.None)
		{
			int targetTeamIndex = BattleTeam.GetTargetTeamIndex(teamIndex, ETargetRelation.Friend);
			List<UnitView> list2 = teams.get_Item(targetTeamIndex).units;
			if ((rRelation & ETargetRelation.Self) > ETargetRelation.None)
			{
				list.AddRange(list2);
			}
			else
			{
				for (int i = 0; i < list2.Count; i++)
				{
					if (list2.get_Item(i) != self)
					{
						list.Add(list2.get_Item(i));
					}
				}
			}
		}
		else if ((rRelation & ETargetRelation.Self) > ETargetRelation.None)
		{
			list.Add(self);
		}
		if ((rRelation & ETargetRelation.Enemy) > ETargetRelation.None)
		{
			int targetTeamIndex2 = BattleTeam.GetTargetTeamIndex(teamIndex, ETargetRelation.Enemy);
			List<UnitView> collection = teams.get_Item(targetTeamIndex2).units;
			list.AddRange(collection);
		}
		return list;
	}
}
