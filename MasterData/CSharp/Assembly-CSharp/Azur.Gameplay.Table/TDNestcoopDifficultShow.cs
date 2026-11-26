using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDNestcoopDifficultShow
{
	public int rowOffset;

	public int id => TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("nestcoop_difficult_show", TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetVString(rowOffset, 1));

	public string color => TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString colorVStr => TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] bgIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString rewardwords => Singleton<TableMgr>.Instance.GetLangStr("nestcoop_difficult_show", TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString name2 => Singleton<TableMgr>.Instance.GetLangStr("nestcoop_difficult_show", TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> bossfilter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDNestcoopDifficultShow left, TDNestcoopDifficultShow right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNestcoopDifficultShow left, TDNestcoopDifficultShow right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNestcoopDifficultShow? left, TDNestcoopDifficultShow? right)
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

	public static bool operator !=(TDNestcoopDifficultShow? left, TDNestcoopDifficultShow? right)
	{
		return !(left == right);
	}
}
