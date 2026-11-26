using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class PetUltimateConfigCustomBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigPetUltimateConfigCustomBehaviorData m_behaviorData;

	public override string behaviorName { get; set; } = "PetUltimateConfigCustomBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_behaviorData = data.ReadAs<ConfigPetUltimateConfigCustomBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		if (m_behaviorData._isCustomed && m_behaviorData._isCustomedCfg && m_entity.GetEntity<AliveEntity>().data is PetData petData)
		{
			PetUltimateCfgProperty petUltimateCfgProperty = petData.GetPetUltimateCfgProperty(nullAlloc: true);
			petUltimateCfgProperty._isCustomed = true;
			petUltimateCfgProperty._isPetCastPointEnemy = m_behaviorData._isPetCastPointEnemy;
			petUltimateCfgProperty._petUltimateCastPointAroundEnemy = m_behaviorData._petUltimateCastPointAroundEnemy;
			petUltimateCfgProperty._petUltimateCastPoint = m_behaviorData._petUltimateCastPoint;
			petUltimateCfgProperty._petUltimateCastBackupPoint = m_behaviorData._petUltimateCastBackupPoint;
			petUltimateCfgProperty._petUltimateTimeSlowDuration = m_behaviorData._petUltimateTimeSlowDuration;
			petUltimateCfgProperty._petUltimateTimeSlowCurve = m_behaviorData._petUltimateTimeSlowCurve.ToMyCurve();
			petUltimateCfgProperty._petUltimateIgnoreOperateDuration = m_behaviorData._petUltimateIgnoreOperateDuration;
			petUltimateCfgProperty._petUltimateCehekcRadius = m_behaviorData._petUltimateCehekcRadius;
			petUltimateCfgProperty._petUltimateCommonCemeraDuration = m_behaviorData._petUltimateCommonCemeraDuration;
			petUltimateCfgProperty._petUltimateCommonCemeraStayTime = m_behaviorData._petUltimateCommonCemeraStayTime;
			petUltimateCfgProperty._petUltimateCommonCemeraResumeTime = m_behaviorData._petUltimateCommonCemeraResumeTime;
			petUltimateCfgProperty._petUltimateCommonCemeraHRotation = m_behaviorData._petUltimateCommonCemeraHRotation;
			petUltimateCfgProperty._petUltimateCommonCemeraHRotationCurve = m_behaviorData._petUltimateCommonCemeraHRotationCurve.ToMyCurve();
			petUltimateCfgProperty._petUltimateCommonCemeraVRotation = m_behaviorData._petUltimateCommonCemeraVRotation;
			petUltimateCfgProperty._petUltimateCommonCemeraVRotationCurve = m_behaviorData._petUltimateCommonCemeraVRotationCurve.ToMyCurve();
			petUltimateCfgProperty._petUltimateCommonCemeraDis = m_behaviorData._petUltimateCommonCemeraDis;
			petUltimateCfgProperty._petUltimateCommonCemeraDisCurve = m_behaviorData._petUltimateCommonCemeraDisCurve.ToMyCurve();
			petUltimateCfgProperty._petUltimateCommonCemeraOffset = m_behaviorData._petUltimateCommonCemeraOffset;
			petUltimateCfgProperty._petUltimateCommonCemeraOffsetCurve = m_behaviorData._petUltimateCommonCemeraOffsetCurve.ToMyCurve();
			petUltimateCfgProperty._petUltimateCommonCemeraFov = m_behaviorData._petUltimateCommonCemeraFov;
			petUltimateCfgProperty._petUltimateCommonCemeraFovCurve = m_behaviorData._petUltimateCommonCemeraFovCurve.ToMyCurve();
			petUltimateCfgProperty._petUltimateCommonCemeraPOVX = m_behaviorData._petUltimateCommonCemeraPOVX;
			petUltimateCfgProperty._petUltimateCommonCemeraPOVY = m_behaviorData._petUltimateCommonCemeraPOVY;
			petUltimateCfgProperty._isGrounded = m_behaviorData._isGrounded;
		}
	}
}
