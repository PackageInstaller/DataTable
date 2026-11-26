using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class MainPlayerInteractProbe : ICollisionProbeTrigger, ICollisionTrigger, ICollisionProbe, ICollisionComponent
{
	private readonly float4 m_InvalidProbe = new float4(1E+09f, 1E+09f, 1E+09f, 0.1f);

	public readonly HashSet<ICollisionField> m_Interactions = new HashSet<ICollisionField>();

	public ECollisionMask kMask => (ECollisionMask)48;

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public HashSet<ICollisionField> m_TriggeredFields { get; set; }

	public float3 GetPosition()
	{
		GameObject gameObject = (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.model?.gameObject;
		if (gameObject == null)
		{
			return new float3(1E+09f, 1E+09f, 1E+09f);
		}
		Vector3 position = gameObject.transform.position;
		return new float3(position.x, position.y + 1.2f, position.z);
	}

	public float4 GetProbe()
	{
		GameObject gameObject = (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.model?.gameObject;
		if (gameObject == null)
		{
			return m_InvalidProbe;
		}
		Vector3 position = gameObject.transform.position;
		CapsuleCollider component = gameObject.GetComponent<CapsuleCollider>();
		if (component == null)
		{
			return new float4(position.x, position.y + 1.2f, position.z, 0.1f);
		}
		return new float4(position.x, position.y + 1.2f, position.z, 0.1f + component.radius);
	}

	public HashSet<ICollisionField> GetInteractions()
	{
		return m_Interactions;
	}

	public void OnCollisionFieldEnter(ICollisionField _field)
	{
		if ((_field is IWorldInteractField || _field is WorldInteractPresentationField || _field is WorldInteractOutlineField) && !m_Interactions.Contains(_field))
		{
			m_Interactions.Add(_field);
		}
	}

	public void OnCollisionFieldExit(ICollisionField _field)
	{
		if (_field is IWorldInteractField || _field is WorldInteractPresentationField || _field is WorldInteractOutlineField)
		{
			m_Interactions.Remove(_field);
		}
	}
}
