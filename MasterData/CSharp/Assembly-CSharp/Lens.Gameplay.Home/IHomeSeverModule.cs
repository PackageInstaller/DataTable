namespace Lens.Gameplay.Home;

public interface IHomeSeverModule
{
	void Initialize(IHomeSeverHandle homeHandle);

	void InitSever();

	void OpenSever();

	void CloseSever();

	void Update(float deltaTime);

	void Dispose();
}
