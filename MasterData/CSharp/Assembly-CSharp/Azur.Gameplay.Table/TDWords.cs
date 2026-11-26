using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWords
{
	public int rowOffset;

	public string title => TDBaseTable<TDWordsTable, TDWords, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString titleVStr => TDBaseTable<TDWordsTable, TDWords, VString>.GetInstance().GetVString(rowOffset, 0);

	public string type => TDBaseTable<TDWordsTable, TDWords, VString>.GetInstance().GetVString(rowOffset, 1).value;

	public VString typeVStr => TDBaseTable<TDWordsTable, TDWords, VString>.GetInstance().GetVString(rowOffset, 1);

	public LangString words => Singleton<TableMgr>.Instance.GetLangStr("words", TDBaseTable<TDWordsTable, TDWords, VString>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDWords left, TDWords right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWords left, TDWords right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWords? left, TDWords? right)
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

	public static bool operator !=(TDWords? left, TDWords? right)
	{
		return !(left == right);
	}
}
