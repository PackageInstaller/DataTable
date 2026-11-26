using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDIconographyLevelTable : TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>
{
	private Dictionary<int, Dictionary<int, TDIconographyLevel>> m_AllDataDict;

	protected override string tableName => "iconography_level";

	protected override string fingerprint => "21a0ea6f063337cd0eb01e78f48bb34a";

	public TDIconographyLevel GetDataByPetID(int petId, int level)
	{
		if (m_AllDataDict == null)
		{
			TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().EnsureDataParsed();
			m_AllDataDict = new Dictionary<int, Dictionary<int, TDIconographyLevel>>();
			foreach (KeyValuePair<int, TDIconographyLevel> item in TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance())
			{
				if (m_AllDataDict.TryGetValue(item.Value.petid, out var value))
				{
					value.set_Item(item.Value.iconographyLevel, item.Value);
					continue;
				}
				m_AllDataDict.Add(item.Value.petid, new Dictionary<int, TDIconographyLevel> { 
				{
					item.Value.iconographyLevel,
					item.Value
				} });
			}
		}
		if (m_AllDataDict.TryGetValue(petId, out var value2) && value2.TryGetValue(level, out var value3))
		{
			return value3;
		}
		return default;
	}

	protected override void ClearExtend()
	{
		base.ClearExtend();
		m_AllDataDict?.Clear();
		m_AllDataDict = null;
	}

	protected override TDIconographyLevel OnGenData(TDIconographyLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "petid", 1 },
			{ "iconographyLevel", 2 },
			{ "reward", 3 },
			{ "attrReward", 4 },
			{ "exp", 5 },
			{ "surveycoefficient", 6 },
			{ "iconparticulars", 7 },
			{ "iconlist", 8 },
			{ "text", 9 }
		};
	}
}
