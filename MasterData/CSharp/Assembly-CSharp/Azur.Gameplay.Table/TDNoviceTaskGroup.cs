using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDNoviceTaskGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public bool canAcceptEarly => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetBool(rowOffset, 2);

	public string unlockContidion => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockContidionVStr => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetVString(rowOffset, 3);

	public List<LangString> lockTips => Singleton<TableMgr>.Instance.GetListLangStr("novice_task_group", TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public int exId => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("novice_task_group", TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("novice_task_group", TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetVString(rowOffset, 7));

	public string reward => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString rewardVStr => TDBaseTable<TDNoviceTaskGroupTable, TDNoviceTaskGroup, int>.GetInstance().GetVString(rowOffset, 8);

	public static bool operator ==(TDNoviceTaskGroup left, TDNoviceTaskGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNoviceTaskGroup left, TDNoviceTaskGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNoviceTaskGroup? left, TDNoviceTaskGroup? right)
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

	public static bool operator !=(TDNoviceTaskGroup? left, TDNoviceTaskGroup? right)
	{
		return !(left == right);
	}
}
