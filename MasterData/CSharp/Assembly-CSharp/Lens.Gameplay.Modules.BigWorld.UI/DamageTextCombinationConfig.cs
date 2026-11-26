using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class DamageTextCombinationConfig
{
	public EDamageTextType type;

	public DamageTextCombination dmgConfig;

	public DamageTextCombination healConfig;

	public DamageTextCombination critConfig;

	public DamageTextCombination otherConfig;

	public DamageTextCombination breakDmgConfig;

	public DamageTextCombination breakCritConfig;

	public DamageTextCombination damageRestineConfig;

	public DamageTextCombination beDamageRestineConfig;

	public DamageTextCombination critDamageRestineConfig;

	public DamageTextCombination beCritDamageRestineConfig;

	public DamageTextCombination dodgeConfig;

	public DamageTextCombination immuneConfig;

	public DamageTextCombination gainConfig;

	public DamageTextCombination reducebenefitsConfig;

	public DamageTextCombination damageLinkConfig;
}
