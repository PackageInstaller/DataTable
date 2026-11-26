using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuffCount
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuffCountTable, TDHomeBuffCount, int>.GetInstance().GetInt(rowOffset, 0);

	public int buffId => TDBaseTable<TDHomeBuffCountTable, TDHomeBuffCount, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> condition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuffCountTable, TDHomeBuffCount, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("home_buff_count", TDBaseTable<TDHomeBuffCountTable, TDHomeBuffCount, int>.GetInstance().GetVString(rowOffset, 3));

	public int type => TDBaseTable<TDHomeBuffCountTable, TDHomeBuffCount, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDHomeBuffCount left, TDHomeBuffCount right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuffCount left, TDHomeBuffCount right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuffCount? left, TDHomeBuffCount? right)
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

	public static bool operator !=(TDHomeBuffCount? left, TDHomeBuffCount? right)
	{
		return !(left == right);
	}
}
