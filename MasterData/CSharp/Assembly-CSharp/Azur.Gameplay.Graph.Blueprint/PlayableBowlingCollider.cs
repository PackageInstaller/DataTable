using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("保龄球 碰撞操作", 0)]
[Category("世界/玩法")]
[Description("保龄球 碰撞操作")]
public class PlayableBowlingCollider : WorldEventNode
{
	private List<Collider> m_Colliders;

	private Collider m_PhysicCollider;

	private List<Collider> m_PlayerColliders;

	private int m_CachedColliderType;

	protected override void RegisterPorts()
	{
		AddFlowInput("开启碰撞", (Flow f) =>
		{
			if ((object)m_PhysicCollider == null)
			{
				GetColliders();
			}
			foreach (Collider playerCollider in m_PlayerColliders)
			{
				Physics.IgnoreCollision(m_PhysicCollider, playerCollider, ignore: false);
			}
		});
		AddFlowInput("关闭碰撞", (Flow f) =>
		{
			if ((object)m_PhysicCollider == null)
			{
				GetColliders();
			}
			foreach (Collider playerCollider2 in m_PlayerColliders)
			{
				Physics.IgnoreCollision(m_PhysicCollider, playerCollider2, ignore: true);
			}
		});
		AddFlowOutput("out");
	}

	protected override void OnStart()
	{
		m_CachedColliderType = entity.entity.data.collisionType;
		entity.entity.data.SetCollisionType(64);
	}

	protected override void OnStop()
	{
		entity.entity.data.SetCollisionType(m_CachedColliderType);
	}

	private void GetColliders()
	{
		if (m_Colliders == null)
		{
			m_Colliders = new List<Collider>();
		}
		if (m_PlayerColliders == null)
		{
			m_PlayerColliders = new List<Collider>();
		}
		if (!(entity?.GetEntity<AliveEntity>().model is ICollider collider) || !(EntityManager.ControllingEntity.entity is HeroEntity { model: ICollider model }))
		{
			return;
		}
		collider.GetAllColliders(m_Colliders);
		foreach (Collider collider2 in m_Colliders)
		{
			if (!collider2.isTrigger)
			{
				m_PhysicCollider = collider2;
				break;
			}
		}
		model.GetAllColliders(m_PlayerColliders);
	}
}
