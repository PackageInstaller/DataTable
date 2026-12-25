using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ActorDamageParam
{
	public enum DamageType
	{
		Default,
		Exp
	}

	public int m_actorId;

	public int m_value;

	public bool m_isDamage;

	public int m_restraint;

	public bool m_isCritical;

	public bool m_disableDamageNum;

	public bool m_shieldRestore;

	public bool m_isDodge;

	public DamageType m_damageType;

	public Grid2D m_grid = Grid2D.Null;
}
