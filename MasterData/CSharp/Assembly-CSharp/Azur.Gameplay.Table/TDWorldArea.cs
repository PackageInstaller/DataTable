using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldArea
{
	public int rowOffset;

	public IReadOnlyList<float> CellInfoList => cellInfo;

	public IReadOnlyList<float> MapSizeList => mapSize;

	public int id => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_area", TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 1));

	public int sceneId => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> teleportation => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 3));

	public int type => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 4);

	public List<float> areaPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 5));

	public List<float> enterFocusPoint => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 6));

	public float enterScale => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetFloat(rowOffset, 7);

	public string areaMap => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString areaMapVStr => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 8);

	public List<float> mapSize => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 9));

	public List<float> mapOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 10));

	public float mapRotation => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetFloat(rowOffset, 11);

	public List<float> sceneSize => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 12));

	public string vertices => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString verticesVStr => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 13);

	public float height => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetFloat(rowOffset, 14);

	public List<float> cellInfo => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 15));

	public int areaLevelCollectId => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 16);

	public int northAngle => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 17);

	public List<int> miniMapResolution => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 18));

	public string[] mapMaskIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 19));

	public float miniMapInitScale => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetFloat(rowOffset, 20);

	public int mainArea => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 21);

	public int exp => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 22);

	public string areaBorderLine => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString areaBorderLineVStr => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 23);

	public int isMultiPlayerCity => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 24);

	public int markAreaShow => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 25);

	public int poi => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 26);

	public LangString multiPlayerCityName => Singleton<TableMgr>.Instance.GetLangStr("world_area", TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetVString(rowOffset, 27));

	public int worldfiltermarkid => TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().GetInt(rowOffset, 28);

	public static bool operator ==(TDWorldArea left, TDWorldArea right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldArea left, TDWorldArea right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldArea? left, TDWorldArea? right)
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

	public static bool operator !=(TDWorldArea? left, TDWorldArea? right)
	{
		return !(left == right);
	}
}
