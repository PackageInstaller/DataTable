namespace Lens.Gameplay.Modules.Azur;

public class AzurPrepareNode : AzurNode
{
	protected override void InterSetViewActive(bool visible)
	{
		base.InterSetViewActive(visible);
		SetChildrenViewActive(visible);
	}

	protected override void InterSetActive(bool active)
	{
		transform.gameObject.SetActive(active);
		SetAttachedEntitiesVisible(active, viewOnly: false);
	}
}
