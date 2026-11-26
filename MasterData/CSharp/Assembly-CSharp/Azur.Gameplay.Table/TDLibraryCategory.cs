using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDLibraryCategory
{
	public int rowOffset;

	public int id => TDBaseTable<TDLibraryCategoryTable, TDLibraryCategory, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("library_category", TDBaseTable<TDLibraryCategoryTable, TDLibraryCategory, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDLibraryCategory left, TDLibraryCategory right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDLibraryCategory left, TDLibraryCategory right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDLibraryCategory? left, TDLibraryCategory? right)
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

	public static bool operator !=(TDLibraryCategory? left, TDLibraryCategory? right)
	{
		return !(left == right);
	}
}
