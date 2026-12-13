using System;

namespace BlackJack.ProjectU.Drama;

[Flags]
public enum DramaOnHitType
{
	NormalDamage = 1,
	Dodge = 2,
	DamageAndDodge = NormalDamage | Dodge,
	Heal = 4,
	Other = 8
}
