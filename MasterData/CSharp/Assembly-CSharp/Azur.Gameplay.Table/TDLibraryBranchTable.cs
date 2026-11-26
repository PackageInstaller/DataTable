using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDLibraryBranchTable : TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>
{
	protected override string tableName => "library_branch";

	protected override string fingerprint => "283cfca8053d2fdcf5aad9ff22dfbec3";

	public static List<int> GetBranchIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDLibraryBranch> item in TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>.GetInstance())
		{
			list.Add(item.Value.id);
		}
		list.Sort();
		return list;
	}

	protected override TDLibraryBranch OnGenData(TDLibraryBranch data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "seriesId", 2 }
		};
	}
}
