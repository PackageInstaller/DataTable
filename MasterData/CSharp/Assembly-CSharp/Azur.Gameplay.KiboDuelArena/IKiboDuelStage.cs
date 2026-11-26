namespace Azur.Gameplay.KiboDuelArena;

public interface IKiboDuelStage
{
	EKiboDuelStageType StageType { get; }

	bool IsRunning { get; }

	EKiboDuelStageStatus Status { get; }

	void OnEnter();

	void OnUpdate(float deltaTime);

	void OnExit();

	bool CanTransition();

	bool IsStageFinished();

	bool IsStageSuccess();
}
