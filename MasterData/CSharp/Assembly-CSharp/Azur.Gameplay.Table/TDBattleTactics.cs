using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBattleTactics
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleTacticsTable, TDBattleTactics, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("battle_tactics", TDBaseTable<TDBattleTacticsTable, TDBattleTactics, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString content => Singleton<TableMgr>.Instance.GetLangStr("battle_tactics", TDBaseTable<TDBattleTacticsTable, TDBattleTactics, int>.GetInstance().GetVString(rowOffset, 2));

	public string _ => TDBaseTable<TDBattleTacticsTable, TDBattleTactics, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString _VStr => TDBaseTable<TDBattleTacticsTable, TDBattleTactics, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDBattleTactics left, TDBattleTactics right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleTactics left, TDBattleTactics right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleTactics? left, TDBattleTactics? right)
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

	public static bool operator !=(TDBattleTactics? left, TDBattleTactics? right)
	{
		return !(left == right);
	}
}
