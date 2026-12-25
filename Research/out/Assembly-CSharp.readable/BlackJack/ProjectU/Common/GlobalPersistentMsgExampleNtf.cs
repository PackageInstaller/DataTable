namespace BlackJack.ProjectU.Common;

public class GlobalPersistentMsgExampleNtf : PersistentMsgBase
{
	public int m_score;

	public GlobalPersistentMsgExampleNtf()
	{
		m_type = PersistentMsgType.GlobalExample;
	}
}
