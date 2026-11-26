using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Rogue;

public class RogueStoryData : BaseRogueData
{
	private List<RogueStoryIllustrated> m_storyIllustratedList = new List<RogueStoryIllustrated>();

	private Dictionary<int, RogueStoryIllustrated> m_storyIllustratedDict = new Dictionary<int, RogueStoryIllustrated>();

	public List<RogueStoryIllustrated> StoryIllustratedList => m_storyIllustratedList;

	public Dictionary<int, RogueStoryIllustrated> StoryIllustratedDict => m_storyIllustratedDict;

	private void InitStoryIllustratedData()
	{
		m_storyIllustratedList.Clear();
		m_storyIllustratedDict.Clear();
		foreach (KeyValuePair<int, TDRogueEmergenciesOrigin> item in TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetInstance())
		{
			TDRogueEmergenciesOrigin value = item.Value;
			RogueStoryIllustrated rogueStoryIllustrated = new RogueStoryIllustrated();
			rogueStoryIllustrated.cfg = value;
			m_storyIllustratedList.Add(rogueStoryIllustrated);
			m_storyIllustratedDict.set_Item(value.id, rogueStoryIllustrated);
		}
		m_storyIllustratedList = (from x in m_storyIllustratedList
			orderby x.hasUnlocked descending, x.cfg.id
			select x).ToList();
	}

	public RogueStoryIllustrated GetStoryIllustratedById(int id)
	{
		if (m_storyIllustratedDict.ContainsKey(id))
		{
			return m_storyIllustratedDict.get_Item(id);
		}
		return null;
	}

	public int GetUnlockedStoryNum()
	{
		int num = 0;
		foreach (RogueStoryIllustrated storyIllustrated in m_storyIllustratedList)
		{
			if (storyIllustrated.hasUnlocked)
			{
				num++;
			}
		}
		return num;
	}

	public override void OnReset()
	{
		m_storyIllustratedList.Clear();
		m_storyIllustratedDict.Clear();
	}
}
