using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class JianghuSweepItemInfo
{
	private List<int> m_storyList = new List<int>();

	private Dictionary<int, ItemInfo> m_itemInfoDic = new Dictionary<int, ItemInfo>();

	private Dictionary<int, List<int>> m_unlockLevelIdDic = new Dictionary<int, List<int>>();

	public int ItemId { get; set; }

	public bool IsRare => SweepGroupIndex > 0;

	public int SweepGroupIndex { get; set; }

	public List<int> StoryList => m_storyList;

	public virtual int Energy
	{
		get
		{
			if (m_storyList == null || m_storyList.Count == 0)
			{
				return 0;
			}
			return GameStaticVar.gamePlayer._0024oPD()?.GetSweepNormalLevelNeedEnergy(m_storyList.get_Item(0)) ?? 0;
		}
	}

	public virtual CliqueChallengeCliqueType CliqueType
	{
		get
		{
			if (m_storyList == null || m_storyList.Count == 0)
			{
				return CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow;
			}
			return (CliqueChallengeCliqueType)(ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(m_storyList.ToList().get_Item(0))?.ID ?? 0);
		}
	}

	public JianghuSweepItemInfo()
	{
	}

	public JianghuSweepItemInfo(int p1, ItemInfo p2)
	{
		ItemId = p2.ItemId;
		if (!m_storyList.Contains(p1))
		{
			m_storyList.Add(p1);
		}
		m_itemInfoDic.set_Item(p1, p2);
	}

	public void AddSweepInfo(int p1, ItemInfo p2)
	{
		if (ItemId == p2.ItemId)
		{
			if (!m_storyList.Contains(p1))
			{
				m_storyList.Add(p1);
			}
			m_itemInfoDic.set_Item(p1, p2);
		}
	}

	public void AddUnlockLevel(int p1, int p2)
	{
		if (!m_unlockLevelIdDic.ContainsKey(p1))
		{
			m_unlockLevelIdDic.set_Item(p1, new List<int>());
		}
		m_unlockLevelIdDic.get_Item(p1).Add(p2);
	}

	public virtual int GetCurStoryLevelItemCount()
	{
		int num = 0;
		foreach (int story in m_storyList)
		{
			ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(story);
			int num2 = JianghuPracticeUtil.GetCurStoryLevelId(story, CliqueChallengeMode.CliqueChallengeMode_Normal);
			if (num2 == 0 && configDataCliqueChallengeCliqueInfo.CanPassFirstLevel)
			{
				List<int> levelListByStoryId = JianghuPracticeUtil.GetLevelListByStoryId(story, CliqueChallengeMode.CliqueChallengeMode_Normal);
				num2 = ((levelListByStoryId != null && levelListByStoryId.Count > 0) ? levelListByStoryId.get_Item(0) : 0);
			}
			List<ItemInfo> list = null;
			switch (configDataCliqueChallengeCliqueInfo.SweepType)
			{
			case 1:
				list = JianghuPracticeUtil.GetSweepItemByLevelId(num2);
				break;
			case 2:
				list = JianghuPracticeUtil.GetCollectItemByLevelId(num2);
				break;
			case 3:
				list = JianghuPracticeUtil.GetCollectItemByLevelId(num2);
				break;
			}
			if (list == null)
			{
				continue;
			}
			foreach (ItemInfo item in list)
			{
				if (item.ItemId == ItemId)
				{
					num += item.Count;
				}
			}
		}
		if (num > 0)
		{
			return num;
		}
		return -1;
	}

	public int GetNextUnlockLevel(int p1)
	{
		if (!m_storyList.Contains(p1) || !m_itemInfoDic.ContainsKey(p1))
		{
			return -1;
		}
		m_unlockLevelIdDic.get_Item(p1).Sort();
		int num = JianghuPracticeUtil.GetCurStoryLevelId(p1, CliqueChallengeMode.CliqueChallengeMode_Normal);
		if (num == 0 && ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1).CanPassFirstLevel)
		{
			List<int> levelListByStoryId = JianghuPracticeUtil.GetLevelListByStoryId(p1, CliqueChallengeMode.CliqueChallengeMode_Normal);
			num = ((levelListByStoryId != null && levelListByStoryId.Count > 0) ? levelListByStoryId.get_Item(0) : 0);
		}
		foreach (int item in m_unlockLevelIdDic.get_Item(p1))
		{
			if (item > num)
			{
				return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item).UILevel;
			}
		}
		return -1;
	}

	public bool ContainStoryId(int p1)
	{
		return m_storyList.Contains(p1);
	}

	public int GetItemCount(int p1)
	{
		if (m_storyList.Contains(p1) && m_itemInfoDic.ContainsKey(p1))
		{
			return m_itemInfoDic.get_Item(p1).Count;
		}
		return -1;
	}

	public void RepalceItemInfo(int p1, ItemInfo p2)
	{
		if (m_storyList.Contains(p1) && m_itemInfoDic.ContainsKey(p1))
		{
			m_itemInfoDic.set_Item(p1, p2);
		}
	}
}
