using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgExampleNtf : PersistentMsgBase
{
	public string m_srcUserId;

	public ulong m_guildId;

	public List<int> m_ids;

	public string m_describe;

	public PersistentMsgExampleNtf()
	{
		m_type = PersistentMsgType.Example;
	}
}
