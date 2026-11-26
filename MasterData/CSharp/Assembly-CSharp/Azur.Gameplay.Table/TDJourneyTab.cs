using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDJourneyTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("journey_tab", TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 1));

	public int isRequired => TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetInt(rowOffset, 2);

	public int sort => TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetInt(rowOffset, 3);

	public string unlockCondition => TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString unlockConditionVStr => TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("journey_tab", TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] unlockIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] tabIconSelect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] tabIconNotSelect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 8));

	public string color => TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString colorVStr => TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 9);

	public string[] stageUnlockIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().GetVString(rowOffset, 10));

	public static bool operator ==(TDJourneyTab left, TDJourneyTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDJourneyTab left, TDJourneyTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDJourneyTab? left, TDJourneyTab? right)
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

	public static bool operator !=(TDJourneyTab? left, TDJourneyTab? right)
	{
		return !(left == right);
	}
}
