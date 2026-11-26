namespace Lens.Framework.Utility;

public interface IWorldModeProvider
{
	bool IsInKiBoDuel();

	bool IsInNestCoop();

	bool IsInKiBoDuelArena();

	float GetWorldEventConflictPer(ICombatNumericalUnit target);
}
