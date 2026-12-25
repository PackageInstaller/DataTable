using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class RedPointPersistenceData
{
	public List<int> m_simplestRedPoints = new List<int>();

	public Dictionary<int, List<int>> m_redPointsBySet = new Dictionary<int, List<int>>();

	public Dictionary<int, Dictionary<int, int>> m_mapredPointsBySet = new Dictionary<int, Dictionary<int, int>>();

	public Dictionary<int, Dictionary<int, List<int>>> m_mapListredPointsBySet = new Dictionary<int, Dictionary<int, List<int>>>();

	public int m_dailyLoginCount;

	public DateTime m_dailyLoginLastTime;
}
