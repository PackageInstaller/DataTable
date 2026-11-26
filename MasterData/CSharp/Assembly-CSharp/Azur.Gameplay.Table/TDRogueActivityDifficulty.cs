using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Table;

public struct TDRogueActivityDifficulty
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
					MJLog.LogError("[RogueActivityDifficulty表难度系数配置错误][难度组id：{0}][层数：{1}][enemyGroupId:{2}]", difficultygather, levelnum, item2.get_Item(0), ELogModule.Config);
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

	public int id => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 0);

	public int difficultygather => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 1);

	public int levelnum => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 2);

	public int enemylevel => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> difficultIndex => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> difficultIndexAlly => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetVString(rowOffset, 5));

	public int integral => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 6);

	public int commoncarpweight => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 7);

	public int rarecarpweight => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 8);

	public int epiccarpweight => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 9);

	public int skillPoint => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetInt(rowOffset, 10);

	public string levelDrop => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString levelDropVStr => TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().GetVString(rowOffset, 11);

	public static bool operator ==(TDRogueActivityDifficulty left, TDRogueActivityDifficulty right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueActivityDifficulty left, TDRogueActivityDifficulty right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueActivityDifficulty? left, TDRogueActivityDifficulty? right)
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

	public static bool operator !=(TDRogueActivityDifficulty? left, TDRogueActivityDifficulty? right)
	{
		return !(left == right);
	}
}
