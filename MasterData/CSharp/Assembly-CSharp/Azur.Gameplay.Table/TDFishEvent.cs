using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFishEvent
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("fish_event", TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetVString(rowOffset, 1));

	public int limit => TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetInt(rowOffset, 3);

	public int perId => TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetInt(rowOffset, 4);

	public string reward => TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardVStr => TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetVString(rowOffset, 5);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("fish_event", TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetVString(rowOffset, 7));

	public int param => TDBaseTable<TDFishEventTable, TDFishEvent, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDFishEvent left, TDFishEvent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishEvent left, TDFishEvent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishEvent? left, TDFishEvent? right)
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

	public static bool operator !=(TDFishEvent? left, TDFishEvent? right)
	{
		return !(left == right);
	}
}
