using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldPosPathTable : TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>
{
	private Dictionary<int, List<WorldPosPathData>> m_duelDataDict = new Dictionary<int, List<WorldPosPathData>>();

	protected override string tableName => "world_pos_path";

	protected override string fingerprint => "6510470852cfc8f9c1397d94f58789a4";

	public void GetGroupList(int duelId, int groupId, List<int> idList)
	{
		EnsureDataParsed();
		if (!m_duelDataDict.TryGetValue(duelId, out var value) || idList == null)
		{
			return;
		}
		idList.Clear();
		foreach (WorldPosPathData item in value)
		{
			if (item.groupId == groupId)
			{
				idList.Add(item.sId);
			}
		}
	}

	public static TDWorldPosPath GetData(int duelId, int groupId, int index)
	{
		TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().m_duelDataDict.TryGetValue(duelId, out var value))
		{
			return default;
		}
		for (int i = 0; i < value.Count; i++)
		{
			WorldPosPathData worldPosPathData = value.get_Item(i);
			if (worldPosPathData.groupId == groupId && worldPosPathData.index == index)
			{
				return TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetData(worldPosPathData.sId);
			}
		}
		return default;
	}

	protected override void ClearExtend()
	{
		m_duelDataDict.Clear();
	}

	protected override void CompleteRowAdd(TDWorldPosPath tdData)
	{
		int num = tdData.id / 10000;
		int groupId = tdData.group;
		int index = tdData.index;
		WorldPosPathData item = new WorldPosPathData
		{
			sId = tdData.id,
			duelId = num,
			groupId = groupId,
			index = index
		};
		if (!m_duelDataDict.TryGetValue(num, out var value))
		{
			value = new List<WorldPosPathData>();
			m_duelDataDict.set_Item(num, value);
		}
		if (!value.Contains(item))
		{
			value.Add(item);
		}
	}

	protected override TDWorldPosPath OnGenData(TDWorldPosPath data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "sceneId", 1 },
			{ "type", 2 },
			{ "areaType", 3 },
			{ "posPoint", 4 },
			{ "posRot", 5 },
			{ "areaPos", 6 },
			{ "vertices", 7 },
			{ "pathPoint", 8 },
			{ "group", 9 },
			{ "index", 10 }
		};
	}
}
