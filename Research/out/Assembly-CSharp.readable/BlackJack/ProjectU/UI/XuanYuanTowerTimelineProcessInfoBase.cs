namespace BlackJack.ProjectU.UI;

public class XuanYuanTowerTimelineProcessInfoBase
{
	public ENXuanYuanSwordTowerClimbType m_param;

	public float m_duration;

	public float m_delay;

	public float m_time;

	public float Factor
	{
		get
		{
			float num = m_time - m_delay;
			if (m_duration <= float.Epsilon)
			{
				return 1f;
			}
			return num / m_duration;
		}
	}

	public XuanYuanTowerTimelineProcessInfoBase(float p1, float p2 = 0f)
	{
		m_duration = p1;
		m_delay = p2;
		m_time = 0f;
	}
}
