namespace CustomGamePlay;

public enum EDamageSource : byte
{
	None,
	ApplyDamageImmediately,
	CalcDamageToMonster,
	AiSuicide,
	MonsterThrowSkillDelayDamage,
	MonsterSkillDashSweep,
	MonsterSkillJumpSmash
}
