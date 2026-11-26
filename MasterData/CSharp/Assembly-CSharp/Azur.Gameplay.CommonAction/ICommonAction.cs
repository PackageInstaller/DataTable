using Lens.Framework;

namespace Azur.Gameplay.CommonAction;

public interface ICommonAction : IClass
{
	void SetBlackBoard(ICommonBlackBoard blackBoard);

	void Create(ICommonActionData data);

	void Preload();

	void Execute();

	void Update(float deltaTime);

	void Stop();

	ECommonActionStatus GetStatus();

	bool IsInInitializedState();

	bool IsRunning();

	bool IsFinished();

	bool IsSucceeded();

	bool IsFailed();

	bool NeedFailOuter();
}
