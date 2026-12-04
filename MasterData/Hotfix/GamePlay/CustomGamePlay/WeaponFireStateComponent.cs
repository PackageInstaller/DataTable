using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class WeaponFireStateComponent : BaseComponent
{
	public bool m_WillStopFire = true;

	public AcInt m_FireCounts = 0;

	public bool m_IsAiming;

	public bool m_IsSkillDominateWeapon;

	public AcInt m_FireCountPersist = 0;

	public bool m_PreFireFlag;

	public FireMode m_CurrentFireMode;

	public override void OnReset()
	{
		m_WillStopFire = true;
		m_FireCounts = 0;
		m_IsAiming = false;
		m_FireCountPersist = 0;
		m_PreFireFlag = false;
		m_CurrentFireMode = FireMode.First;
		m_IsSkillDominateWeapon = false;
	}
}
