using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBlockTable : TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>
{
	private Dictionary<int, int> m_WorldIdMap = new Dictionary<int, int>();

	private Dictionary<int, List<uint>> m_BlockTypeMap = new Dictionary<int, List<uint>>();

	protected override string tableName => "home_block";

	protected override string fingerprint => "b6cb5e3a5951391aa099e7539ea638c3";

	public static int GetIdByWorldMapId(int worldMapId)
	{
		TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().m_WorldIdMap.ContainsKey(worldMapId))
		{
			return -1;
		}
		return TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().m_WorldIdMap.get_Item(worldMapId);
	}

	public static List<uint> GetIdsByBlockType(int blockType)
	{
		TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().m_BlockTypeMap.TryGetValue(blockType, out var value))
		{
			return value;
		}
		return null;
	}

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDHomeBlock tdData)
	{
		int worldmapId = tdData.worldmapId;
		if (!m_WorldIdMap.ContainsKey(worldmapId))
		{
			m_WorldIdMap.Add(worldmapId, tdData.id);
		}
		if (!m_BlockTypeMap.ContainsKey(tdData.blockType))
		{
			m_BlockTypeMap.Add(tdData.blockType, new List<uint>());
		}
		m_BlockTypeMap.get_Item(tdData.blockType).Add((uint)tdData.id);
	}

	protected override TDHomeBlock OnGenData(TDHomeBlock data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "groupType", 2 },
			{ "level", 3 },
			{ "sequence", 4 },
			{ "desc", 5 },
			{ "icon", 6 },
			{ "worldmapId", 7 },
			{ "blockType", 8 },
			{ "unlockCondi", 9 },
			{ "fieldType", 10 },
			{ "blockStartPos", 11 },
			{ "blockEndPos", 12 },
			{ "buildingBlockSize", 13 },
			{ "grassAsset", 14 },
			{ "boxPosition", 15 },
			{ "petPlantPos", 16 },
			{ "petWaterPos", 17 },
			{ "petHarvestPos", 18 },
			{ "blockLens", 19 }
		};
	}
}
