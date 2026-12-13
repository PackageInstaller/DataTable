using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessEnclosureBufLevelUp : ActionProcess
{
	public float m_level;

	public float m_lifeTime;

	public BattleActorEnclosureBuf m_curEnclosureBuf;

	public ActionProcessEnclosureBufLevelUp(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_EnclosureLevel;
	}
}
