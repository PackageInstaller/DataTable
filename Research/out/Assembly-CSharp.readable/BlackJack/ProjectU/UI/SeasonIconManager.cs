using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SeasonIconManager
{
	public List<SeasoningItemUIController> m_icons;

	public int m_index;

	public SeasonIconManager(List<SeasoningItemUIController> p1)
	{
		m_icons = p1;
		m_index = 0;
	}

	public void SetNextSeasonIcon(int p1, int p2)
	{
		ConfigDataCookingSeasoningInfo configDataCookingSeasoningInfo = ConfigDataLoader.Instance.GetConfigDataCookingSeasoningInfo(p1);
		if (configDataCookingSeasoningInfo != null && m_index != m_icons.Count)
		{
			m_icons.get_Item(m_index).UpdateSeasoning(configDataCookingSeasoningInfo, p1 == p2);
			if (m_index < m_icons.Count)
			{
				m_index++;
			}
		}
	}

	public int GetCurIndex()
	{
		return m_index;
	}
}
