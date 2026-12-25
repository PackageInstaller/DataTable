using System;

namespace BlackJack.ProjectU.Common;

public class NextOptionalMissionInfo
{
	public int m_nextOptionalMissionGroupId;

	public int m_nextOptionalMissionId;

	public DateTime m_nextOptionalMissionStartTime = DateTime.MinValue;

	public bool m_isConfirmed;
}
