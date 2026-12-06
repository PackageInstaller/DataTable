public interface IDefenseAreaSkill
{
	void UnlockLimit();

	void UnlockLimitInBattle(PerformData performData);

	void RevertLimit(PerformData performData);
}
