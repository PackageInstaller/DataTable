using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.Bowling;

[Obsolete("碰撞逻辑已移入Bowling.cs，改用CollisionDispatcher(SDF)方案")]
[RequireComponent(typeof(Rigidbody))]
public class BowlingCollisionTrigger : MonoBehaviour
{
	[SerializeField]
	private float force;

	[SerializeField]
	private int wave;

	[SerializeField]
	private int poId;

	private Rigidbody m_Rigidbody;

	private Collider m_PhysicCollider;

	private readonly List<Collider> m_AllColliders = new List<Collider>();

	private readonly List<Collider> m_PlayerColliders = new List<Collider>();

	private EntityHandle m_BowlingEntity;

	private Action<BowlingCollisionTrigger> m_OnTriggerCallback;

	private bool m_IsKnockedDown;

	public int Wave => wave;

	public int PoId => poId;

	private void Start()
	{
		m_Rigidbody = GetComponent<Rigidbody>();
		m_IsKnockedDown = false;
	}

	private void OnDestroy()
	{
		ClearColliders();
	}

	public void ResetKnockDownState()
	{
		m_IsKnockedDown = false;
	}

	public void RegisterTrigger(int curWave, PlayableObjectBase po, Action<BowlingCollisionTrigger> cb)
	{
		m_OnTriggerCallback = cb;
		wave = curWave;
		poId = po.id;
		if (po.TryGetWorldEntity(out var entityHandle))
		{
			m_BowlingEntity = entityHandle;
			if (m_BowlingEntity != null)
			{
				m_BowlingEntity.entity.data.SetCollisionType(4194304);
			}
		}
		else
		{
			MJLog.LogError("【保龄球】BowlingCollisionTrigger 无法获取保龄球实体, poId:{0}", poId, ELogModule.Playable);
		}
		GetAllColliders();
		EnableCollision();
	}

	private void GetAllColliders()
	{
		ClearColliders();
		if (m_BowlingEntity == null || !(m_BowlingEntity.GetEntity<AliveEntity>()?.model is ICollider collider) || !(EntityManager.ControllingEntity.entity is AliveEntity { model: ICollider model }))
		{
			return;
		}
		collider.GetAllColliders(m_AllColliders);
		foreach (Collider allCollider in m_AllColliders)
		{
			if (!allCollider.isTrigger)
			{
				m_PhysicCollider = allCollider;
				break;
			}
		}
		model.GetAllColliders(m_PlayerColliders);
	}

	private void ClearColliders()
	{
		m_AllColliders.Clear();
		m_PlayerColliders.Clear();
		m_PhysicCollider = null;
	}

	private void EnableCollision()
	{
		if ((object)m_PhysicCollider == null)
		{
			GetAllColliders();
		}
		if (!m_PhysicCollider || m_PlayerColliders.Count == 0)
		{
			return;
		}
		foreach (Collider playerCollider in m_PlayerColliders)
		{
			Physics.IgnoreCollision(m_PhysicCollider, playerCollider, ignore: false);
		}
	}

	public void DisableCollision()
	{
		if ((object)m_PhysicCollider == null)
		{
			GetAllColliders();
		}
		if (!m_PhysicCollider || m_PlayerColliders.Count == 0)
		{
			return;
		}
		foreach (Collider playerCollider in m_PlayerColliders)
		{
			Physics.IgnoreCollision(m_PhysicCollider, playerCollider, ignore: true);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!m_IsKnockedDown && m_PlayerColliders.Contains(other))
		{
			m_Rigidbody.AddForce(Vector3.up * force);
			m_IsKnockedDown = true;
			m_OnTriggerCallback?.Invoke(this);
		}
	}
}
