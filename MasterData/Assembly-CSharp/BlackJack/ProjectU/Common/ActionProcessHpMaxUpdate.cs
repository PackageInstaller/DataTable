using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessHpMaxUpdate : ActionProcess
{
	public int m_hpMax;

	public int m_hpCur;

	public int m_hpShieldMax;

	public int m_hpShieldCur;

	public ActionProcessHpMaxUpdate(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_HpMaxUpdate;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, hpCur:{m_hpCur}, hpMax:{m_hpMax}, shieldCur:{m_hpShieldCur}, ShieldMax:{m_hpShieldMax}";
	}
}
