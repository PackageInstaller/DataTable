using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBattleTag
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("battle_tag", TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("battle_tag", TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance().GetVString(rowOffset, 3));

	public string color => TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString colorVStr => TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance().GetVString(rowOffset, 4);

	public string[] battle => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDBattleTag left, TDBattleTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleTag left, TDBattleTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleTag? left, TDBattleTag? right)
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

	public static bool operator !=(TDBattleTag? left, TDBattleTag? right)
	{
		return !(left == right);
	}
}
