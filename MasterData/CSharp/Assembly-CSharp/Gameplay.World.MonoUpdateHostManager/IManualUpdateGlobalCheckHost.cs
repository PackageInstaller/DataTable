namespace Gameplay.World.MonoUpdateHostManager;

public interface IManualUpdateGlobalCheckHost
{
	void OnReset();

	bool CheckDirty();
}
