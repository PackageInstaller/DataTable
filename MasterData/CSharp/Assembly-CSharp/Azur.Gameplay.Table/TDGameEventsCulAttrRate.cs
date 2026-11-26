using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulAttrRate
{
	public int rowOffset;

	public int iD => TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetInt(rowOffset, 0);

	public int rating => TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetInt(rowOffset, 1);

	public int eventid => TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetInt(rowOffset, 2);

	public int needAttr => TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString ratingText => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_attrRate", TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetVString(rowOffset, 4));

	public int aCBonus => TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetInt(rowOffset, 5);

	public int aCJian => TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetInt(rowOffset, 6);

	public int finalscore => TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDGameEventsCulAttrRate left, TDGameEventsCulAttrRate right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulAttrRate left, TDGameEventsCulAttrRate right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulAttrRate? left, TDGameEventsCulAttrRate? right)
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

	public static bool operator !=(TDGameEventsCulAttrRate? left, TDGameEventsCulAttrRate? right)
	{
		return !(left == right);
	}
}
