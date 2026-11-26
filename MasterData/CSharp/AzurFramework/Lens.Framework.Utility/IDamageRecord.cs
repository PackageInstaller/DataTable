using System;
using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface IDamageRecord : IDisposable
{
	float damage { get; set; }

	ICombatNumericalUnit attacker { get; set; }

	int dmgSkillId { get; set; }

	bool IsLockBlood { get; set; }

	int RealDamage { get; set; }

	int ExpectedHpChange { get; set; }

	float restraintValue { get; set; }

	int elementId { get; set; }

	ulong uniqueId { get; set; }

	bool forceSync { get; set; }

	int BreakItemDmgRate { get; set; }

	ICombatNumericalUnit TargetEntity { get; set; }

	float preShieldDamage { get; set; }

	float shieldedValue { get; set; }

	string formula { get; set; }

	string hpLockDesc { get; set; }

	List<int> tags { get; }

	bool isBreak { get; set; }

	int damageType { get; set; }

	int damageCategory { get; set; }

	int damageElementalType { get; set; }

	bool isCritical { get; set; }

	int criticalRandom { get; set; }

	float hpBefore { get; set; }

	float hpAfter { get; set; }

	void AddTag(int tag);

	void AddTags(List<int> tags);
}
