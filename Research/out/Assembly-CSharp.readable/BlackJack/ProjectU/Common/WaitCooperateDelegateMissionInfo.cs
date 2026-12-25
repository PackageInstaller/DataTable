using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class WaitCooperateDelegateMissionInfo
{
	public int m_id;

	public List<int> m_characters = new List<int>();

	public ulong m_guildSeq;

	public DateTime m_nextAskCooperateTime = DateTime.MaxValue;
}
