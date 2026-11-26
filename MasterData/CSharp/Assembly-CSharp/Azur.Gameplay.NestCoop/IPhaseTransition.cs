namespace Azur.Gameplay.NestCoop;

public interface IPhaseTransition
{
	void RequestTransition(ENestCoopPhaseType targetPhase);
}
