using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulAssist
{
	public int rowOffset;

	public int assistId => TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetInstance().GetInt(rowOffset, 1);

	public int assisttype => TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString unlockdesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_assist", TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetInstance().GetVString(rowOffset, 3));

	public int unlockrule => TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDGameEventsCulAssist left, TDGameEventsCulAssist right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulAssist left, TDGameEventsCulAssist right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulAssist? left, TDGameEventsCulAssist? right)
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

	public static bool operator !=(TDGameEventsCulAssist? left, TDGameEventsCulAssist? right)
	{
		return !(left == right);
	}
}
