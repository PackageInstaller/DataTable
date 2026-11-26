using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDWorldBorthposTable : TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>
{
	private bool m_Inited;

	private Dictionary<int, Vector3> s_borthPosDict = new Dictionary<int, Vector3>();

	private Dictionary<int, int> s_mainBorthDict = new Dictionary<int, int>();

	private Dictionary<int, Vector3> s_AOIPosDict = new Dictionary<int, Vector3>();

	private Dictionary<int, List<int>> s_BornPosListDict = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> s_StarVeinPosDict = new Dictionary<int, List<int>>();

	protected override string tableName => "world_borthpos";

	protected override string fingerprint => "faeacd6d29ad2ece5f48515435c5ee9d";

	public static bool QueryBorthPos(int mapId, out Vector3 pos)
	{
		TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().InitData();
		return TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().s_borthPosDict.TryGetValue(mapId, out pos);
	}

	public static bool QueryCityBirthPos(int mapId, out int pointId)
	{
		TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().InitData();
		return TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().s_mainBorthDict.TryGetValue(mapId, out pointId);
	}

	public static bool QueryAOIPos(int mapId, out Vector3 pos)
	{
		TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().InitData();
		if (TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().s_AOIPosDict.TryGetValue(mapId, out pos))
		{
			return true;
		}
		return QueryBorthPos(mapId, out pos);
	}

	public static int GetClosestPosition(int mapId, Vector3 currentPos, out bool success)
	{
		TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().InitData();
		float num = float.MaxValue;
		List<int> value = null;
		success = false;
		if (!TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().s_BornPosListDict.TryGetValue(mapId, out value))
		{
			return 0;
		}
		_ = Vector3.zero;
		int result = 0;
		foreach (int item in value)
		{
			Vector3 b = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(item).borthPoint.ToVec3();
			float num2 = Vector3.Distance(currentPos, b);
			if (num2 < num)
			{
				num = num2;
				result = item;
				success = true;
			}
		}
		return result;
	}

	public static List<int> GetAllIdsByMapId(int mapId, int pointType)
	{
		TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().InitData();
		List<int> value = null;
		if (!TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().s_BornPosListDict.TryGetValue(mapId, out value))
		{
			return null;
		}
		if (pointType == -1)
		{
			return value;
		}
		List<int> list = new List<int>();
		foreach (int item in value)
		{
			if (TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(item).type == pointType)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static IReadOnlyList<int> GetStarVeinsByMapId(int mapId)
	{
		TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().InitData();
		if (!TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().s_StarVeinPosDict.TryGetValue(mapId, out var value))
		{
			return null;
		}
		return value;
	}

	protected override void ClearExtend()
	{
		m_Inited = false;
		s_borthPosDict.Clear();
		s_mainBorthDict.Clear();
		s_AOIPosDict.Clear();
		s_BornPosListDict.Clear();
		s_StarVeinPosDict.Clear();
	}

	private void InitData()
	{
		if (m_Inited)
		{
			return;
		}
		EnsureDataParsed();
		s_borthPosDict.Clear();
		s_mainBorthDict.Clear();
		s_AOIPosDict.Clear();
		s_BornPosListDict.Clear();
		s_StarVeinPosDict.Clear();
		foreach (KeyValuePair<int, TDWorldBorthpos> item in TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance())
		{
			TDWorldBorthpos value = item.Value;
			int mainPoint = value.mainPoint;
			int cityId = value.cityId;
			int id = value.id;
			switch (mainPoint)
			{
			case 1:
				s_borthPosDict.set_Item(cityId, value.borthPoint.ToVec3());
				s_mainBorthDict.set_Item(cityId, id);
				break;
			case 2:
				if (!s_StarVeinPosDict.ContainsKey(cityId))
				{
					s_StarVeinPosDict.set_Item(cityId, new List<int>());
				}
				s_StarVeinPosDict.get_Item(cityId).Add(id);
				break;
			}
			if (value.aoiCenterPos == 1)
			{
				s_AOIPosDict.set_Item(cityId, value.borthPoint.ToVec3());
			}
			if (!s_BornPosListDict.ContainsKey(cityId))
			{
				s_BornPosListDict.set_Item(cityId, new List<int>());
			}
			s_BornPosListDict.get_Item(cityId).Add(id);
		}
		m_Inited = true;
	}

	protected override TDWorldBorthpos OnGenData(TDWorldBorthpos data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "cityId", 2 },
			{ "type", 3 },
			{ "mainPoint", 4 },
			{ "lockPoint", 5 },
			{ "borthPoint", 6 },
			{ "aoiCenterPos", 7 },
			{ "checkpointType", 8 },
			{ "priority", 9 },
			{ "distance", 10 }
		};
	}
}
