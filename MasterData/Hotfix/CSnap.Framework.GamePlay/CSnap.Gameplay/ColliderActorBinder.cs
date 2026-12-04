using UnityEngine;

namespace CSnap.Gameplay;

[RequireComponent(typeof(Collider))]
public class ColliderActorBinder : BaseMonoBehaviour
{
	public string Name = string.Empty;

	public Collider mCollider;

	[SerializeField]
	private EntityActor m_OwnerEntityActor;

	public EntityActor OwnerEntityActor => m_OwnerEntityActor;

	public bool IsBinded => m_OwnerEntityActor != null;

	private void Awake()
	{
		Name = gameObject.name;
	}

	public void BindColliderToEntityActor(EntityActor targetActor)
	{
		m_OwnerEntityActor = targetActor;
	}

	public void UnBindColliderToEntityActor()
	{
		m_OwnerEntityActor = null;
	}
}
