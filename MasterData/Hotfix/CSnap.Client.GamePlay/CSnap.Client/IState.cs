using Entitas;

namespace CSnap.Client;

public interface IState : IResetable
{
	void OnEnter(float fadeinTime = 0.25f);

	void OnUpdate(float deltaTime);

	void OnExit();
}
