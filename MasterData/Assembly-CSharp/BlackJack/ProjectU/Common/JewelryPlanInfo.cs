using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class JewelryPlanInfo
{
	public int m_charId;

	public int m_index;

	public string m_name;

	public int[] m_jewelryIds = new int[4];

	public JewelryPlanInfo _0024mJb()
	{
		JewelryPlanInfo jewelryPlanInfo = new JewelryPlanInfo();
		jewelryPlanInfo.m_charId = m_charId;
		jewelryPlanInfo.m_index = m_index;
		jewelryPlanInfo.m_name = m_name;
		for (int i = 0; i < m_jewelryIds.Length; i++)
		{
			jewelryPlanInfo.m_jewelryIds[i] = m_jewelryIds[i];
		}
		return jewelryPlanInfo;
	}
}
