using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSituationTab
{
	public int rowOffset;

	public int areaId => TDBaseTable<TDSituationTabTable, TDSituationTab, int>.GetInstance().GetInt(rowOffset, 0);

	public int tabId => TDBaseTable<TDSituationTabTable, TDSituationTab, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString tabName => Singleton<TableMgr>.Instance.GetLangStr("situation_tab", TDBaseTable<TDSituationTabTable, TDSituationTab, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] tabIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSituationTabTable, TDSituationTab, int>.GetInstance().GetVString(rowOffset, 3));

	public int number => TDBaseTable<TDSituationTabTable, TDSituationTab, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDSituationTab left, TDSituationTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSituationTab left, TDSituationTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSituationTab? left, TDSituationTab? right)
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

	public static bool operator !=(TDSituationTab? left, TDSituationTab? right)
	{
		return !(left == right);
	}
}
