using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTask
{
	public int rowOffset;

	public IReadOnlyDictionary<int, List<AttScale>> GetGroup2AttScaleDict
	{
		get
		{
			if (Singleton<TableMgr>.Instance.GetAttrScale(rowOffset, out var dict))
			{
				return dict;
			}
			dict = new Dictionary<int, List<AttScale>>();
			foreach (List<int> item2 in difficultIndex)
			{
				if (item2.Count % 2 == 0 || item2.Count < 3)
				{
					MJLog.LogError("[任务创建的怪物组difficultIndex格式配置有误][任务id：{0}]", id, ELogModule.Config);
					continue;
				}
				List<AttScale> list = new List<AttScale>();
				for (int i = 1; i < item2.Count - 1; i += 2)
				{
					AttScale item = new AttScale
					{
						id = item2.get_Item(i),
						scale = item2.get_Item(i + 1)
					};
					list.Add(item);
				}
				dict.Add(item2.get_Item(0), list);
			}
			return dict;
		}
	}

	public int id => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 1);

	public int tabType => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 2);

	public string unlockcondition => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockconditionVStr => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 3);

	public int filter => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 4);

	public int autoAccept => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 5);

	public int newShow => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 6);

	public int canRepeat => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("task", TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("task", TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 9));

	public string taskReward => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString taskRewardVStr => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 10);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 11));

	public int worldShow => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 12);

	public int mapShow => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 13);

	public int levelParameter => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 14);

	public List<List<int>> difficultIndex => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetVString(rowOffset, 15));

	public int isReviewMode_tishen => TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().GetInt(rowOffset, 16);

	public List<List<string>> GetUnlockCondition()
	{
		return Singleton<TableMgr>.Instance.GetListListStr(unlockconditionVStr);
	}

	public static bool operator ==(TDTask left, TDTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTask left, TDTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTask? left, TDTask? right)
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

	public static bool operator !=(TDTask? left, TDTask? right)
	{
		return !(left == right);
	}
}
