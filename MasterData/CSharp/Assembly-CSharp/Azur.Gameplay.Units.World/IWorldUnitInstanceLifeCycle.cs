namespace Azur.Gameplay.Units.World;

public interface IWorldUnitInstanceLifeCycle
{
	void OnInstanceCreated(IWorldInstance instance);

	void OnInstanceDestroy();
}
