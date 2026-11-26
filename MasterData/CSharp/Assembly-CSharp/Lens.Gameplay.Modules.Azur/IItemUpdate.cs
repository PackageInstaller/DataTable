namespace Lens.Gameplay.Modules.Azur;

public interface IItemUpdate
{
	void Tick(float deltaTime);

	bool CheckDirty();
}
