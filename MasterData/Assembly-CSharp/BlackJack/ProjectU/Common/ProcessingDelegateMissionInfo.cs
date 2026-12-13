using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ProcessingDelegateMissionInfo
{
	public int m_id;

	public List<int> m_characters = new List<int>();

	public DateTime m_startTime;

	public DateTime m_endTime;

	public bool m_isCompleted;

	public DelegateMissionGuildSharedInfo m_guildSharedInfo;

	public DelegateMissionGuildCooperateInfo m_guildCooperateInfo;

	public bool m_isPendingTransformed;
}
