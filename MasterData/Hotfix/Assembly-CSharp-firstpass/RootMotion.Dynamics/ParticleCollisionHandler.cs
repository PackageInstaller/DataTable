using System.Collections.Generic;
using UnityEngine;

namespace RootMotion.Dynamics;

public class ParticleCollisionHandler : MonoBehaviour
{
	[Tooltip("PuppetMaster ragdoll layers to hit.")]
	public LayerMask ragdollLayers;

	[Tooltip("Multiplier for unpinning the puppet on particle hit (velocity.magnitude * colliderForce * unpin).")]
	public float unpin = 0.02f;

	private ParticleSystem PDHMIFOADMN;

	private List<ParticleCollisionEvent> GMCDILKNFAB = new List<ParticleCollisionEvent>();

	private void Start()
	{
		PDHMIFOADMN = GetComponent<ParticleSystem>();
		if (!PDHMIFOADMN.collision.sendCollisionMessages)
		{
			Debug.LogError("ParticleSystems with ParticleCollisionHandler need to have 'Send Collision Messages' enabled in the Collision module.");
		}
		if (PDHMIFOADMN.collision.colliderForce <= 0f)
		{
			Debug.LogError("ParticleSystems with ParticleCollisionHandler need to have 'Collider Force' > 0f in the Collision module.");
		}
		if ((int)PDHMIFOADMN.collision.collidesWith == 0)
		{
			Debug.LogError("ParticleSystems with ParticleCollisionHandler need to have 'Collides With' LayerMask set in the Collision module.");
		}
	}

	private void OnParticleCollision(GameObject FAGMGGJEEDO)
	{
		if (!enabled || !PEMJKOEHKGK.IFJABGMAMOB(ragdollLayers, FAGMGGJEEDO.layer))
		{
			return;
		}
		Collider component = FAGMGGJEEDO.GetComponent<Collider>();
		if (component.attachedRigidbody == null)
		{
			return;
		}
		MuscleCollisionBroadcaster component2 = component.attachedRigidbody.GetComponent<MuscleCollisionBroadcaster>();
		if (!(component2 == null))
		{
			int collisionEvents = PDHMIFOADMN.GetCollisionEvents(FAGMGGJEEDO, GMCDILKNFAB);
			for (int i = 0; i < collisionEvents; i++)
			{
				Vector3 intersection = GMCDILKNFAB.get_Item(i).intersection;
				float eILCJBCKGLE = GMCDILKNFAB.get_Item(i).velocity.magnitude * PDHMIFOADMN.collision.colliderForce * unpin;
				component2.NHMNKCHKFHM(eILCJBCKGLE, Vector3.zero, intersection);
			}
		}
	}
}
