using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulCredit
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulCreditTable, TDGameEventsCulCredit, int>.GetInstance().GetInt(rowOffset, 0);

	public int eventsid => TDBaseTable<TDGameEventsCulCreditTable, TDGameEventsCulCredit, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_credit", TDBaseTable<TDGameEventsCulCreditTable, TDGameEventsCulCredit, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDGameEventsCulCredit left, TDGameEventsCulCredit right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulCredit left, TDGameEventsCulCredit right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulCredit? left, TDGameEventsCulCredit? right)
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

	public static bool operator !=(TDGameEventsCulCredit? left, TDGameEventsCulCredit? right)
	{
		return !(left == right);
	}
}
