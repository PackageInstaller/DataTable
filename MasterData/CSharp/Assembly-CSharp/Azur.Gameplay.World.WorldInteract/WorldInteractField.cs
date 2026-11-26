using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractField : IWorldInteractField, ICollisionField, ICollisionComponent, IHandles, ICollisionTrigger
{
	private readonly WorldInteractHost m_Host;

	private readonly WorldInteractData m_Data;

	private float m_ConfiguredRange;

	private float m_Range;

	private readonly bool m_IsVirtualPoint;

	private Transform m_HostTransform;

	private bool m_Disabled;

	private bool m_Static;

	private const float kCylinderHeight = 20f;

	private float3 m_LastPosition = float3.zero;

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
		if (!m_Disabled && !m_Static)
		{
			UpdateField(_force: false);
		}
	}

	private void UpdateField(bool _force = true)
	{
		float num = m_ConfiguredRange * GetHostScale();
		bool flag = math.abs(num - m_Range) >= 0.0001f;
		m_Range = num;
		float3 float5;
		if (m_IsVirtualPoint)
		{
			float5 = m_Host.GetWorldPosition();
		}
		else
		{
			float5 = ((m_HostTransform != null) ? ((float3)m_HostTransform.position) : ((float3)m_Host.GetWorldPosition()));
		}
		if (!(math.lengthsq(float5 - m_LastPosition) < 0.0001f) || flag || _force)
		{
			m_LastPosition = float5;
			this.UpdateField(new GCylinder(float5 - new float3(0f, m_Range * 0.5f, 0f), kfloat3.up, m_Range + 1.2f, m_Range));
		}
	}

	public WorldInteractField(WorldInteractData data, WorldInteractHost host, float range)
	{
		m_Data = data;
		m_Host = host;
		m_ConfiguredRange = range;
		InteractType interactType = m_Data.InteractType;
		m_Static = interactType == InteractType.HitCollection || interactType == InteractType.SimpleCollection;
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

	private float GetHostScale()
	{
		if (!(m_HostTransform != null))
		{
			return 1f;
		}
		return math.abs(m_HostTransform.localScale.x);
	}
}
