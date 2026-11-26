namespace Lens.Gameplay.Modules.BigWorld;

public class OnCanCatchTriggerParams : BaseTriggerParams
{
	public EntityHandle entity;

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
	}
}
