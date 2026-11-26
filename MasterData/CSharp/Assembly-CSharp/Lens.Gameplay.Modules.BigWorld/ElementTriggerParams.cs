namespace Lens.Gameplay.Modules.BigWorld;

public class ElementTriggerParams : BaseTriggerParams
{
	public EntityHandle entity;

	public IElement element;

	public int deltaLayer;

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
		element = null;
		deltaLayer = 0;
	}
}
