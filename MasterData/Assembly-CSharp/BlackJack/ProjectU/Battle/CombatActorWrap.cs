using System;

namespace BlackJack.ProjectU.Battle;

public struct CombatActorWrap
{
	public int attackerId;

	public int cooperateAttackerId;

	public int hitterId;

	public int skillId;

	public Action onEnd;
}
