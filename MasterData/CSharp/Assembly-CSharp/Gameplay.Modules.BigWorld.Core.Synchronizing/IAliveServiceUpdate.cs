namespace Gameplay.Modules.BigWorld.Core.Synchronizing;

public interface IAliveServiceUpdate
{
	void OnUpdate();

	void ClearPauseData();
}
