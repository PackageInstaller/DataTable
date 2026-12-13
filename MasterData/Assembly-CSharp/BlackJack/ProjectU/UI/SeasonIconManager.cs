using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SeasonIconManager
{
	public List<SeasoningItemUIController> m_icons;

	public int m_index;

	public SeasonIconManager(List<SeasoningItemUIController> _1)
	{
		m_icons = _1;
		m_index = 0;
	}

	public void SetNextSeasonIcon(int _1, int _1)
	{
		ConfigDataCookingSeasoningInfo configDataCookingSeasoningInfo = ConfigDataLoader.Instance.GetConfigDataCookingSeasoningInfo(_1);
		if (configDataCookingSeasoningInfo != null && m_index != m_icons.Count)
		{
			m_icons.get_Item(m_index).UpdateSeasoning(configDataCookingSeasoningInfo, _1 == _1);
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
