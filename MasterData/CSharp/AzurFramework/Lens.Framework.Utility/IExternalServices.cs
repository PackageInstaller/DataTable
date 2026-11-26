namespace Lens.Framework.Utility;

public interface IExternalServices
{
	long NowMillisecond { get; }

	bool useDebugCMD { get; }

	bool IsHeroIgnoreHurt { get; }

	int RandomRange(IFormulaElement element, int min, int max);

	void InvokeTriggerElementHandle(ICombatNumericalUnit attacker, ICombatNumericalUnit source, ICombatNumericalUnit executor, int eventType, object elementConfig = null);

	void SyncBreakData(ICombatNumericalUnit executor);

	void RecordDamage(ICombatNumericalUnit source, ICombatNumericalUnit executor, float damage);

	void RecordHeal(ICombatNumericalUnit source, ICombatNumericalUnit executor, float heal);

	bool IsDaddy(int entityId);

	ICombatNumericalUnit GetPlayer(int playerId);

	ICombatNumericalUnit GetEntity(int entityId);

	float GetRogueCurrencyNum();

	bool IsRogueWorld();

	void TransmitAttackHpChange(ICombatNumericalUnit attacker, ICombatNumericalUnit executor, float value);

	void TransmitMonsterHpChange(ICombatNumericalUnit executor);

	void LogDebug(string message);

	void LogInfo(string message);

	ICustomBattleVerifyInfo CreateVerifyInfo(ulong relatedIndex, int skillVerifyType, long sourceId, ulong opTime);

	IDPSRecordContext CreateDPSRecordContext();

	IDamageRecord CreateDamageRecord();

	ICombatNumericalUnit GetHeroOfPet(ICombatNumericalUnit petData);

	bool IsBattleSimulator();

	bool ignoreLevelPressure();
}
