using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessDamageToMonsterRefiner : ActionProcess
{
	public ControllerId m_controllerId;

	public int m_effectId;

	public float m_effectDuration;

	public ActionProcessDamageToMonsterRefiner(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_DamageToMonsterRefiner;
	}
}
