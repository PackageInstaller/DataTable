using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldRangeCheckTarget_Norm : WorldRangeCheckTargetWrapper
{
	private Transform m_Target;

	private float m_BoundsSize;

	public WorldRangeCheckTarget_Norm(Entity target)
	{
		if (target != null && target.transform != null && !(null == target.transform.GetRawTransform()))
		{
			m_Target = target.transform.GetRawTransform();
		}
	}

	public WorldRangeCheckTarget_Norm(Entity target, float boundSize)
	{
		if (target != null && target.transform != null && !(null == target.transform.GetRawTransform()))
		{
			m_Target = target.transform.GetRawTransform();
			m_BoundsSize = boundSize;
		}
	}

	public WorldRangeCheckTarget_Norm(Transform target)
	{
		m_Target = target;
	}

	public override bool GetTarget(out Transform target, out float boundsSize)
	{
		boundsSize = m_BoundsSize;
		target = m_Target;
		return null != m_Target;
	}

	public override bool IsTargetVisible()
	{
		if (null == m_Target)
		{
			return false;
		}
		return m_Target.gameObject.activeInHierarchy;
	}
}
