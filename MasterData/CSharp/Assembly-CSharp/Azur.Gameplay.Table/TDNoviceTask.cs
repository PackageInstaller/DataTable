using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDNoviceTask
{
	public int rowOffset;

	public int id => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetInt(rowOffset, 1);

	public int orderId => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("novice_task", TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("novice_task", TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 4));

	public string reward => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardVStr => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 5);

	public string rewardShow => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString rewardShowVStr => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 6);

	public int param => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetInt(rowOffset, 7);

	public string finishCondition => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString finishConditionVStr => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetVString(rowOffset, 8);

	public int systemJump => TDBaseTable<TDNoviceTaskTable, TDNoviceTask, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDNoviceTask left, TDNoviceTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNoviceTask left, TDNoviceTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNoviceTask? left, TDNoviceTask? right)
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

	public static bool operator !=(TDNoviceTask? left, TDNoviceTask? right)
	{
		return !(left == right);
	}
}
