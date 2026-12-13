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

	public ShowRewardListInfo(List<BagItem> _1, string _1, bool _1, int _1)
	{
		m_showItems = new List<BagItem>();
		m_showItems.AddRange(_1);
		m_title = _1;
		m_isReceive = _1;
		m_level = _1;
	}
}
