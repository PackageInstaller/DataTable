using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldBattleZone
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneId => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 1);

	public int sceneAreaId => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 2);

	public int battleId => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 3);

	public List<float> centerPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetVString(rowOffset, 4));

	public int boxRadius => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 5);

	public int boxHeight => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 6);

	public int hideRadius => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 7);

	public string bgm => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString bgmVStr => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetVString(rowOffset, 8);

	public int zoneType => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 9);

	public int areaLevelCollectId => TDBaseTable<TDWorldBattleZoneTable, TDWorldBattleZone, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDWorldBattleZone left, TDWorldBattleZone right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldBattleZone left, TDWorldBattleZone right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldBattleZone? left, TDWorldBattleZone? right)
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

	public static bool operator !=(TDWorldBattleZone? left, TDWorldBattleZone? right)
	{
		return !(left == right);
	}
}
