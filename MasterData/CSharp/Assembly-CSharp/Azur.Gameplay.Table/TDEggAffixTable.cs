using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEggAffixTable : TDBaseTable<TDEggAffixTable, TDEggAffix, int>
{
	private Dictionary<int, TDEggAffix> m_affixDic;

	protected override string tableName => "egg_affix";

	protected override string fingerprint => "a493a348c54267d50bbfd3925885d7b6";

	public TDEggAffix GetAffixById(int id)
	{
		if (m_affixDic == null)
		{
			InitAffixDic();
		}
		m_affixDic.TryGetValue(id, out var value);
		return value;
	}

	private void InitAffixDic()
	{
		m_affixDic = new Dictionary<int, TDEggAffix>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDEggAffix value = tableEnumerator.Current.Value;
			m_affixDic.set_Item(value.id, value);
		}
	}

	protected override void ClearExtend()
	{
		m_affixDic?.Clear();
		m_affixDic = null;
	}

	protected override TDEggAffix OnGenData(TDEggAffix data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "affixtype", 2 },
			{ "affixname", 3 },
			{ "affixtxt", 4 },
			{ "type", 5 },
			{ "effectvalue1", 6 },
			{ "effectvalue2", 7 },
			{ "mutexgroup", 8 },
			{ "affixicon", 9 }
		};
	}
}
