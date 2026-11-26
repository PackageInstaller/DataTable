namespace Lens.Gameplay.Home;

public interface IHomeModule
{
	bool IsInitialized { get; }

	void Initialize();

	void InitHomeScene();

	void EnterHomeScene();

	void ExitHomeScene();

	void Update(float deltaTime);

	void Dispose();

	int GetInitSceneResourceNumber();

	int GetLoadSceneResourceNumber();
}
