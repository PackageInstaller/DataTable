using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrustRewardchance
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustRewardchanceTable, TDDungeonEntrustRewardchance, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust_rewardchance", TDBaseTable<TDDungeonEntrustRewardchanceTable, TDDungeonEntrustRewardchance, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDDungeonEntrustRewardchance left, TDDungeonEntrustRewardchance right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrustRewardchance left, TDDungeonEntrustRewardchance right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrustRewardchance? left, TDDungeonEntrustRewardchance? right)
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

	public static bool operator !=(TDDungeonEntrustRewardchance? left, TDDungeonEntrustRewardchance? right)
	{
		return !(left == right);
	}
}
