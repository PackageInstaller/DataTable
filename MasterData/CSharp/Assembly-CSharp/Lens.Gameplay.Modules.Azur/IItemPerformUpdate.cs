namespace Lens.Gameplay.Modules.Azur;

public interface IItemPerformUpdate
{
	void PreTick(float deltaTime);

	void Tick(float deltaTime);
}
