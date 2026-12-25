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

	public void Init(ConfigDataMountainInfo p1)
	{
		config = p1;
		int num = p1.StartChapterId;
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

	public override void UpdateState(List<int> p1)
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		isOpened = true;
		isUnlocked = projectUPlayerContext.GamePlayer._0024wjD() >= config.Level;
		isCompleted = true;
	}

	public void UpdateState(List<MountainNodeInfo> p1)
	{
		int num = 0;
		foreach (CaveRaidChapterInfo chapter in chapterList)
		{
			foreach (CaveRaidNodeInfo nodeInfo in chapter.nodeInfoList)
			{
				if (num < p1.Count)
				{
					nodeInfo.SetInfo(p1.get_Item(num));
					num++;
				}
			}
		}
	}

	public bool TryGetChapterByIndex(int p1, bool p2, out CaveRaidChapterInfo p3, out int p4, out bool p5)
	{
		p5 = false;
		for (int i = 0; i < chapterList.Count; i++)
		{
			CaveRaidChapterInfo caveRaidChapterInfo = chapterList.get_Item(i);
			if (p1 < caveRaidChapterInfo.nodeInfoList.Count)
			{
				if (p2 && caveRaidChapterInfo.nodeInfoList.get_Item(p1).nodeType != MountainNodeType.MountainNodeType_Battle)
				{
					p4 = p1 - 1;
					p5 = true;
					if (p4 < 0)
					{
						p3 = chapterList.get_Item(i - 1);
						p4 = p3.nodeInfoList.Count - 1;
					}
					else
					{
						p3 = caveRaidChapterInfo;
					}
				}
				else
				{
					p4 = p1;
					p3 = caveRaidChapterInfo;
				}
				return true;
			}
			p1 -= caveRaidChapterInfo.nodeInfoList.Count;
		}
		if (p2)
		{
			p3 = chapterList.get_Item(chapterList.Count - 1);
			p4 = p3.nodeInfoList.Count - 1;
			p5 = true;
			return true;
		}
		p3 = null;
		p4 = 0;
		return false;
	}
}
