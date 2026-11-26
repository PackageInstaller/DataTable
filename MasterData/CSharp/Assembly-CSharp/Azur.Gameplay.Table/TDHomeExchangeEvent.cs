using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeExchangeEvent
{
	public int rowOffset;

	public int eventId => TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> eventUnlock => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString eventDesc => Singleton<TableMgr>.Instance.GetLangStr("home_exchange_event", TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString eventForeshowDesc => Singleton<TableMgr>.Instance.GetLangStr("home_exchange_event", TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> priceIncreaseTag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDHomeExchangeEvent left, TDHomeExchangeEvent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeExchangeEvent left, TDHomeExchangeEvent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeExchangeEvent? left, TDHomeExchangeEvent? right)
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

	public static bool operator !=(TDHomeExchangeEvent? left, TDHomeExchangeEvent? right)
	{
		return !(left == right);
	}
}
