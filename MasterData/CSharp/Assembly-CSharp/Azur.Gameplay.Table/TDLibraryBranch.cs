using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDLibraryBranch
{
	public int rowOffset;

	public int id => TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("library_branch", TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> seriesId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDLibraryBranch left, TDLibraryBranch right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDLibraryBranch left, TDLibraryBranch right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDLibraryBranch? left, TDLibraryBranch? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDLibraryBranch? left, TDLibraryBranch? right)
	{
		return !(left == right);
	}
}
