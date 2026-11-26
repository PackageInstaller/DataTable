using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldRangeFilter
{
	public int rowOffset;

	public IReadOnlyDictionary<int, int> GetFilterTypeDict
	{
		get
		{
			if (!Singleton<TableMgr>.Instance.TryGetObj(filtersVStr, out var obj))
			{
				Dictionary<int, int> filterTypeDict = new Dictionary<int, int>();
				RangeFilterDataConvertStr.ConvertFilterTypeDictToStr(filters, ref filterTypeDict);
				obj = filterTypeDict;
				Singleton<TableMgr>.Instance.SetObj(filtersVStr, obj);
			}
			return obj as Dictionary<int, int>;
		}
	}

	public IReadOnlyDictionary<int, Vector3> GetCenterPointDict
	{
		get
		{
			if (!Singleton<TableMgr>.Instance.TryGetObj(centerPointsVStr, out var obj))
			{
				Dictionary<int, Vector3> centerPointDict = new Dictionary<int, Vector3>();
				RangeFilterDataConvertStr.ConvertCenterPointToString(centerPoints, ref centerPointDict);
				obj = centerPointDict;
				Singleton<TableMgr>.Instance.SetObj(centerPointsVStr, obj);
			}
			return obj as Dictionary<int, Vector3>;
		}
	}

	public IReadOnlyDictionary<int, float> GetRangeDict
	{
		get
		{
			if (!Singleton<TableMgr>.Instance.TryGetObj(rangesVStr, out var obj))
			{
				Dictionary<int, float> dictionary = new Dictionary<int, float>();
				RangeFilterDataConvertStr.ConvertRangesToString(ranges, ref dictionary);
				obj = dictionary;
				Singleton<TableMgr>.Instance.SetObj(rangesVStr, obj);
			}
			return obj as Dictionary<int, float>;
		}
	}

	public IReadOnlyDictionary<int, FilterTypeBase> GetFilterDataDict
	{
		get
		{
			if (!Singleton<TableMgr>.Instance.TryGetObj(filterDataVStr, out var obj))
			{
				Dictionary<int, FilterTypeBase> enemyTypeData = new Dictionary<int, FilterTypeBase>();
				RangeFilterDataConvertStr.ConvertFilterEnemyTypeDataToStr(filterData, GetFilterTypeDict, ref enemyTypeData);
				obj = enemyTypeData;
				Singleton<TableMgr>.Instance.SetObj(filterDataVStr, obj);
			}
			return obj as Dictionary<int, FilterTypeBase>;
		}
	}

	public IReadOnlyDictionary<int, List<RangeFilterPointData>> GetMovePointDict
	{
		get
		{
			if (!Singleton<TableMgr>.Instance.TryGetObj(posVStr, out var obj))
			{
				Dictionary<int, List<RangeFilterPointData>> movePointDict = new Dictionary<int, List<RangeFilterPointData>>();
				RangeFilterDataConvertStr.ConvertMovePointDataToString(pos, ref movePointDict);
				obj = movePointDict;
				Singleton<TableMgr>.Instance.SetObj(posVStr, obj);
			}
			return obj as Dictionary<int, List<RangeFilterPointData>>;
		}
	}

	public IReadOnlyDictionary<int, string> GetFilterDescDict
	{
		get
		{
			if (!Singleton<TableMgr>.Instance.TryGetObj(filterDescVStr, out var obj))
			{
				Dictionary<int, string> rangesDesc = new Dictionary<int, string>();
				RangeFilterDataConvertStr.ConvertRangesDescToString(filterDesc, ref rangesDesc);
				obj = rangesDesc;
				Singleton<TableMgr>.Instance.SetObj(filterDescVStr, obj);
			}
			return obj as Dictionary<int, string>;
		}
	}

	public int id => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_range_filter", TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString note => Singleton<TableMgr>.Instance.GetLangStr("world_range_filter", TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 2));

	public string centerPoints => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString centerPointsVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 3);

	public string ranges => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rangesVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 4);

	public string filters => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString filtersVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 5);

	public string filterData => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString filterDataVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 6);

	public string pos => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString posVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 7);

	public string templateName => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString templateNameVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 8);

	public string filterDesc => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString filterDescVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 9);

	public string posDesc => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString posDescVStr => TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetInstance().GetVString(rowOffset, 10);

	public static bool operator ==(TDWorldRangeFilter left, TDWorldRangeFilter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldRangeFilter left, TDWorldRangeFilter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldRangeFilter? left, TDWorldRangeFilter? right)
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

	public static bool operator !=(TDWorldRangeFilter? left, TDWorldRangeFilter? right)
	{
		return !(left == right);
	}
}
