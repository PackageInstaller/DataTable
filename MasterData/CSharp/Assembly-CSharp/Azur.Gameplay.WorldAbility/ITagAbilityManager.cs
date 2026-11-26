namespace Azur.Gameplay.WorldAbility;

public interface ITagAbilityManager
{
	bool CreateAbility(CreateAbilityData data, out int abilityRid);

	bool GetAbility(int rid, out ITagAbility ability);

	bool RemoveAbility(int abilityRid);
}
