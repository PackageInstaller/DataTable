using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTalentRuneComposeTable : TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>
{
	private static HashSet<int> m_CanComposeDic;

	protected override string tableName => "talent_rune_compose";

	protected override string fingerprint => "0fca7b64c4d734375fde6ec4cbddb7b2";

	private static void Init()
	{
		TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>.GetInstance().EnsureDataParsed();
		m_CanComposeDic = new HashSet<int>();
		foreach (KeyValuePair<int, TDTalentRuneCompose> item in TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>.GetInstance())
		{
			m_CanComposeDic.Add(item.Value.id);
		}
	}

	public static bool IsComposeMaterial(int id)
	{
		if (m_CanComposeDic == null)
		{
			Init();
		}
		return m_CanComposeDic.Contains(id);
	}

	protected override TDTalentRuneCompose OnGenData(TDTalentRuneCompose data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "items", 1 },
			{ "condition", 2 }
		};
	}
}
