using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AzurBreakItemNode : AzurNode
{
	private static long m_CoroutineId;

	protected override void InterSetViewActive(bool visible)
	{
		AzurWorld.visbleMgr.SetWorldTypeViewVisibleForAzurNode(visible, EWorldObjectType.BreakableItem);
		base.InterSetViewActive(visible);
	}

	protected override void InterSetActive(bool isActive)
	{
		AzurWorld.visbleMgr.SetWorldTypeVisible(isActive, EWorldObjectType.BreakableItem, EEntityHideSource.AzurWorldNode);
		SetAttachedEntitiesVisible(isActive, viewOnly: false);
		foreach (GameObject attachedObject in m_AttachedObjects)
		{
			if (attachedObject != null)
			{
				attachedObject.SetActive(isActive);
			}
			else
			{
				m_RemovedObjects.Add(attachedObject);
			}
		}
		foreach (GameObject removedObject in m_RemovedObjects)
		{
			m_AttachedObjects.Remove(removedObject);
		}
		m_RemovedObjects.Clear();
	}
}
