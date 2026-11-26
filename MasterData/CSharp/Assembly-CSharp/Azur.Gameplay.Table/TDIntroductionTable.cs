using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDIntroductionTable : TDBaseTable<TDIntroductionTable, TDIntroduction, int>
{
	private Dictionary<int, List<TDIntroduction>> cacheByGroup;

	protected override string tableName => "introduction";

	protected override string fingerprint => "e4da4d702ddc004ff6d0aa8978f61c33";

	public IReadOnlyList<TDIntroduction> GetTDIntroductions(int groupID)
	{
		if (cacheByGroup == null)
		{
			TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().EnsureDataParsed();
			cacheByGroup = new Dictionary<int, List<TDIntroduction>>(TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().count);
			foreach (KeyValuePair<int, TDIntroduction> item in TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance())
			{
				if (!cacheByGroup.TryGetValue(item.Value.groupId, out var value))
				{
					value = new List<TDIntroduction>();
					cacheByGroup.Add(item.Value.groupId, value);
				}
				value.Add(item.Value);
			}
		}
		if (cacheByGroup.ContainsKey(groupID))
		{
			return cacheByGroup.get_Item(groupID);
		}
		return null;
	}

	protected override TDIntroduction OnGenData(TDIntroduction data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "page", 2 },
			{ "title", 3 },
			{ "content", 4 },
			{ "picture", 5 },
			{ "isPictureIntroduction", 6 }
		};
	}
}
