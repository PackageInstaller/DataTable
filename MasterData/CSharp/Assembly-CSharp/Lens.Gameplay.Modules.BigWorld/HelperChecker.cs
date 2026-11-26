using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HelperChecker : BaseRangeChecker
{
	protected static Transform m_helper;

	protected Vector3 m_center;

	protected Quaternion m_rotation;

	protected RelativeTransform m_attachedTransform;

	public override void OnReset()
	{
		m_attachedTransform = null;
	}

	protected void CreateHelper()
	{
		if (m_helper == null)
		{
			m_helper = new GameObject("RancheckHelper").transform;
		}
		m_attachedTransform = null;
	}

	protected void RefreshHelper()
	{
		if (m_helper == null)
		{
			m_helper = new GameObject("RancheckHelper").transform;
		}
		m_helper.position = m_center;
		m_helper.rotation = m_rotation;
		if (m_attachedTransform != null)
		{
			m_helper.position += m_attachedTransform.position;
			m_helper.rotation = m_attachedTransform.rotation;
		}
	}

	public void SetAtrachedTarget(RelativeTransform target)
	{
		m_attachedTransform = target;
		RefreshHelper();
	}

	public void SetCenterOffset(Vector3 center, Quaternion rotation)
	{
		m_center = center;
		m_rotation = rotation;
	}
}
