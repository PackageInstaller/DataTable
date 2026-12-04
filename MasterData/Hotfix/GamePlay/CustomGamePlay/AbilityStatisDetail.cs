namespace CustomGamePlay;

public class AbilityStatisDetail
{
	public int AbilityId;

	public int useCount;

	public int damageTotal;

	public int damageToPlayer;

	public int damageToSoldier;

	public int damageToTurret;

	public void ProcessDamage(AliveCounter aliveCounter)
	{
		damageTotal += (int)aliveCounter.Counter;
		switch (aliveCounter.DamageEntityType)
		{
		case EDamageEntityType.Role:
			damageToPlayer += (int)aliveCounter.Counter;
			break;
		case EDamageEntityType.Soldier:
			damageToSoldier += (int)aliveCounter.Counter;
			break;
		case EDamageEntityType.Turret:
			damageToTurret += (int)aliveCounter.Counter;
			break;
		}
	}

	public void RoundSettleReset()
	{
		useCount = 0;
		damageTotal = 0;
		damageToPlayer = 0;
		damageToSoldier = 0;
		damageToTurret = 0;
	}
}
