using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class ShatteredPlatformTrigger : MonoBehaviour
{
	public WorldItemVirtualStatesController controller;

	[SerializeField]
	private Collider groundCollider;

	public Action<bool> onActive;

	private bool m_IsOn;

	private void Update()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			if (controllingEntity.entity is HeroEntity heroEntity)
			{
				if (heroEntity.characterMovement.currentGround.collider == groundCollider)
				{
					TryEnter(heroEntity.characterMovement.collider);
				}
				else
				{
					TryLeave(heroEntity.characterMovement.collider);
				}
			}
		}
		else
		{
			TryLeave(null);
		}
	}

	private void TryEnter(Collider other)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(other);
		if (entityFromCollider.entityHandle != EntityManager.ControllingEntity)
		{
			return;
		}
		AliveEntity entity = entityFromCollider.entityHandle.GetEntity<AliveEntity>();
		if (entity != null && !(entity.transform.position.y < groundCollider.bounds.center.y))
		{
			Fsm state = entity.state;
			if (state != null && state.IsSprint())
			{
				OnCharacterLeave();
			}
			else
			{
				OnCharacterOn();
			}
		}
	}

	private void TryLeave(Collider other)
	{
		if ((bool)other)
		{
			PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(other);
			if (!other || entityFromCollider.entityHandle == EntityManager.ControllingEntity)
			{
				OnCharacterLeave();
			}
		}
		else
		{
			OnCharacterLeave();
		}
	}

	private void OnCharacterOn()
	{
		if (!m_IsOn)
		{
			m_IsOn = true;
			onActive?.Invoke(obj: true);
		}
	}

	private void OnCharacterLeave()
	{
		if (m_IsOn)
		{
			m_IsOn = false;
			onActive?.Invoke(obj: false);
		}
	}
}
