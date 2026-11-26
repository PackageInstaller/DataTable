namespace Lens.Gameplay.Home;

public interface IHomeStepModule
{
	void Initialize(IHomeStepHandle homeHandle);

	void InitScene();

	void EnterScene();

	void ExitScene();

	void Update(float deltaTime);

	void Dispose();
}
