using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDComplainEntry
{
	public int rowOffset;

	public int id => TDBaseTable<TDComplainEntryTable, TDComplainEntry, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString entryName => Singleton<TableMgr>.Instance.GetLangStr("complain_entry", TDBaseTable<TDComplainEntryTable, TDComplainEntry, int>.GetInstance().GetVString(rowOffset, 1));

	public int entryType => TDBaseTable<TDComplainEntryTable, TDComplainEntry, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDComplainEntry left, TDComplainEntry right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDComplainEntry left, TDComplainEntry right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDComplainEntry? left, TDComplainEntry? right)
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

	public static bool operator !=(TDComplainEntry? left, TDComplainEntry? right)
	{
		return !(left == right);
	}
}
