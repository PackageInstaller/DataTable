using System;

namespace BlackJack.ProjectU.Common;

public class ProcessingMissionInfo
{
	public int m_id;

	public int m_progress;

	public bool m_completedWaitConfirm;

	public DateTime m_rewardLockTime = DateTime.MinValue;
}
