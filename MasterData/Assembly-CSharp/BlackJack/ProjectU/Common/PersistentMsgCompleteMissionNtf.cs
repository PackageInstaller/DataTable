namespace BlackJack.ProjectU.Common;

public class PersistentMsgCompleteMissionNtf : PersistentMsgBase
{
	public int m_missionId;

	public PersistentMsgCompleteMissionNtf()
	{
		m_type = PersistentMsgType.CompleteMission;
	}
}
