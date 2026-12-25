using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CoupletsInfo
{
	public int m_coupletsId;

	public Dictionary<CoupletsScrollType, List<int>> m_scrollType2FillWordIndexsDic;

	public bool m_isReceiveReward;

	public CoupletsInfo()
	{
		m_scrollType2FillWordIndexsDic = new Dictionary<CoupletsScrollType, List<int>>();
		foreach (object value in Enum.GetValues(typeof(CoupletsScrollType)))
		{
			m_scrollType2FillWordIndexsDic.set_Item((CoupletsScrollType)value, new List<int>());
		}
	}
}
