using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGroups
{
	public int rowOffset;

	public int id => TDBaseTable<TDGroupsTable, TDGroups, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("groups", TDBaseTable<TDGroupsTable, TDGroups, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGroupsTable, TDGroups, int>.GetInstance().GetVString(rowOffset, 2));

	public int reputation => TDBaseTable<TDGroupsTable, TDGroups, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] orderIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGroupsTable, TDGroups, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] reputationTabIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGroupsTable, TDGroups, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDGroups left, TDGroups right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGroups left, TDGroups right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGroups? left, TDGroups? right)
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

	public static bool operator !=(TDGroups? left, TDGroups? right)
	{
		return !(left == right);
	}
}
