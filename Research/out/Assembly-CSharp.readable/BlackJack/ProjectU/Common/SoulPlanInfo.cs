using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SoulPlanInfo
{
	public int m_instanceId;

	public string m_name;

	public long[] m_soulInstanceIds = new long[3];

	public bool m_isTop;

	public SoulPlanInfo _0024OMb()
	{
		SoulPlanInfo soulPlanInfo = new SoulPlanInfo();
		soulPlanInfo.m_instanceId = m_instanceId;
		soulPlanInfo.m_name = m_name;
		for (int i = 0; i < m_soulInstanceIds.Length; i++)
		{
			soulPlanInfo.m_soulInstanceIds[i] = m_soulInstanceIds[i];
		}
		soulPlanInfo.m_isTop = m_isTop;
		return soulPlanInfo;
	}
}
