using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDEventHerotrial
{
	public int rowOffset;

	public int id => TDBaseTable<TDEventHerotrialTable, TDEventHerotrial, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString eventName => Singleton<TableMgr>.Instance.GetLangStr("event_herotrial", TDBaseTable<TDEventHerotrialTable, TDEventHerotrial, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> trailId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEventHerotrialTable, TDEventHerotrial, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDEventHerotrial left, TDEventHerotrial right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEventHerotrial left, TDEventHerotrial right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEventHerotrial? left, TDEventHerotrial? right)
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

	public static bool operator !=(TDEventHerotrial? left, TDEventHerotrial? right)
	{
		return !(left == right);
	}
}
