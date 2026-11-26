using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Story;

[DisallowMultipleComponent]
public class SphereRangeNpcFader : MonoBehaviour
{
	private const int k_ColliderCacheSize = 32;

	private const int k_NpcListCapacity = 8;

	[Tooltip("球体半径，在半径范围之内的NPC完全虚化")]
	public float sphereRadius = 2f;

	[Tooltip("虚化范围，球体半径外的缓冲范围，越往外越实，越往里越虚")]
	public float fadeRange = 1f;

	[Tooltip("虚化强度系数，越大虚化越明显越快")]
	[Range(1f, 5f)]
	public int fadeCoefficient = 1;

	private LayerMask collideNpcLayer;

	private List<AvatarBehaviour> m_currentNpcList = new List<AvatarBehaviour>(8);

	private List<AvatarBehaviour> m_previousNpcList = new List<AvatarBehaviour>(8);

	private Collider[] m_colliderCache = new Collider[32];

	private Dictionary<int, float> m_fadeValueCache = new Dictionary<int, float>(8);

	private void Awake()
	{
		collideNpcLayer = LayerMask.GetMask("Character", "CharacterHit");
	}

	private void OnDisable()
	{
		RestoreAllNpcVisibility();
	}

	private void RestoreAllNpcVisibility()
	{
		HashSet<AvatarBehaviour> hashSet = new HashSet<AvatarBehaviour>(m_currentNpcList);
		foreach (AvatarBehaviour previousNpc in m_previousNpcList)
		{
			if (previousNpc != null)
			{
				hashSet.Add(previousNpc);
			}
		}
		foreach (AvatarBehaviour item in hashSet)
		{
			item.renderBev.ApplyFade(1f, ERenderLayer.Camera);
			ChangeFadeAndNameBar(item.entityAgent.entityId, 1f, forceApply: true);
		}
		m_currentNpcList.Clear();
		m_previousNpcList.Clear();
		m_fadeValueCache.Clear();
	}

	private void LateUpdate()
	{
		ApplyNpcFade();
	}

	private void ApplyNpcFade()
	{
		m_currentNpcList.Clear();
		Vector3 position = transform.position;
		int num = Physics.OverlapSphereNonAlloc(position, sphereRadius + fadeRange, m_colliderCache, collideNpcLayer);
		for (int i = 0; i < num; i++)
		{
			PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(m_colliderCache[i]);
			if (entityFromCollider.entityHandle == null || entityFromCollider.entityHandle?.entity?.data == null)
			{
				continue;
			}
			NpcEntity entity = entityFromCollider.entityHandle.GetEntity<NpcEntity>();
			if (entity != null && entity.worldData != null && (entity.worldData.worldType == EWorldObjectType.Npc || entity.worldData.worldType == EWorldObjectType.NpcKiBo))
			{
				AvatarBehaviour avatarBehaviour = entity.avatarBehaviour;
				if (!(avatarBehaviour == null))
				{
					float distance = Vector3.Distance(position, entity.transform.position);
					float num2 = CalculateFadeValue(distance);
					avatarBehaviour.renderBev.ApplyFade(num2, ERenderLayer.Camera);
					ChangeFadeAndNameBar(avatarBehaviour.entityAgent.entityId, num2);
					m_currentNpcList.Add(avatarBehaviour);
				}
			}
		}
		ResetPreviousNpcFade();
		m_previousNpcList.Clear();
		m_previousNpcList.AddRange(m_currentNpcList);
	}

	private float CalculateFadeValue(float distance)
	{
		if (distance <= sphereRadius)
		{
			return 0f;
		}
		if (distance <= sphereRadius + fadeRange)
		{
			return Mathf.Pow((distance - sphereRadius) / fadeRange, fadeCoefficient);
		}
		return 1f;
	}

	private void ResetPreviousNpcFade()
	{
		foreach (AvatarBehaviour previousNpc in m_previousNpcList)
		{
			if (!(previousNpc == null) && !m_currentNpcList.Contains(previousNpc))
			{
				previousNpc.renderBev.ApplyFade(1f, ERenderLayer.Camera);
				int entityId = previousNpc.entityAgent.entityId;
				ChangeFadeAndNameBar(entityId, 1f);
				m_fadeValueCache.Remove(entityId);
			}
		}
	}

	private void ChangeFadeAndNameBar(int entityId, float fade, bool forceApply = false)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity != null && (forceApply || !m_fadeValueCache.TryGetValue(entityId, out var value) || !Mathf.Approximately(value, fade)))
		{
			m_fadeValueCache.set_Item(entityId, fade);
			GenericFloatTransmitArgs genericFloatTransmitArgs = ClassManager.Get<GenericFloatTransmitArgs>();
			genericFloatTransmitArgs.value = fade;
			aliveEntity.entity.Transmit(ETransmitType.ChangeWeaponFade, genericFloatTransmitArgs);
			genericFloatTransmitArgs.Free();
			genericFloatTransmitArgs = ClassManager.Get<GenericFloatTransmitArgs>();
			genericFloatTransmitArgs.value = fade;
			aliveEntity.entity.Transmit(ETransmitType.SetNameBarAlpha, genericFloatTransmitArgs);
			genericFloatTransmitArgs.Free();
		}
	}

	private void OnDrawGizmos()
	{
		if (enabled)
		{
			Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
			Gizmos.DrawSphere(transform.position, sphereRadius);
			Gizmos.color = new Color(0f, 0.5f, 1f, 0.15f);
			Gizmos.DrawSphere(transform.position, sphereRadius + fadeRange);
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(transform.position, 0.1f);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
		Gizmos.DrawWireSphere(transform.position, sphereRadius);
		Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
		Gizmos.DrawWireSphere(transform.position, sphereRadius + fadeRange);
	}
}
