namespace Lens.Gameplay.Modules.BigWorld;

public class EntityExitBattleTriggerParams : BaseTriggerParams
{
	public EntityHandle entity;

	public override void OnReset()
	{
		entity = null;
	}
}
