using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDEggAffix
{
	public int rowOffset;

	public int id => TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("egg_affix", TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetVString(rowOffset, 1));

	public int affixtype => TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString affixname => Singleton<TableMgr>.Instance.GetLangStr("egg_affix", TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString affixtxt => Singleton<TableMgr>.Instance.GetLangStr("egg_affix", TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetVString(rowOffset, 4));

	public int type => TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetInt(rowOffset, 5);

	public int effectvalue1 => TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetInt(rowOffset, 6);

	public List<List<int>> effectvalue2 => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetVString(rowOffset, 7));

	public int mutexgroup => TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetInt(rowOffset, 8);

	public string[] affixicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDEggAffix left, TDEggAffix right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEggAffix left, TDEggAffix right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEggAffix? left, TDEggAffix? right)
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

	public static bool operator !=(TDEggAffix? left, TDEggAffix? right)
	{
		return !(left == right);
	}
}
