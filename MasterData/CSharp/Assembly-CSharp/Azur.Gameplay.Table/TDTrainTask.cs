using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTrainTask
{
	public int rowOffset;

	public int taskid => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 0);

	public int dungeonId => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 1);

	public int taskType => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 2);

	public string passReward => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString passRewardVStr => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 3);

	public string unlockCondition => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString unlockConditionVStr => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString taskName => Singleton<TableMgr>.Instance.GetLangStr("train_task", TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 5));

	public int sortId => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString dec => Singleton<TableMgr>.Instance.GetLangStr("train_task", TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 7));

	public int groupType => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> showTeamInterim => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 9));

	public int heroId => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 10);

	public int unlockDefault => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 11);

	public string[] heroBigPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 12));

	public string[] heroBigbg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 13));

	public int timelimit => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 14);

	public string[] heroTittlePic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 15));

	public string heroTittleColor => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString heroTittleColorVStr => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 16);

	public string[] bg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 17));

	public string[] pic1 => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 18));

	public string[] pic2 => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 19));

	public string[] pic3 => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 20));

	public List<float> pic2Param => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 21));

	public string subname => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString subnameVStr => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetVString(rowOffset, 22);

	public int sex => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 23);

	public int leadgroup => TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance().GetInt(rowOffset, 24);

	public static bool operator ==(TDTrainTask left, TDTrainTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTrainTask left, TDTrainTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTrainTask? left, TDTrainTask? right)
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

	public static bool operator !=(TDTrainTask? left, TDTrainTask? right)
	{
		return !(left == right);
	}
}
