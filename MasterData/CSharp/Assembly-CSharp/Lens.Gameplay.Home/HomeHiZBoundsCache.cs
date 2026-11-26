using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Home;

public struct HomeHiZBoundsCache
{
	public GBox BoundsOS;

	private Bounds m_BoundsWS;

	private bool m_Dirty;

	private float3 m_CachedPosition;

	private quaternion m_CachedRotation;

	private bool m_HasCachedTransform;

	public void Invalidate()
	{
		m_Dirty = true;
	}

	public void Reset()
	{
		BoundsOS = default;
		m_BoundsWS = default;
		m_Dirty = true;
		m_HasCachedTransform = false;
	}

	public Bounds GetBoundsWS(Transform transform)
	{
		if (!IsTransformDirty(transform))
		{
			return m_BoundsWS;
		}
		m_BoundsWS = HomeObjectHiZBoundsUtil.TransformBoundsWS(BoundsOS, transform);
		m_Dirty = false;
		m_CachedPosition = transform.position;
		m_CachedRotation = transform.rotation;
		m_HasCachedTransform = true;
		return m_BoundsWS;
	}

	private bool IsTransformDirty(Transform transform)
	{
		if (m_Dirty || transform.hasChanged)
		{
			return true;
		}
		if (!m_HasCachedTransform)
		{
			return true;
		}
		float3 float5 = transform.position;
		quaternion b = transform.rotation;
		if (!math.any(m_CachedPosition != float5))
		{
			return math.abs(math.dot(m_CachedRotation, b)) < 0.99999f;
		}
		return true;
	}
}
