using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulMood
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetInt(rowOffset, 0);

	public int moodLevel => TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetInt(rowOffset, 1);

	public int systemId => TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString moodName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_mood", TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString moodDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_mood", TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetVString(rowOffset, 4));

	public int moodModifier => TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] iconBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] iconEmoji => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] iconArrow => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDGameEventsCulMood left, TDGameEventsCulMood right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulMood left, TDGameEventsCulMood right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulMood? left, TDGameEventsCulMood? right)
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

	public static bool operator !=(TDGameEventsCulMood? left, TDGameEventsCulMood? right)
	{
		return !(left == right);
	}
}
