using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShieldLifeTimeUpdate : ActionProcess
{
	public int m_curShieldHp;

	public ActionProcessShieldLifeTimeUpdate(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ShieldLifeTimeUpdate;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, curShield:{m_curShieldHp}";
	}
}
