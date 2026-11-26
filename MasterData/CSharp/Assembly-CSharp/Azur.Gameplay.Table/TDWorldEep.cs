using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Filter;
using Azur.Gameplay.Range;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.Table;

public struct TDWorldEep
{
	public int rowOffset;

	public Vector3 Position
	{
		get
		{
			if (position == null)
			{
				return Vector3.zero;
			}
			return position.ToVec3();
		}
	}

	public Vector3 Rotation
	{
		get
		{
			if (rotation == null)
			{
				return Vector3.zero;
			}
			return rotation.ToVec3();
		}
	}

	public RangeData overrideTriggerData
	{
		get
		{
			Dictionary<int, RangeData> overrideTriggerDataCache = TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().OverrideTriggerDataCache;
			if (!overrideTriggerDataCache.TryGetValue(rowOffset, out var value))
			{
				value = new RangeData();
				value.Deserialize(overrideTriggerParam);
				overrideTriggerDataCache.set_Item(rowOffset, value);
			}
			return value;
		}
	}

	public FilterRulesData<FilterInstanceData> overrideFilterRulesData
	{
		get
		{
			Dictionary<int, FilterRulesData<FilterInstanceData>> overrideFilterRulesDataCache = TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().OverrideFilterRulesDataCache;
			if (!overrideFilterRulesDataCache.TryGetValue(rowOffset, out var value))
			{
				value = new FilterRulesData<FilterInstanceData>();
				value.Deserialize(overrideFilterRules);
				overrideFilterRulesDataCache.set_Item(rowOffset, value);
			}
			return value;
		}
	}

	public List<Vector3> overridePositionList
	{
		get
		{
			Dictionary<int, List<Vector3>> overridePositionListCache = TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().OverridePositionListCache;
			if (!overridePositionListCache.TryGetValue(rowOffset, out var value))
			{
				value = new List<Vector3>();
				List<List<float>> retList = CollectionPool<List<List<float>>, List<float>>.Get();
				retList.Clear();
				overridePosition.ToListList(ref retList);
				for (int i = 0; i < retList.Count; i++)
				{
					List<float> list = retList.get_Item(i);
					if (list.Count == 3)
					{
						value.Add(new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2)));
					}
				}
				overridePositionListCache.set_Item(rowOffset, value);
				retList.Clear();
				CollectionPool<List<List<float>>, List<float>>.Release(retList);
			}
			return value;
		}
	}

	public int id => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetInt(rowOffset, 0);

	public int group => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetInt(rowOffset, 1);

	public int worldMapID => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetInt(rowOffset, 2);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 3));

	public List<float> rotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 4));

	public int cd => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetInt(rowOffset, 5);

	public int repeatLimit => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetInt(rowOffset, 6);

	public List<List<int>> templateList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 7));

	public string overridePosition => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString overridePositionVStr => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 8);

	public string overrideTriggerParam => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString overrideTriggerParamVStr => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 9);

	public string overrideFilterRules => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString overrideFilterRulesVStr => TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 10);

	public List<List<int>> targetGroupId => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().GetVString(rowOffset, 11));

	public List<List<int>> GetTarEnemyGroupIdList()
	{
		return targetGroupId;
	}

	public static bool operator ==(TDWorldEep left, TDWorldEep right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEep left, TDWorldEep right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEep? left, TDWorldEep? right)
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

	public static bool operator !=(TDWorldEep? left, TDWorldEep? right)
	{
		return !(left == right);
	}
}
