using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CaveRaidInfo : UnchartedGroupItemInfo
{
	public ConfigDataMountainInfo config;

	public List<CaveRaidChapterInfo> chapterList = new List<CaveRaidChapterInfo>();

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_Mountain;

	public override int id => config.ID;

	public override string name => config.Name;

	public override int level => config.Level;

	public int maxLevel => config.MaxLevel;

	public int dangerLevel => config.DangerLevel;

	public override int energyCost => 0;

	public void Init(ConfigDataMountainInfo _1)
	{
		config = _1;
		int num = _1.StartChapterId;
		int num2 = 0;
		while (true)
		{
			bool flag = false;
			for (int i = 0; i < chapterList.Count; i++)
			{
				if (chapterList.get_Item(i).id == num)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
			ConfigDataMountainChapterInfo configDataMountainChapterInfo = ConfigDataLoader.Instance.GetConfigDataMountainChapterInfo(num);
			if (configDataMountainChapterInfo == null)
			{
				break;
			}
			CaveRaidChapterInfo caveRaidChapterInfo = new CaveRaidChapterInfo();
			caveRaidChapterInfo.Init(configDataMountainChapterInfo, num2);
			num2++;
			chapterList.Add(caveRaidChapterInfo);
			num = configDataMountainChapterInfo.Next;
		}
		if (chapterList.Count > 0)
		{
			chapterList.get_Item(chapterList.Count - 1).isLast = true;
		}
	}

	public override void UpdateState(List<int> _1)
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		isOpened = true;
		isUnlocked = projectUPlayerContext.GamePlayer._0024VdD() >= config.Level;
		isCompleted = true;
	}

	public void UpdateState(List<MountainNodeInfo> _1)
	{
		int num = 0;
		foreach (CaveRaidChapterInfo chapter in chapterList)
		{
			foreach (CaveRaidNodeInfo nodeInfo in chapter.nodeInfoList)
			{
				if (num < _1.Count)
				{
					nodeInfo.SetInfo(_1.get_Item(num));
					num++;
				}
			}
		}
	}

	public bool TryGetChapterByIndex(int _1, bool _1, out CaveRaidChapterInfo _1, out int _1, out bool _1)
	{
		_1 = false;
		for (int i = 0; i < chapterList.Count; i++)
		{
			CaveRaidChapterInfo caveRaidChapterInfo = chapterList.get_Item(i);
			if (_1 < caveRaidChapterInfo.nodeInfoList.Count)
			{
				if (_1 && caveRaidChapterInfo.nodeInfoList.get_Item(_1).nodeType != MountainNodeType.MountainNodeType_Battle)
				{
					_1--;
					_1 = true;
					if (_1 < 0)
					{
						_1 = chapterList.get_Item(i - 1);
						_1 = _1.nodeInfoList.Count - 1;
					}
					else
					{
						_1 = caveRaidChapterInfo;
					}
				}
				else
				{
					_1 = _1;
					_1 = caveRaidChapterInfo;
				}
				return true;
			}
			_1 -= caveRaidChapterInfo.nodeInfoList.Count;
		}
		if (_1)
		{
			_1 = chapterList.get_Item(chapterList.Count - 1);
			_1 = _1.nodeInfoList.Count - 1;
			_1 = true;
			return true;
		}
		_1 = null;
		_1 = 0;
		return false;
	}
}
