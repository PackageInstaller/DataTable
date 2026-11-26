using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetLevel
{
	public int rowOffset;

	public int lv => TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int exp => TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public string condition => TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance().GetVString(rowOffset, 2);

	public List<int> GetCondition()
	{
		return Singleton<TableMgr>.Instance.GetListInt(conditionVStr);
	}

	public static bool operator ==(TDPetLevel left, TDPetLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetLevel left, TDPetLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetLevel? left, TDPetLevel? right)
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

	public static bool operator !=(TDPetLevel? left, TDPetLevel? right)
	{
		return !(left == right);
	}
}
