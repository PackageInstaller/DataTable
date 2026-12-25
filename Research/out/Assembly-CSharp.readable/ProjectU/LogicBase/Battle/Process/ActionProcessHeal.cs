using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Battle.Process;

public class ActionProcessHeal : ActionProcess
{
	public int m_heal;

	public int m_shieldHeal;

	public int m_showHeal;

	public int m_showShieldHeal;

	public int m_srcActorId;

	public ActionProcessHeal(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Heal;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, heal:{m_heal}, showHeal:{m_showHeal}, shieldHeal:{m_shieldHeal}, showShieldHeal:{m_showShieldHeal}, src actor:{m_srcActorId}";
	}
}
