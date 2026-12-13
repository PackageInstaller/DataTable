using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgSendPredefineMail : PersistentMsgBase
{
	public int m_mailId;

	public List<string> m_contentParams;

	public PersistentMsgSendPredefineMail()
	{
		m_type = PersistentMsgType.SendPredefineMail;
	}
}
