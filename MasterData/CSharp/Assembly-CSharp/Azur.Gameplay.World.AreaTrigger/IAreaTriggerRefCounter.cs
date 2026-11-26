namespace Azur.Gameplay.World.AreaTrigger;

public interface IAreaTriggerRefCounter
{
	void HandleRef(int worldMapId, int triggerEntityId, int targetEntityId, object context = null);

	void OnExitMap(int worldMapId);
}
