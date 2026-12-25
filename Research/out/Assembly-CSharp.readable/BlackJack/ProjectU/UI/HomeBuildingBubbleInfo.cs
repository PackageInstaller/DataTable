using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public struct HomeBuildingBubbleInfo
{
	public HomeBuildingType m_buildingType;

	public HomeBubbleStatus m_status;

	public int m_id;

	public DateTime m_endTime;

	public float m_totalTime;

	public static readonly HomeBuildingBubbleInfo Empty = default(HomeBuildingBubbleInfo).SetToEmpty();

	public HomeBuildingBubbleInfo SetToEmpty()
	{
		m_buildingType = HomeBuildingType.HomeBuildingType_None;
		m_status = HomeBubbleStatus.None;
		m_id = -1;
		m_endTime = DateTime.MinValue;
		m_totalTime = 0f;
		return this;
	}
}
