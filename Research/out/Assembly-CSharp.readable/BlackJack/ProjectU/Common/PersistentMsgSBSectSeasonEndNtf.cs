namespace BlackJack.ProjectU.Common;

public class PersistentMsgSBSectSeasonEndNtf : PersistentMsgBase
{
	public int m_seasonId;

	public int m_force;

	public int m_rank;

	public PersistentMsgSBSectSeasonEndNtf()
	{
		m_type = PersistentMsgType.SBSectSeasonEnd;
	}
}
