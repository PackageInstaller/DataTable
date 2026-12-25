namespace BlackJack.PathFinding;

public class DJLink
{
	public int m_fromNodeId;

	public int m_toNodeId;

	public int m_cost;

	public DJLink(int p1, int p2, int p3)
	{
		m_fromNodeId = p1;
		m_toNodeId = p2;
		m_cost = p3;
	}
}
