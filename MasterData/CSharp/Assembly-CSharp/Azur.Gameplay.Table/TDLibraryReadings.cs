using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDLibraryReadings
{
	public int rowOffset;

	public int id => TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString subTitle => Singleton<TableMgr>.Instance.GetLangStr("library_readings", TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString chapter => Singleton<TableMgr>.Instance.GetLangStr("library_readings", TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] chapterIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString detail => Singleton<TableMgr>.Instance.GetLangStr("library_readings", TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString author => Singleton<TableMgr>.Instance.GetLangStr("library_readings", TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDLibraryReadings left, TDLibraryReadings right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDLibraryReadings left, TDLibraryReadings right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDLibraryReadings? left, TDLibraryReadings? right)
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

	public static bool operator !=(TDLibraryReadings? left, TDLibraryReadings? right)
	{
		return !(left == right);
	}
}
