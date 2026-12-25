using System.Collections.Generic;

namespace BlackJack.PathFinding;

public class DJNode
{
	public int m_id;

	public List<DJLink> m_links;

	public DJNode(int p1, List<DJLink> p2 = null)
	{
		m_id = p1;
		m_links = p2;
	}

	public void AddLink(DJLink p1)
	{
		if (m_links == null)
		{
			m_links = new List<DJLink>();
		}
		m_links.Add(p1);
	}
}
