namespace Lens.Gameplay.Modules.BigWorld;

public class EnterExitRiderTriggerParams : BaseTriggerParams
{
	public EntityHandle entity;

	public EntityHandle pet;

	public bool enter;

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
		pet = null;
		enter = false;
	}
}
