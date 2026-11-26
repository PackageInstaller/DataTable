namespace Lens.Gameplay.Modules.BigWorld;

public class OnElementInjectedTriggerParams : BaseTriggerParams
{
	public EntityHandle entity;

	public IElement element;

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
		element = null;
	}
}
