using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class UnitForcesManager
{
	public List<UnitForcesData> unitForcesDatas;

	public UnitForcesData playerForcesData;

	public UnitForcesData defaultMonsterForcesData;

	private MapGridData _mapGridData;

	public List<UnitForcesData> blockForcesDatas = new List<UnitForcesData>();

	public static UnitForcesManager Inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.unitForcesManager;
		}
	}

	public UnitForces playerUnitForces
	{
		[CompilerGenerated]
		get
		{
			return playerForcesData.forces;
		}
	}

	public UnitForces enemyUnitForces
	{
		[CompilerGenerated]
		get
		{
			return defaultMonsterForcesData.forces;
		}
	}

	public UnitForcesManager()
	{
		_mapGridData = MapGridLayout.inst.gridData;
		unitForcesDatas = MapGridLayout.inst.gridData.unitForcesDatas;
		for (int i = 0; i < unitForcesDatas.Count; i++)
		{
			if (unitForcesDatas.get_Item(i).CanOperate && playerForcesData == null)
			{
				playerForcesData = unitForcesDatas.get_Item(i);
			}
			if (!IsPlayerFriend(unitForcesDatas.get_Item(i).forces) && unitForcesDatas.get_Item(i).forces != UnitForces.ForcesNeutral && defaultMonsterForcesData == null)
			{
				defaultMonsterForcesData = unitForcesDatas.get_Item(i);
			}
			if (unitForcesDatas.get_Item(i).unitCtrlType == UnitCtrlType.None)
			{
				blockForcesDatas.Add(unitForcesDatas.get_Item(i));
			}
		}
	}

	public bool IsPlayerCorps(UnitForcesData unitForcesData)
	{
		return unitForcesData == playerForcesData;
	}

	public UnitForcesData GetForcesDataByCorpsIndex(int index)
	{
		if (_mapGridData.corpsId2ForcesData.ContainsKey(index))
		{
			return _mapGridData.corpsId2ForcesData.get_Item(index);
		}
		return null;
	}

	public bool IsFriend(UnitForces a, UnitForces b)
	{
		return a == b;
	}

	public bool IsEnemy(UnitForces a, UnitForces b)
	{
		if (a == UnitForces.ForcesNeutral || b == UnitForces.ForcesNeutral)
		{
			return false;
		}
		return !IsFriend(a, b);
	}

	public bool IsPlayerFriend(UnitForces b)
	{
		return IsFriend(playerForcesData.forces, b);
	}

	public bool IsPlayerFriend(int corpsIndex)
	{
		UnitForcesData forcesDataByCorpsIndex = GetForcesDataByCorpsIndex(corpsIndex);
		return IsPlayerFriend(forcesDataByCorpsIndex.forces);
	}
}
