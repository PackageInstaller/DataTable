namespace Azur.Gameplay.PlayerModule;

public interface IPlayerController
{
	void Create(ControllerBox controllerBox);

	bool NeedUpdate();

	void Update(float deltaTime);

	void Destroy();
}
