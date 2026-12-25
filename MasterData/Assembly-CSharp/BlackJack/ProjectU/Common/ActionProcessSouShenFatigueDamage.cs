using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSouShenFatigueDamage : ActionProcess
{
	public ControllerId m_controllerId;

	public int m_factor;

	public ActionProcessSouShenFatigueDamage(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SouShen_FatigueDamage;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, controllerId:{m_controllerId} factor:{m_factor}";
	}
}
