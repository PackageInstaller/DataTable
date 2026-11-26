using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.STP;

public class STPBehavior : MonoBehaviour, ICacheAble, ICollisionFieldTrigger, ICollisionTrigger, ICollisionField, ICollisionComponent, IHandles
{
	[SerializeField]
	private STPAsset m_STPAsset;

	private const float CHECK_STAY_INTERAL_TIME = 1f;

	private SphereCollider m_Collider;

	private Action<Collider> m_TriggerEnterCallback;

	private Action<ICollisionProbe> m_CollisionProbeEnterCb;

	private bool m_IsRegistered;

	private float m_CheckStayInteral;

	private float m_CheckStayTime;

	public bool cacheFlag { get; set; }

	public ECollisionMask kMask => (ECollisionMask)1026;

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	public HashSet<ICollisionProbe> m_TriggeredProbes { get; set; }

	public int ConfigID { get; private set; }

	public void Reset2Cache()
	{
		m_TriggerEnterCallback = null;
		m_CollisionProbeEnterCb = null;
		m_STPAsset = null;
		UnregisterCollisionField();
	}

	public void Init(TDWorldStp stpConfig, STPAsset stpAsset)
	{
		if (!m_Collider)
		{
			m_Collider = gameObject.AddComponent<SphereCollider>();
			gameObject.AddComponent<Rigidbody>().useGravity = false;
		}
		m_Collider.radius = stpConfig.radius;
		m_Collider.isTrigger = true;
		m_CheckStayInteral = UnityEngine.Random.Range(1f, 1.5f);
		Transform transform = base.transform;
		transform.name = $"STP-{stpConfig.id}";
		transform.position = stpConfig.Position;
		transform.eulerAngles = stpConfig.Rotation;
		m_STPAsset = stpAsset;
		ConfigID = stpConfig.id;
		RegisterCollisionField();
	}

	public void SetTriggerEnterCallback(Action<Collider> callback, Action<ICollisionProbe> probeCb)
	{
		m_TriggerEnterCallback = callback;
		m_CollisionProbeEnterCb = probeCb;
	}

	public void OnUpdate()
	{
		if (m_CheckStayTime <= 0f)
		{
			m_CheckStayTime = m_CheckStayInteral;
			if (m_TriggeredProbes != null && m_TriggeredProbes.Count > 0)
			{
				List<ICollisionProbe> list = AzurCollectionPool<List<ICollisionProbe>, ICollisionProbe>.Get();
				list.Clear();
				list.AddRange(m_TriggeredProbes);
				foreach (ICollisionProbe item in list)
				{
					m_CollisionProbeEnterCb?.Invoke(item);
				}
				list.Clear();
				AzurCollectionPool<List<ICollisionProbe>, ICollisionProbe>.Release(list);
			}
		}
		m_CheckStayTime -= GameTime.DeltaTime;
	}

	private void OnTriggerEnter(Collider other)
	{
		m_TriggerEnterCallback?.Invoke(other);
	}

	private void OnTriggerStay(Collider other)
	{
		if (m_CheckStayTime <= 0f)
		{
			m_TriggerEnterCallback?.Invoke(other);
		}
	}

	public void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		m_CollisionProbeEnterCb?.Invoke(probe);
	}

	private void UpdateFieldTransform()
	{
		float3 center = transform.position + m_Collider.center;
		this.UpdateField(new GSphere(center, m_Collider.radius));
	}

	private void RegisterCollisionField()
	{
		if (!m_IsRegistered && (bool)m_Collider)
		{
			UpdateFieldTransform();
			this.Register();
			m_IsRegistered = true;
		}
	}

	private void UnregisterCollisionField()
	{
		if (m_IsRegistered)
		{
			m_IsRegistered = false;
			this.UnRegister();
		}
	}
}
