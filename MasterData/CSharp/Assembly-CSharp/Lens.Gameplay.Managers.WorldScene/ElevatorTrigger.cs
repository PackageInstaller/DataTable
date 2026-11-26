using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ElevatorTrigger : MonoBehaviour
{
	private TriggerCallback m_triggerCallback;

	private void Awake()
	{
		m_triggerCallback = GetComponent<TriggerCallback>();
		if (m_triggerCallback == null)
		{
			m_triggerCallback = gameObject.AddComponent<TriggerCallback>();
		}
		m_triggerCallback.collider = gameObject.GetComponent<BoxCollider>();
		m_triggerCallback.AddTriggerEnter(OnEnter);
		m_triggerCallback.AddCollisionProbeEnter(ECollisionMask.Hero, isTrigger: true, OnCollisionProbeEnter);
		m_triggerCallback.AddTriggerExit(OnExit);
		m_triggerCallback.AddCollisionProbeExit(ECollisionMask.Hero, isTrigger: true, OnCollisionProbeExit);
	}

	private void OnEnter(Collider other)
	{
		if (IsHero(other))
		{
			CameraManager.SetSoftZoneHeight(0.05f);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.Hero) != ECollisionMask.None)
		{
			CameraManager.SetSoftZoneHeight(0.05f);
		}
	}

	private void OnExit(Collider other)
	{
		if (IsHero(other))
		{
			CameraManager.SetSoftZoneHeight(0f, reset: true);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.Hero) != ECollisionMask.None)
		{
			CameraManager.SetSoftZoneHeight(0f, reset: true);
		}
	}

	private bool IsHero(Collider other)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(other);
		if (entityFromCollider.entityHandle != null)
		{
			return EntityManager.ControllingEntity == entityFromCollider.entityHandle;
		}
		return false;
	}
}
