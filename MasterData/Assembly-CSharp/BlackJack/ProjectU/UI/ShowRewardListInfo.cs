using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ShowRewardListInfo
{
	public List<BagItem> m_showItems;

	public string m_title;

	public bool m_isReceive;

	public int m_level;

	public ShowRewardListInfo()
	{
		m_showItems = new List<BagItem>();
	}

	public ShowRewardListInfo(List<BagItem> p1, string p2, bool p3, int p4)
	{
		m_showItems = new List<BagItem>();
		m_showItems.AddRange(p1);
		m_title = p2;
		m_isReceive = p3;
		m_level = p4;
	}
}
