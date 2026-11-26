using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldEvent
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 0);

	public int group => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 1);

	public int worldMapID => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 2);

	public int triggerType => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 3);

	public string conditionID => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString conditionIDVStr => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 4);

	public int checkCD => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 5);

	public int refreshCD => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 6);

	public int probability => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 7);

	public int weight => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 8);

	public int stepCount => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 9);

	public int blueprintID => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> dropID => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 11));

	public int overtime => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 12);

	public int overtimeResult => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetInt(rowOffset, 13);

	public List<List<int>> resetGroupState => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 14));

	public List<List<int>> resetSingleState => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 15));

	public string checkPostion => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString checkPostionVStr => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 16);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 17));

	public List<List<int>> targetGroupId => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 18));

	public List<int> targetWorldMapId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 19));

	public string assetName => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString assetNameVStr => TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 20);

	public List<List<int>> targetParamList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance().GetVString(rowOffset, 21));

	public List<CheckPosData> GetCheckPosList(Vector3 pos)
	{
		if (!Singleton<TableMgr>.Instance.TryGetObj(rowOffset, 0, out var obj))
		{
			List<CheckPosData> list = new List<CheckPosData>();
			List<List<float>> listListFloat = Singleton<TableMgr>.Instance.GetListListFloat(checkPostionVStr);
			for (int i = 0; i < listListFloat.Count; i++)
			{
				list.Add(new CheckPosData
				{
					type = (int)listListFloat.get_Item(i).SafeGetDataSlient(0, 0f),
					range = listListFloat.get_Item(i).SafeGetDataSlient(1, 0f),
					pos = pos
				});
			}
			obj = list;
			Singleton<TableMgr>.Instance.SetObj(rowOffset, 0, obj);
		}
		return obj as List<CheckPosData>;
	}

	public List<List<int>> GetCondList()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(conditionIDVStr);
	}

	public List<List<int>> GetTarEnemyGroupIdList()
	{
		return targetGroupId;
	}

	public List<List<int>> GetTarParamList()
	{
		return targetParamList;
	}

	public List<int> GetTarWorldMapIdList()
	{
		return targetWorldMapId;
	}

	public static bool operator ==(TDWorldEvent left, TDWorldEvent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEvent left, TDWorldEvent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEvent? left, TDWorldEvent? right)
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

	public static bool operator !=(TDWorldEvent? left, TDWorldEvent? right)
	{
		return !(left == right);
	}
}
