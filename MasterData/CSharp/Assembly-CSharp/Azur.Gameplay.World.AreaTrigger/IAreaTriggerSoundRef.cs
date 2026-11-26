namespace Azur.Gameplay.World.AreaTrigger;

public interface IAreaTriggerSoundRef
{
	void HandleSoundRef(int worldMapId, int triggerEntityId, int targetEntityId, SoundRefContext context);
}
