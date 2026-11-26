using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Framework.Managers;

[Serializable]
public class RecordEntityLocationValue : IRecordValue
{
	[SerializeField]
	private float m_frameTime;

	[SerializeField]
	private Vector3 m_Position;

	[SerializeField]
	private Quaternion m_Rotation;

	[SerializeField]
	private int m_EntityId;

	public float frameTime => m_frameTime;

	public Vector3 position => m_Position;

	public Quaternion rotation => m_Rotation;

	public RecordEntityLocationValue(int entityId, float frameTime)
	{
		m_EntityId = entityId;
		m_frameTime = frameTime;
		m_Position = ((PlayerData)EntityManager.GetEntity(m_EntityId).entity.data).controllingEntity.entity.transform.position;
		m_Rotation = ((PlayerData)EntityManager.GetEntity(m_EntityId).entity.data).controllingEntity.entity.transform.rotation;
	}

	public void Playback(InputManager inputManager)
	{
		PlayerData obj = (EntityManager.GetEntity(m_EntityId).entity as AliveEntity).data as PlayerData;
		((AliveEntity)obj.controllingEntity.entity).SetPosition(position);
		((AliveEntity)obj.controllingEntity.entity).SetRotation(rotation);
	}
}
