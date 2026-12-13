using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessProjectile : ActionProcess
{
	public int m_sourceActorId;

	public int m_targetActorId;

	public int m_flyObjectId;

	public float m_delayTime;

	public ActionProcessProjectile(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Projectile;
	}
}
