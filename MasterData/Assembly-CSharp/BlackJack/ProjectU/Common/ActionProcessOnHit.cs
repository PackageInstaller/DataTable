using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessOnHit : ActionProcess
{
	public DamageInfo m_damageInfo;

	public BattleDir? m_bufDir;

	public bool m_skipOnHit;

	public ActionProcessOnHit(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_OnHit;
	}

	public override string ToString()
	{
		if (m_damageInfo != null)
		{
			return $"{base.ToString()}, damage:{m_damageInfo}";
		}
		return base.ToString();
	}
}
