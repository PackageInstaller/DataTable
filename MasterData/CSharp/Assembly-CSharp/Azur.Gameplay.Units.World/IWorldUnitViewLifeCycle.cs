namespace Azur.Gameplay.Units.World;

public interface IWorldUnitViewLifeCycle
{
	void OnPreWorldUnitViewCreate();

	void OnPostWorldUnitViewCreate();

	void OnPreWorldUnitViewDestroy();

	void OnPostWorldUnitViewDestroy();
}
