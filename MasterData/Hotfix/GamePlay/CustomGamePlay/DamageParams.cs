namespace CustomGamePlay;

public struct DamageParams
{
	public float DamageNum;

	public float DamageRateToPlayer;

	public float DamageRateToMonster;

	public bool bIsCanAttackTeamMate;

	public float HeightLimit;

	public bool bIsOpenDownAxis;

	public bool IsMaxHealthDamage;

	public bool IsRealDamage;

	public void OnReset()
	{
		DamageNum = 0f;
		DamageRateToPlayer = 0f;
		DamageRateToMonster = 0f;
		bIsCanAttackTeamMate = false;
		HeightLimit = 0f;
		bIsOpenDownAxis = false;
		IsMaxHealthDamage = false;
		IsRealDamage = false;
	}
}
