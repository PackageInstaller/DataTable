namespace CustomGamePlay;

public interface IAnimCommand
{
	void RequestAnimCombatState(EAnimCombatState combatState);

	void RequestAnimAimState(EAnimAimState aimState);
}
