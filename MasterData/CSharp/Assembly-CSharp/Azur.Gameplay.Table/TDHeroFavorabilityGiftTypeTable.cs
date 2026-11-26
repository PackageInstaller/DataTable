using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroFavorabilityGiftTypeTable : TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>
{
	private List<int> m_GiftTypeList = new List<int>();

	protected override string tableName => "hero_favorability_gift_type";

	protected override string fingerprint => "233e75e998309860a4e85148f6052df1";

	protected override void ClearExtend()
	{
		if (m_GiftTypeList != null)
		{
			m_GiftTypeList.Clear();
		}
	}

	protected override void CompleteRowAdd(TDHeroFavorabilityGiftType tdData)
	{
		if (!m_GiftTypeList.Contains(tdData.id))
		{
			m_GiftTypeList.Add(tdData.id);
		}
	}

	public static List<int> GetGiftTypeList()
	{
		TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().EnsureDataParsed();
		return TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().m_GiftTypeList;
	}

	protected override TDHeroFavorabilityGiftType OnGenData(TDHeroFavorabilityGiftType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "show", 3 },
			{ "commonTab", 4 },
			{ "systemId", 5 }
		};
	}
}
