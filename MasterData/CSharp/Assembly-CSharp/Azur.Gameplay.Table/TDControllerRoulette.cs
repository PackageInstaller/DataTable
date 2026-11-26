using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDControllerRoulette
{
	public int rowOffset;

	public int id => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetInt(rowOffset, 0);

	public int owner_roulette => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("controller_roulette", TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetVString(rowOffset, 4));

	public string shortcut_key => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString shortcut_keyVStr => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetVString(rowOffset, 5);

	public string target_page => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString target_pageVStr => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetVString(rowOffset, 6);

	public int default_wheel_slot => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetInt(rowOffset, 7);

	public int system_enum => TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDControllerRoulette left, TDControllerRoulette right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDControllerRoulette left, TDControllerRoulette right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDControllerRoulette? left, TDControllerRoulette? right)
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

	public static bool operator !=(TDControllerRoulette? left, TDControllerRoulette? right)
	{
		return !(left == right);
	}
}
