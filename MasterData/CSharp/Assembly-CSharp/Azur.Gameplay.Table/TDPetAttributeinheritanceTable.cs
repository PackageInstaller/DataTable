using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetAttributeinheritanceTable : TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>
{
	private Dictionary<int, TDPetAttributeinheritance> m_CacheByAttrVal;

	protected override string tableName => "pet_attributeinheritance";

	protected override string fingerprint => "7d201ee3ea3106a510349edd92eb9b1e";

	private void InitCache()
	{
		if (m_CacheByAttrVal != null)
		{
			return;
		}
		EnsureDataParsed();
		m_CacheByAttrVal = new Dictionary<int, TDPetAttributeinheritance>();
		foreach (KeyValuePair<int, TDPetAttributeinheritance> item in TDBaseTable<TDPetAttributeinheritanceTable, TDPetAttributeinheritance, int>.GetInstance())
		{
			TDPetAttributeinheritance value = item.Value;
			if (value.rowOffset != 0)
			{
				int attrVal = value.attrVal;
				if (!m_CacheByAttrVal.ContainsKey(attrVal))
				{
					m_CacheByAttrVal.set_Item(attrVal, value);
				}
			}
		}
	}

	public TDPetAttributeinheritance GetDataByAttrVal(int attrVal)
	{
		InitCache();
		if (m_CacheByAttrVal.TryGetValue(attrVal, out var value))
		{
			return value;
		}
		return default;
	}

	protected override void ClearExtend()
	{
		m_CacheByAttrVal = null;
	}

	protected override TDPetAttributeinheritance OnGenData(TDPetAttributeinheritance data, int rowOffset)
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
			{ "attrVal", 2 },
			{ "attrId", 3 },
			{ "adjustment", 4 },
			{ "petAttrVal", 5 }
		};
	}
}
