using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRepeatEventLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int group => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int preLevel => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int preLevelDiff => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public int type => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] iconNum => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 5));

	public int firstDrop => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 6);

	public string firstDropShow => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString firstDropShowVStr => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 7);

	public int fightLimitNum => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 8);

	public int isRankOpen => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 9);

	public int normalDungeonId => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 10);

	public LangString normalName => Singleton<TableMgr>.Instance.GetLangStr("repeat_event_level", TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString normalDesc => Singleton<TableMgr>.Instance.GetLangStr("repeat_event_level", TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 12));

	public int normalExtraDropNum => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 13);

	public int normalExtraDrop => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 14);

	public string normalExtraDropShow => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString normalExtraDropShowVStr => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 15);

	public int isFreeChestNormal => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 16);

	public int isHardOpen => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 17);

	public int hardDungeonId => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 18);

	public LangString hardName => Singleton<TableMgr>.Instance.GetLangStr("repeat_event_level", TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 19));

	public LangString hardDesc => Singleton<TableMgr>.Instance.GetLangStr("repeat_event_level", TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 20));

	public int hardExtraDropNum => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 21);

	public int hardExtraDrop => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 22);

	public string hardExtraDropShow => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString hardExtraDropShowVStr => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetVString(rowOffset, 23);

	public int isFreeChestHard => TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance().GetInt(rowOffset, 24);

	public static bool operator ==(TDRepeatEventLevel left, TDRepeatEventLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRepeatEventLevel left, TDRepeatEventLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRepeatEventLevel? left, TDRepeatEventLevel? right)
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

	public static bool operator !=(TDRepeatEventLevel? left, TDRepeatEventLevel? right)
	{
		return !(left == right);
	}
}
