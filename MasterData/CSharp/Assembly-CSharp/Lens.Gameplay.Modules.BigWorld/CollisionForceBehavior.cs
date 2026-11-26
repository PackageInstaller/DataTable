using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(2)]
public class CollisionForceBehavior : SkillBehaviorBase
{
	private ConfigCollisionForceBehaviorData m_data;

	private EntityHandle m_entity;

	private Action<Collision> m_collisionCallback;

	private readonly HashSet<int> m_hitIds = new HashSet<int>();

	private TriggerCallback m_triggerCallbacks;

	public override string behaviorName { get; set; } = "CollisionForceBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigCollisionForceBehaviorData>();
		m_entity = entity;
	}

	public override void Start()
	{
		base.Start();
		m_hitIds.Clear();
		m_collisionCallback = OnCollisionEnter;
		m_triggerCallbacks = GetTriggerCallback();
		if (!(m_triggerCallbacks == null))
		{
			m_triggerCallbacks.AddCollisionEnter(m_collisionCallback);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		Rigidbody rigidbody = collision.rigidbody;
		if (!(rigidbody == null) && !rigidbody.isKinematic && m_hitIds.Add(rigidbody.GetInstanceID()))
		{
			Vector3 normalized = (collision.transform.position - m_entity.entity.transform.position).normalized;
			rigidbody.AddForce(normalized * m_data.hitForce + Vector3.up * m_data.hitUpwardForce, ForceMode.Impulse);
		}
	}

	public override void End()
	{
		if (m_triggerCallbacks != null && m_collisionCallback != null)
		{
			m_triggerCallbacks.RemoveCollisionEnter(m_collisionCallback);
		}
		m_hitIds.Clear();
		base.End();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
		m_entity = null;
		if (m_triggerCallbacks != null && m_collisionCallback != null)
		{
			m_triggerCallbacks.RemoveCollisionEnter(m_collisionCallback);
		}
		m_collisionCallback = null;
		m_triggerCallbacks = null;
		m_hitIds.Clear();
	}

	private TriggerCallback GetTriggerCallback()
	{
		return m_entity.entity.transform.gameObject?.GetComponent<TriggerCallback>();
	}
}
