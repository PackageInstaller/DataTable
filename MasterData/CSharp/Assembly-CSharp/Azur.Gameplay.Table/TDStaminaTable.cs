using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDStaminaTable : TDBaseTable<TDStaminaTable, TDStamina, int>
{
	private List<int> m_costList = new List<int>();

	protected override string tableName => "stamina";

	protected override string fingerprint => "18c4ffab8e7518fea2fe3c60476ccc23";

	protected override void ClearExtend()
	{
		m_costList.Clear();
	}

	public static List<int> GetCostList()
	{
		TDBaseTable<TDStaminaTable, TDStamina, int>.GetInstance().TryInit();
		return TDBaseTable<TDStaminaTable, TDStamina, int>.GetInstance().m_costList;
	}

	private void TryInit()
	{
		if (m_costList.Count > 0)
		{
			return;
		}
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			List<int> price = tableEnumerator.Current.Value.price;
			if (price != null && price.Count > 1 && m_costList.IndexOf(price.get_Item(1)) == -1)
			{
				m_costList.Add(price.get_Item(1));
			}
		}
	}

	protected override TDStamina OnGenData(TDStamina data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "stamina", 1 },
			{ "price", 2 }
		};
	}
}
