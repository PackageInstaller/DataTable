namespace BlackJack.ProjectU.UI;

public class XuanYuanTowerTimelineProcessInfoFloat : XuanYuanTowerTimelineProcessInfoBase
{
	public float m_start;

	public float m_end;

	public XuanYuanTowerTimelineProcessInfoFloat(float p1, float p2, float p3, float p4 = 0f)
		: base(p3, p4)
	{
		m_start = p1;
		m_end = p2;
	}
}
