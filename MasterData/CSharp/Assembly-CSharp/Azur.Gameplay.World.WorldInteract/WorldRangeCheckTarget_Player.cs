using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldRangeCheckTarget_Player : WorldRangeCheckTargetWrapper
{
	private Transform m_target;

	private int m_entityId;

	private CapsuleCollider m_collider;

	public override void OnReset()
	{
		base.OnReset();
		m_target = null;
		m_collider = null;
		m_entityId = 0;
	}

	public override bool GetTarget(out Transform target, out float boundsSize)
	{
		boundsSize = 0f;
		GetMainPlayerTrans();
		target = m_target;
		if (null == m_target)
		{
			return false;
		}
		if (null != m_collider)
		{
			boundsSize = m_collider.radius;
		}
		return true;
	}

	private void GetMainPlayerTrans()
	{
		if (EntityManager.ControllingEntity?.entity?.data == null || EntityManager.ControllingEntity.entity.transform == null)
		{
			m_target = null;
			m_collider = null;
		}
		else if (m_entityId != EntityManager.ControllingEntity.entity.data.entityId)
		{
			m_target = EntityManager.ControllingEntity.entity.transform.GetRawTransform();
			m_entityId = EntityManager.ControllingEntity.entity.data.entityId;
			m_target.TryGetComponent<CapsuleCollider>(out m_collider);
		}
	}
}
