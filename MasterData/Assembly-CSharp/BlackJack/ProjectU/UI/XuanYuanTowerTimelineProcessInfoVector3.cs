using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanTowerTimelineProcessInfoVector3 : XuanYuanTowerTimelineProcessInfoBase
{
	public Vector3 m_start;

	public Vector3 m_end;

	public XuanYuanTowerTimelineProcessInfoVector3(Vector3 _1, Vector3 _1, float _1, float _1 = 0f)
		: base(_1, _1)
	{
		m_start = _1;
		m_end = _1;
	}
}
