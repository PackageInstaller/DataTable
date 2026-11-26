using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class CullingPrefabTag : MonoBehaviour
{
	[SerializeField]
	private Vector3 m_centerBias;

	[SerializeField]
	private Vector3 m_cullingCenterBias;

	[SerializeField]
	private Vector3 m_size = Vector3.one;

	[SerializeField]
	private Vector3 m_cullingsize = Vector3.one;

	[SerializeField]
	private Vector3 m_localSize = Vector3.zero;

	[SerializeField]
	private bool m_autoComputeCenterBias = true;

	[SerializeField]
	private bool m_autoComputeSize = true;

	[SerializeField]
	private bool m_computeParticle;

	[SerializeField]
	private bool m_adaptEffectLodToolCullingDistance;

	[SerializeField]
	private EffectSpecifiedLevel m_effectSpecifiedLevel;

	public Vector3 centerBias
	{
		get
		{
			return m_centerBias;
		}
		set
		{
			m_centerBias = value;
		}
	}

	public Vector3 cullingCenterBias
	{
		get
		{
			return m_cullingCenterBias;
		}
		set
		{
			m_cullingCenterBias = value;
		}
	}

	public Vector3 position
	{
		get
		{
			return transform.position;
		}
		set
		{
			transform.position = value;
		}
	}

	public Vector3 size
	{
		get
		{
			return m_size;
		}
		set
		{
			m_size = value;
		}
	}

	public Vector3 cullingSize
	{
		get
		{
			return m_cullingsize;
		}
		set
		{
			m_cullingsize = value;
		}
	}

	public Vector3 localSize
	{
		get
		{
			return m_localSize;
		}
		set
		{
			m_localSize = value;
		}
	}

	public bool AutoComputeCenterBias
	{
		get
		{
			return m_autoComputeCenterBias;
		}
		set
		{
			m_autoComputeCenterBias = value;
		}
	}

	public bool AutoComputeSize
	{
		get
		{
			return m_autoComputeSize;
		}
		set
		{
			m_autoComputeSize = value;
		}
	}

	public bool AdaptEffectLodToolCullingDistance
	{
		get
		{
			return m_adaptEffectLodToolCullingDistance;
		}
		set
		{
			m_adaptEffectLodToolCullingDistance = value;
		}
	}

	public EffectSpecifiedLevel EffectSpecifiedLevel
	{
		get
		{
			return m_effectSpecifiedLevel;
		}
		set
		{
			m_effectSpecifiedLevel = value;
		}
	}

	public bool QueryCheckIsEffectPrefab()
	{
		if (!TryGetComponent<EffectLODTool>(out var _))
		{
			return GetComponentsInChildren<EffectLODTool>() != null;
		}
		return true;
	}

	private void OnDrawGizmosSelected()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(transform.position + m_centerBias, m_size);
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(transform.position + m_cullingCenterBias, m_cullingsize);
		Gizmos.color = Color.green;
		Bounds bounds = CalculateLocalBoundToWorld(localBounds: new Bounds(Vector3.zero, m_localSize), pos: transform.position + m_cullingCenterBias, rotation: transform.rotation, scale: transform.localScale);
		Gizmos.DrawWireCube(bounds.center, bounds.size);
		Gizmos.color = color;
	}

	private Bounds CalculateArcheTypeBound(Quaternion worldRotation, Vector3 lossyScale, Vector3 size)
	{
		Quaternion quaternion = Quaternion.Inverse(worldRotation);
		Vector3 b = new Vector3((lossyScale.x != 0f) ? (1f / lossyScale.x) : 0f, (lossyScale.y != 0f) ? (1f / lossyScale.y) : 0f, (lossyScale.z != 0f) ? (1f / lossyScale.z) : 0f);
		Vector3 vector = size * 0.5f;
		Vector3 vector2 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector3 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector4 = new Vector3(((i & 1) == 0) ? (0f - vector.x) : vector.x, ((i & 2) == 0) ? (0f - vector.y) : vector.y, ((i & 4) == 0) ? (0f - vector.z) : vector.z);
			Vector3 rhs = Vector3.Scale(quaternion * vector4, b);
			vector2 = Vector3.Min(vector2, rhs);
			vector3 = Vector3.Max(vector3, rhs);
		}
		return new Bounds(Vector3.zero, vector3 - vector2);
	}

	private Bounds CalculateLocalBoundToWorld(Vector3 pos, Quaternion rotation, Vector3 scale, Bounds localBounds)
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS(pos, rotation, scale);
		Vector3 center = matrix4x.MultiplyPoint3x4(localBounds.center);
		Vector3 vector = new Vector3(Mathf.Abs(localBounds.extents.x), Mathf.Abs(localBounds.extents.y), Mathf.Abs(localBounds.extents.z));
		Vector3 vector2 = new Vector3(Mathf.Abs(matrix4x.m00) * vector.x + Mathf.Abs(matrix4x.m01) * vector.y + Mathf.Abs(matrix4x.m02) * vector.z, Mathf.Abs(matrix4x.m10) * vector.x + Mathf.Abs(matrix4x.m11) * vector.y + Mathf.Abs(matrix4x.m12) * vector.z, Mathf.Abs(matrix4x.m20) * vector.x + Mathf.Abs(matrix4x.m21) * vector.y + Mathf.Abs(matrix4x.m22) * vector.z);
		return new Bounds(center, vector2 * 2f);
	}
}
