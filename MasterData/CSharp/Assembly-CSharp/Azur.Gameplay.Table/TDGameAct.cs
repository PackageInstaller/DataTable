using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameAct
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_act", TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_act", TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 2));

	public int type => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetInt(rowOffset, 3);

	public int timeType => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetInt(rowOffset, 4);

	public string joinStart => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString joinStartVStr => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 5);

	public string joinDuration => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString joinDurationVStr => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 6);

	public List<int> condition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 7));

	public int sort => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetInt(rowOffset, 8);

	public string value => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString valueVStr => TDBaseTable<TDGameActTable, TDGameAct, int>.GetInstance().GetVString(rowOffset, 9);

	public static bool operator ==(TDGameAct left, TDGameAct right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameAct left, TDGameAct right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameAct? left, TDGameAct? right)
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

	public static bool operator !=(TDGameAct? left, TDGameAct? right)
	{
		return !(left == right);
	}
}
