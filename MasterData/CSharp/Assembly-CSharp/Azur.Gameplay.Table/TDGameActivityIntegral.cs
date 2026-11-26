using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameActivityIntegral
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_activity_integral", TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>.GetInstance().GetVString(rowOffset, 1));

	public string _note => TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString _noteVStr => TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>.GetInstance().GetVString(rowOffset, 2);

	public int currencyid => TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>.GetInstance().GetInt(rowOffset, 3);

	public int daynum => TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>.GetInstance().GetInt(rowOffset, 4);

	public int intelgralmax => TDBaseTable<TDGameActivityIntegralTable, TDGameActivityIntegral, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDGameActivityIntegral left, TDGameActivityIntegral right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameActivityIntegral left, TDGameActivityIntegral right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameActivityIntegral? left, TDGameActivityIntegral? right)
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

	public static bool operator !=(TDGameActivityIntegral? left, TDGameActivityIntegral? right)
	{
		return !(left == right);
	}
}
