namespace BlackJack.ProjectU.Common;

public class PersistentMsgTearlessGateModifyFatigueNtf : PersistentMsgBase
{
	public int m_addFativueValue;

	public PersistentMsgTearlessGateModifyFatigueNtf()
	{
		m_type = PersistentMsgType.TearlessGateModifyFatigue;
	}
}
