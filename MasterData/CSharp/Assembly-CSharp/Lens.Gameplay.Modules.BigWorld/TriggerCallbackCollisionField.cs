using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Framework;
using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerCallbackCollisionField : IClass, ICollisionFieldTrigger, ICollisionTrigger, ICollisionField, ICollisionComponent, IHandles
{
	private enum EShapeType
	{
		Sphere,
		Box,
		Capsule
	}

	private Transform m_Transform;

	private bool m_IsRegistered;

	private bool m_FieldEnabled = true;

	private int m_CachedEnterTimerSid;

	private Queue<Action<ICollisionProbe>> m_CachedEnterCallbacks;

	private EShapeType m_ShapeType;

	private float3 m_LocalCenter;

	private float m_LocalRadius;

	private float3 m_LocalExtents;

	private float m_LocalHeight;

	private float m_CachedRadius;

	private float3 m_CachedExtents;

	private float m_CachedHeight;

	private float3 m_CachedNormal;

	private bool m_UseTransformScale;

	private ValueChecker<float3> m_PositionChecker = new ValueChecker<float3>(float.MinValue);

	private ValueChecker<float3> m_ScaleChecker = new ValueChecker<float3>(float.MinValue);

	private readonly List<Action<ICollisionProbe>> m_EnterCallbacks = new List<Action<ICollisionProbe>>();

	private readonly List<Action<ICollisionProbe>> m_ExitCallbacks = new List<Action<ICollisionProbe>>();

	private readonly List<Action<ICollisionProbe>> m_StayCallbacks = new List<Action<ICollisionProbe>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public ECollisionMask kMask { get; private set; }

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	public HashSet<ICollisionProbe> m_TriggeredProbes { get; set; }

	public bool FieldEnabled => m_FieldEnabled;

	public bool HasCallbacks
	{
		get
		{
			if (m_EnterCallbacks.Count <= 0 && m_ExitCallbacks.Count <= 0)
			{
				return m_StayCallbacks.Count > 0;
			}
			return true;
		}
	}

	public void Init(ECollisionMask mask, Collider collider, Transform transform)
	{
		kMask = mask;
		m_Transform = transform;
		m_IsRegistered = false;
		m_FieldEnabled = true;
		CacheShapeParams(collider);
		Register();
	}

	public void Init(ECollisionMask mask, Transform transform, VirtualTriggerParam param)
	{
		kMask = mask;
		m_Transform = transform;
		m_IsRegistered = false;
		m_FieldEnabled = true;
		m_UseTransformScale = false;
		m_LocalCenter = param.center;
		switch (param.colliderType)
		{
		case EColliderType.Circle:
			m_ShapeType = EShapeType.Sphere;
			m_CachedRadius = param.radius;
			break;
		case EColliderType.Rectangle:
			m_ShapeType = EShapeType.Box;
			m_CachedExtents = new float3(param.size.x * 0.5f, param.height * 0.5f, param.size.y * 0.5f);
			break;
		case EColliderType.Capsule:
			m_ShapeType = EShapeType.Capsule;
			m_CachedRadius = param.radius;
			m_CachedHeight = math.max(0f, param.height - param.radius * 2f);
			m_CachedNormal = new float3(0f, 1f, 0f);
			break;
		}
		Register();
	}

	private void CacheShapeParams(Collider collider)
	{
		if (collider == null || m_Transform == null)
		{
			return;
		}
		if (!(collider is SphereCollider sphereCollider))
		{
			if (!(collider is BoxCollider boxCollider))
			{
				if (collider is CapsuleCollider capsuleCollider)
				{
					m_ShapeType = EShapeType.Capsule;
					m_UseTransformScale = true;
					m_LocalCenter = capsuleCollider.center;
					m_LocalRadius = capsuleCollider.radius;
					m_LocalHeight = capsuleCollider.height;
					m_CachedNormal = capsuleCollider.direction switch
					{
						0 => (float3)m_Transform.right, 
						1 => (float3)m_Transform.up, 
						2 => (float3)m_Transform.forward, 
						_ => (float3)m_Transform.up, 
					};
				}
				else
				{
					m_ShapeType = EShapeType.Box;
					m_UseTransformScale = false;
					m_LocalCenter = collider.bounds.center - m_Transform.position;
					m_CachedExtents = collider.bounds.extents;
				}
			}
			else
			{
				m_ShapeType = EShapeType.Box;
				m_UseTransformScale = true;
				m_LocalCenter = boxCollider.center;
				m_LocalExtents = boxCollider.size * 0.5f;
			}
		}
		else
		{
			m_ShapeType = EShapeType.Sphere;
			m_UseTransformScale = true;
			m_LocalCenter = sphereCollider.center;
			m_LocalRadius = sphereCollider.radius;
		}
		UpdateCachedShapeScale();
	}

	private bool UpdateCachedShapeScale()
	{
		if (!m_UseTransformScale)
		{
			return false;
		}
		float3 float5 = math.abs(m_Transform.lossyScale);
		if (!m_ScaleChecker.Check(float5))
		{
			return false;
		}
		switch (m_ShapeType)
		{
		case EShapeType.Sphere:
		{
			float num2 = math.max(float5.x, math.max(float5.y, float5.z));
			m_CachedRadius = m_LocalRadius * num2;
			break;
		}
		case EShapeType.Box:
			m_CachedExtents = m_LocalExtents * float5;
			break;
		case EShapeType.Capsule:
		{
			float num = math.max(float5.x, math.max(float5.y, float5.z));
			m_CachedRadius = m_LocalRadius * num;
			m_CachedHeight = math.max(0f, m_LocalHeight * num - m_CachedRadius * 2f);
			break;
		}
		}
		return true;
	}

	private void Register()
	{
		if (!m_IsRegistered)
		{
			UpdateFieldTransform();
			CollisionDispatcher.Register(this);
			m_IsRegistered = true;
		}
	}

	public void UnRegister()
	{
		if (m_IsRegistered)
		{
			CollisionDispatcher.UnRegister(this);
			m_IsRegistered = false;
		}
	}

	public void SetActive(bool active)
	{
		m_FieldEnabled = active;
		UpdateFieldTransform();
	}

	public void FieldTick(float _deltaTime)
	{
		UpdateFieldTransform();
		if (m_StayCallbacks.Count <= 0 || ((ICollisionTrigger)this).IsUnregistered)
		{
			return;
		}
		foreach (ICollisionProbe triggeredProbe in m_TriggeredProbes)
		{
			if (triggeredProbe is ICollisionTrigger { IsUnregistered: not false })
			{
				continue;
			}
			for (int i = 0; i < m_StayCallbacks.Count; i++)
			{
				m_StayCallbacks.get_Item(i)?.Invoke(triggeredProbe);
				if (((ICollisionTrigger)this).IsUnregistered)
				{
					return;
				}
				if (triggeredProbe is ICollisionTrigger { IsUnregistered: not false })
				{
					break;
				}
			}
		}
	}

	private void UpdateFieldTransform()
	{
		if (m_Transform == null)
		{
			return;
		}
		float3 float5 = m_Transform.TransformPoint(m_LocalCenter);
		bool flag = m_PositionChecker.Check(float5);
		bool flag2 = UpdateCachedShapeScale();
		if (flag || flag2)
		{
			switch (m_ShapeType)
			{
			case EShapeType.Sphere:
				this.UpdateField(new GSphere(float5, m_CachedRadius));
				break;
			case EShapeType.Box:
				this.UpdateField(new GBoxOriented(float5, m_CachedExtents, m_Transform.right, m_Transform.up));
				break;
			case EShapeType.Capsule:
				this.UpdateField(new GCapsule(float5, m_CachedRadius, m_CachedNormal, m_CachedHeight));
				break;
			}
		}
	}

	public void OnCollisionProbeEnter(ICollisionProbe _probe)
	{
		for (int i = 0; i < m_EnterCallbacks.Count; i++)
		{
			if (((ICollisionTrigger)this).IsUnregistered)
			{
				break;
			}
			if (_probe is ICollisionTrigger { IsUnregistered: not false })
			{
				break;
			}
			m_EnterCallbacks.get_Item(i)?.Invoke(_probe);
		}
	}

	public void OnCollisionProbeExit(ICollisionProbe _probe)
	{
		for (int i = 0; i < m_ExitCallbacks.Count; i++)
		{
			m_ExitCallbacks.get_Item(i)?.Invoke(_probe);
		}
	}

	public void AddEnterCallback(Action<ICollisionProbe> callback)
	{
		if (callback != null && !m_EnterCallbacks.Contains(callback))
		{
			m_EnterCallbacks.Add(callback);
			if (m_IsRegistered && m_TriggeredProbes != null && m_TriggeredProbes.Count > 0)
			{
				CacheEnterCallback(callback);
			}
		}
	}

	public void RemoveEnterCallback(Action<ICollisionProbe> callback)
	{
		if (callback != null)
		{
			m_EnterCallbacks.Remove(callback);
		}
	}

	public void AddExitCallback(Action<ICollisionProbe> callback)
	{
		if (callback != null && !m_ExitCallbacks.Contains(callback))
		{
			m_ExitCallbacks.Add(callback);
		}
	}

	public void RemoveExitCallback(Action<ICollisionProbe> callback)
	{
		if (callback != null)
		{
			m_ExitCallbacks.Remove(callback);
		}
	}

	public void AddStayCallback(Action<ICollisionProbe> callback)
	{
		if (callback != null && !m_StayCallbacks.Contains(callback))
		{
			m_StayCallbacks.Add(callback);
		}
	}

	public void RemoveStayCallback(Action<ICollisionProbe> callback)
	{
		if (callback != null)
		{
			m_StayCallbacks.Remove(callback);
		}
	}

	private void CacheEnterCallback(Action<ICollisionProbe> callback)
	{
		if (m_CachedEnterCallbacks == null)
		{
			m_CachedEnterCallbacks = new Queue<Action<ICollisionProbe>>();
		}
		m_CachedEnterCallbacks.Enqueue(callback);
		if (m_CachedEnterTimerSid == 0)
		{
			m_CachedEnterTimerSid = TimerMgr.instance.Once((float _) =>
			{
				FlushCachedEnterCallbacks();
			}, 0f);
		}
	}

	private void FlushCachedEnterCallbacks()
	{
		m_CachedEnterTimerSid = 0;
		if (m_CachedEnterCallbacks == null)
		{
			return;
		}
		Action<ICollisionProbe> action = default;
		while (m_CachedEnterCallbacks.TryDequeue(ref action))
		{
			if (((ICollisionTrigger)this).IsUnregistered)
			{
				continue;
			}
			foreach (ICollisionProbe triggeredProbe in m_TriggeredProbes)
			{
				if (!(triggeredProbe is ICollisionTrigger { IsUnregistered: not false }))
				{
					action?.Invoke(triggeredProbe);
					if (((ICollisionTrigger)this).IsUnregistered)
					{
						break;
					}
				}
			}
		}
	}

	public void OnReset()
	{
		UnRegister();
		if (m_CachedEnterTimerSid != 0)
		{
			TimerMgr.instance.Stop(m_CachedEnterTimerSid);
			m_CachedEnterTimerSid = 0;
		}
		m_CachedEnterCallbacks?.Clear();
		m_Transform = null;
		m_IsRegistered = false;
		m_FieldEnabled = true;
		m_LocalRadius = 0f;
		m_LocalExtents = default;
		m_LocalHeight = 0f;
		m_CachedRadius = 0f;
		m_CachedExtents = default;
		m_CachedHeight = 0f;
		m_CachedNormal = default;
		m_LocalCenter = default;
		m_UseTransformScale = false;
		m_PositionChecker.Set(float.MinValue);
		m_ScaleChecker.Set(float.MinValue);
		m_EnterCallbacks.Clear();
		m_ExitCallbacks.Clear();
		m_StayCallbacks.Clear();
	}
}
