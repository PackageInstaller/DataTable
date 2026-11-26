using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class AzurTaskNode : AzurNode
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
		for (int i = 0; i < transform.childCount; i++)
		{
			if (transform.GetChild(i).TryGetComponent<ModelControl>(out var component))
			{
				EntityHandle entity = EntityManager.GetEntity(component.entityId);
				if (entity != null)
				{
					EntityManager.SetEntityHide(entity, EEntityHideSource.TaskAzurWorldNode, !active);
				}
			}
		}
	}
}
