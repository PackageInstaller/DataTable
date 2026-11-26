using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAbbysBuff
{
	public int rowOffset;

	public int id => TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("abbys_buff", TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString simpleDesc1 => Singleton<TableMgr>.Instance.GetLangStr("abbys_buff", TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString simpleDesc2 => Singleton<TableMgr>.Instance.GetLangStr("abbys_buff", TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetInstance().GetVString(rowOffset, 4));

	public int buffid => TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetInstance().GetInt(rowOffset, 5);

	public int monsterbuffid => TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDAbbysBuff left, TDAbbysBuff right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAbbysBuff left, TDAbbysBuff right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAbbysBuff? left, TDAbbysBuff? right)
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

	public static bool operator !=(TDAbbysBuff? left, TDAbbysBuff? right)
	{
		return !(left == right);
	}
}
