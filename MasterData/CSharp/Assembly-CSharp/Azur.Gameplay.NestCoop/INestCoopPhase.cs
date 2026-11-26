namespace Azur.Gameplay.NestCoop;

public interface INestCoopPhase
{
	ENestCoopPhaseType PhaseType { get; }

	bool IsRunning { get; }

	ENestCoopPhaseStatus Status { get; }

	void OnEnter();

	void OnUpdate(float deltaTime);

	void OnExit();

	bool CanTransition();

	bool IsPhaseFinished();

	bool IsPhaseSuccess();
}
