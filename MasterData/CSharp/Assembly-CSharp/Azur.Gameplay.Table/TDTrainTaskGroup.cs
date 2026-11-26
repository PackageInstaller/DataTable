using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTrainTaskGroup
{
	public int rowOffset;

	public int taskId => TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString trainTaskName => Singleton<TableMgr>.Instance.GetLangStr("train_task_group", TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int groupId => TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public string imgPath => TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString imgPathVStr => TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDTrainTaskGroup left, TDTrainTaskGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTrainTaskGroup left, TDTrainTaskGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTrainTaskGroup? left, TDTrainTaskGroup? right)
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

	public static bool operator !=(TDTrainTaskGroup? left, TDTrainTaskGroup? right)
	{
		return !(left == right);
	}
}
