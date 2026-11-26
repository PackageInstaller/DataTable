using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractSectorField : IWorldInteractField, ICollisionField, ICollisionComponent, IHandles, ICollisionTrigger, ISDF, ISDF<float3>
{
	private readonly WorldInteractHost m_Host;

	private readonly WorldInteractData m_Data;

	private float m_ConfiguredRange;

	private float m_Range;

	private readonly bool m_IsVirtualPoint;

	private Transform m_HostTransform;

	private float m_StartAngle;

	private float m_AngleRange;

	private float3 m_CenterWS;

	private float3 m_LastCenterWS;

	private float2 m_LastForwardXZ;

	private float m_LastScaledRange = -1f;

	private float2 m_AxisXZ;

	private float m_CosHalfAngle;

	private GCylinder m_CylinderWS = GCylinder.kDefault;

	private const float kCylinderHeight = 20f;

	private bool m_Disabled;

	public ECollisionMask kMask => ECollisionMask.WorldInteract;

	public bool FieldEnabled => !m_Disabled;

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	public void Disable()
	{
		m_Disabled = true;
	}

	public void FieldTick(float _deltaTime)
	{
		if (!m_Disabled)
		{
			UpdateField(force: false);
		}
	}

	public void UpdateField(bool force = true)
	{
		float3 float5;
		if (m_IsVirtualPoint)
		{
			float5 = m_Host.GetWorldPosition();
		}
		else
		{
			float5 = ((m_HostTransform != null) ? ((float3)m_HostTransform.position) : ((float3)m_Host.GetWorldPosition()));
		}
		float2 hostForwardXZ = GetHostForwardXZ();
		float num = m_ConfiguredRange * GetHostScale();
		if (force || !(math.lengthsq(float5 - m_LastCenterWS) < 0.0001f) || !(math.lengthsq(hostForwardXZ - m_LastForwardXZ) < 1E-06f) || !(math.abs(num - m_LastScaledRange) < 0.0001f))
		{
			m_CenterWS = float5;
			m_LastCenterWS = float5;
			m_LastForwardXZ = hostForwardXZ;
			m_LastScaledRange = num;
			m_Range = num;
			float3 origin = m_CenterWS - new float3(0f, m_Range * 0.5f, 0f);
			m_CylinderWS = new GCylinder(origin, new float3(0f, 1f, 0f), m_Range + 1.2f, m_Range);
			m_BoundsWS = m_CylinderWS.GetBoundingBox();
			float rad = math.radians(m_StartAngle);
			m_AxisXZ = Rotate2D(hostForwardXZ, rad);
			m_CosHalfAngle = math.cos(math.radians(m_AngleRange * 0.5f));
			((ICollisionField)this).UpdateField((ISDF)this, m_CylinderWS.GetBoundingBox());
		}
	}

	public float SDF(float3 _position)
	{
		float num = m_CylinderWS.SDF(_position);
		float2 float5 = new float2(_position.x - m_CenterWS.x, _position.z - m_CenterWS.z);
		float num2 = math.length(float5);
		if (math.clamp(math.dot((num2 > 0.0001f) ? (float5 / num2) : m_AxisXZ, m_AxisXZ), -1f, 1f) < m_CosHalfAngle)
		{
			return math.max(num, 1000000f);
		}
		return num;
	}

	public void DrawHandles()
	{
	}

	public WorldInteractSectorField(WorldInteractData data, WorldInteractHost host, float range, float startAngle, float angleRange)
	{
		m_Data = data;
		m_Host = host;
		m_ConfiguredRange = range;
		m_StartAngle = startAngle;
		m_AngleRange = angleRange;
		if (host.GetVirtualPoint() != null)
		{
			m_IsVirtualPoint = true;
		}
		else
		{
			WorldEntity worldEntity = host.GetWorldEntity();
			if (worldEntity != null && worldEntity.IsValid() && worldEntity.data != null && worldEntity.data.transform != null)
			{
				m_HostTransform = worldEntity.data.transform.GetRawTransform();
			}
		}
		UpdateField();
	}

	public WorldInteractData GetInteractData()
	{
		return m_Data;
	}

	public void UpdateRange(float range)
	{
		m_ConfiguredRange = range;
		UpdateField();
	}

	public void RebindHostTransform(Transform transform)
	{
		m_HostTransform = transform;
		UpdateField();
	}

	public void UpdateAngle(float startAngle, float angleRange)
	{
		m_StartAngle = startAngle;
		m_AngleRange = angleRange;
		UpdateField();
	}

	private float2 GetHostForwardXZ()
	{
		if (m_IsVirtualPoint)
		{
			return new float2(0f, 1f);
		}
		if (m_HostTransform != null)
		{
			Vector3 forward = m_HostTransform.forward;
			return math.normalizesafe(new float2(forward.x, forward.z), new float2(0f, 1f));
		}
		return new float2(0f, 1f);
	}

	private float GetHostScale()
	{
		if (!(m_HostTransform != null))
		{
			return 1f;
		}
		return math.abs(m_HostTransform.localScale.x);
	}

	private static float2 Rotate2D(float2 v, float rad)
	{
		float num = math.cos(rad);
		float num2 = math.sin(rad);
		return new float2(num * v.x - num2 * v.y, num2 * v.x + num * v.y);
	}
}
