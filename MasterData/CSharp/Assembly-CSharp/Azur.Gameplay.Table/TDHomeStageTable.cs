using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeStageTable : TDBaseTable<TDHomeStageTable, TDHomeStage, int>
{
	private List<int> m_HomeStageList;

	public List<int> homeStageList
	{
		get
		{
			if (m_HomeStageList == null)
			{
				m_HomeStageList = new List<int>();
				using TableEnumerator tableEnumerator = GetEnumerator();
				while (tableEnumerator.MoveNext())
				{
					int id = tableEnumerator.Current.Value.id;
					m_HomeStageList.Add(id);
				}
			}
			return m_HomeStageList;
		}
	}

	protected override string tableName => "home_stage";

	protected override string fingerprint => "d94dd880b1b7b6972bf23350192ea6ee";

	protected override void ClearExtend()
	{
	}

	public static string OnGetHomeStagePath(int homeLv)
	{
		if (TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetData(homeLv) == null)
		{
			return null;
		}
		return $"FieldItem/World/pre_home_block_other_lv_{homeLv}.prefab";
	}

	public static int OnGetHomeMaxLv()
	{
		ReadAllTableData();
		return TDBaseTable<TDHomeStageTable, TDHomeStage, int>.GetInstance().count;
	}

	private static void ReadAllTableData()
	{
	}

	protected override TDHomeStage OnGenData(TDHomeStage data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "unlockCondition", 1 },
			{ "objectId", 2 },
			{ "objectLayerName", 3 },
			{ "otherResource", 4 }
		};
	}
}
