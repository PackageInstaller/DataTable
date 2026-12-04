namespace CustomGamePlay;

public interface IAIAbilityCaster
{
	bool ReleaseAbility(int abilityID);

	bool CancelAbility(int abilityID);
}
