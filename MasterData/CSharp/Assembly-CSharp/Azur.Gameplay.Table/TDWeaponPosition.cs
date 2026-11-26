using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWeaponPosition
{
	public int rowOffset;

	public int id => TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetInt(rowOffset, 0);

	public Dictionary<int, int> stateParameter => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 1));

	public Dictionary<int, int> stateParameterWorld => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<string, int> stateParameterBattle => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<string, int> stateParameterWorlds => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 4));

	public List<string> slot => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 5));

	public string slot_pos => TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString slot_posVStr => TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 6);

	public string slot_rotate => TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString slot_rotateVStr => TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 7);

	public List<string> slot_follow => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetVString(rowOffset, 8));

	public float scale => TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance().GetFloat(rowOffset, 9);

	public Dictionary<int, int> GetStateParameter()
	{
		return stateParameter;
	}

	public Dictionary<int, int> GetStateParameterWorld()
	{
		return stateParameterWorld;
	}

	public Dictionary<string, int> GetStateParameterBattle()
	{
		return stateParameterBattle;
	}

	public List<List<float>> GetSlotPos()
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(slot_posVStr);
	}

	public List<List<float>> GetSlotRotate()
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(slot_rotateVStr);
	}

	public List<string> GetSlot()
	{
		return slot;
	}

	public List<string> GetSlotFollow()
	{
		return slot_follow;
	}

	public static bool operator ==(TDWeaponPosition left, TDWeaponPosition right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWeaponPosition left, TDWeaponPosition right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWeaponPosition? left, TDWeaponPosition? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDWeaponPosition? left, TDWeaponPosition? right)
	{
		return !(left == right);
	}
}
