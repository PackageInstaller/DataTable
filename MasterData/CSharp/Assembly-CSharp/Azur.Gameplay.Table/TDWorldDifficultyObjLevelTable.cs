using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldDifficultyObjLevelTable : TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>
{
	private Dictionary<(int, int, int), int> m_GroupLevelMap2id = new Dictionary<(int, int, int), int>();

	protected override string tableName => "world_difficulty_obj_level";

	protected override string fingerprint => "df7727eca43990db43b10c1ffbd2f644";

	protected override void ClearExtend()
	{
		m_GroupLevelMap2id.Clear();
	}

	protected override void CompleteRowAdd(TDWorldDifficultyObjLevel tdData)
	{
		m_GroupLevelMap2id.set_Item((tdData.groupid, tdData.difficultLv, tdData.mapid), tdData.id);
	}

	public static TDWorldDifficultyObjLevel GetDataByGroupIdAndDifficultLevel(int groupId, int difficultyLevel, int mapId)
	{
		TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetInstance().m_GroupLevelMap2id.TryGetValue((groupId, difficultyLevel, mapId), out var value))
		{
			return TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetData(value);
		}
		return default;
	}

	protected override TDWorldDifficultyObjLevel OnGenData(TDWorldDifficultyObjLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "groupid", 1 },
			{ "difficultLv", 2 },
			{ "monsterLevel", 3 },
			{ "mapid", 4 }
		};
	}
}
