using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanTowerTimelineProcessInfoVector3 : XuanYuanTowerTimelineProcessInfoBase
{
	public Vector3 m_start;

	public Vector3 m_end;

	public XuanYuanTowerTimelineProcessInfoVector3(Vector3 p1, Vector3 p2, float p3, float p4 = 0f)
		: base(p3, p4)
	{
		m_start = p1;
		m_end = p2;
	}
}
