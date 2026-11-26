using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventIntegral
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetInt(rowOffset, 0);

	public int eventid => TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_event_integral", TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetVString(rowOffset, 2));

	public string _note => TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString _noteVStr => TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetVString(rowOffset, 3);

	public int currencyid => TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetInt(rowOffset, 4);

	public int daynum => TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetInt(rowOffset, 5);

	public int intelgralmax => TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDGameEventIntegral left, TDGameEventIntegral right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventIntegral left, TDGameEventIntegral right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventIntegral? left, TDGameEventIntegral? right)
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

	public static bool operator !=(TDGameEventIntegral? left, TDGameEventIntegral? right)
	{
		return !(left == right);
	}
}
