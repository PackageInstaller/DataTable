using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class ProjectileTagComponent : BaseComponent
{
	public uint m_SpawnFrame;

	public float3 m_InitScale = float3.zero;

	public float3 m_InitPos = float3.zero;

	public float3 m_InitRot = float3.zero;

	public float3 m_InitVelocity;

	public float3 m_InitRotationVelocity;

	public float m_MaxSpeed;

	public bool m_UseRigidbody;

	public float m_RigidbodyMass;

	public float m_InitialLifeSpan = -1f;

	public override void OnReset()
	{
		m_SpawnFrame = 0u;
		m_UseRigidbody = false;
		m_InitScale = float3.zero;
		m_InitPos = float3.zero;
		m_InitRot = float3.zero;
		m_InitVelocity = float3.zero;
		m_InitRotationVelocity = float3.zero;
		m_MaxSpeed = 0f;
		m_RigidbodyMass = 0f;
		m_InitialLifeSpan = 0f;
	}
}
