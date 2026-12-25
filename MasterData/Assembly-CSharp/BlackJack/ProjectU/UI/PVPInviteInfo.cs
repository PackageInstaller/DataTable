namespace BlackJack.ProjectU.UI;

public class PVPInviteInfo
{
	public int m_errorCode;

	public string m_inviterUserId;

	public string m_inviterName;

	public int m_inviterLevel;

	public float m_overdueTime;

	public int m_battleType;

	public int m_battleMode;

	public int m_battleSceneId;

	public PVPInviteInfo(int p1, string p2, string p3, int p4, int p5, int p6, int p7, int p8)
	{
		m_errorCode = p1;
		m_inviterUserId = p2;
		m_inviterName = p3;
		m_inviterLevel = p4;
		m_overdueTime = p5;
		m_battleType = p6;
		m_battleMode = p7;
		m_battleSceneId = p8;
	}
}
