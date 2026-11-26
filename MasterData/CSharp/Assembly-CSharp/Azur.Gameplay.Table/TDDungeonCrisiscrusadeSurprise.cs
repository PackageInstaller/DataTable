using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonCrisiscrusadeSurprise
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetInt(rowOffset, 0);

	public int cdgroupid => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetInt(rowOffset, 1);

	public int cdtime => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetInt(rowOffset, 2);

	public string conditionID => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString conditionIDVStr => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetVString(rowOffset, 3);

	public string conditionID2 => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString conditionID2VStr => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetVString(rowOffset, 4);

	public int probability => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetInt(rowOffset, 5);

	public int worldMapID => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetInt(rowOffset, 6);

	public List<float> zone_center => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetVString(rowOffset, 7));

	public float zone_rang => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetFloat(rowOffset, 8);

	public List<int> randomlevel => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetVString(rowOffset, 9));

	public int duration => TDBaseTable<TDDungeonCrisiscrusadeSurpriseTable, TDDungeonCrisiscrusadeSurprise, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDDungeonCrisiscrusadeSurprise left, TDDungeonCrisiscrusadeSurprise right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonCrisiscrusadeSurprise left, TDDungeonCrisiscrusadeSurprise right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonCrisiscrusadeSurprise? left, TDDungeonCrisiscrusadeSurprise? right)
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

	public static bool operator !=(TDDungeonCrisiscrusadeSurprise? left, TDDungeonCrisiscrusadeSurprise? right)
	{
		return !(left == right);
	}
}
