using System.Collections.Generic;

namespace BlackJack.PathFinding;

public class DJNode
{
	public int m_id;

	public List<DJLink> m_links;

	public DJNode(int _1, List<DJLink> _1 = null)
	{
		m_id = _1;
		m_links = _1;
	}

	public void AddLink(DJLink _1)
	{
		if (m_links == null)
		{
			m_links = new List<DJLink>();
		}
		m_links.Add(_1);
	}
}
