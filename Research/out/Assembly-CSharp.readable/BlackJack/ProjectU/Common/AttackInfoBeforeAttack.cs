using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AttackInfoBeforeAttack
{
	public BattleActorBase m_attacker;

	public IList<BattleActorBase> m_defenderList;

	public IList<SkillGroup> m_skillGroupSet;

	public ActorSign m_skillSign;
}
