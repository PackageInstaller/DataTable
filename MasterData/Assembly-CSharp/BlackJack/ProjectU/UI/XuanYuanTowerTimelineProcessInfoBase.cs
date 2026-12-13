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

	public XuanYuanTowerTimelineProcessInfoBase(float _1, float _1 = 0f)
	{
		m_duration = _1;
		m_delay = _1;
		m_time = 0f;
	}
}
