using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsDoubleDrop
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_double_drop", TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> entrustTypeid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> materialTypeid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().GetVString(rowOffset, 3));

	public int upTime => TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().GetInt(rowOffset, 4);

	public int param => TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDGameEventsDoubleDrop left, TDGameEventsDoubleDrop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsDoubleDrop left, TDGameEventsDoubleDrop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsDoubleDrop? left, TDGameEventsDoubleDrop? right)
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

	public static bool operator !=(TDGameEventsDoubleDrop? left, TDGameEventsDoubleDrop? right)
	{
		return !(left == right);
	}
}
