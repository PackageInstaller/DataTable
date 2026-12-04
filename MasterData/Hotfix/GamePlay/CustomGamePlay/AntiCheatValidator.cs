using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class AntiCheatValidator
{
	public static bool CheckLineOfSight(World world, Entity casterEntity, Entity targetEntity, ApplyDamageInfo damageInfo)
	{
		if (damageInfo is ApplyRadialDamageInfo)
		{
			return true;
		}
		_ = casterEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor;
		_ = targetEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor;
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			_ = applyPointDamageInfo.HitPos;
		}
		return true;
	}
}
