using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAbbysMode
{
	public int rowOffset;

	public int id => TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("abbys_mode", TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetVString(rowOffset, 2));

	public string condition => TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString conditionVStr => TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetVString(rowOffset, 3);

	public List<int> level => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetVString(rowOffset, 4));

	public int reward => TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] enterPerform => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDAbbysMode left, TDAbbysMode right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAbbysMode left, TDAbbysMode right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAbbysMode? left, TDAbbysMode? right)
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

	public static bool operator !=(TDAbbysMode? left, TDAbbysMode? right)
	{
		return !(left == right);
	}
}
