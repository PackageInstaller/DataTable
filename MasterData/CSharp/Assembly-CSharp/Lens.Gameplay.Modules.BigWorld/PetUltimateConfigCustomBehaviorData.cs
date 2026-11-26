using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetUltimateConfigCustomBehaviorData : SkillBehaviorData
{
	public bool _isCustomedCfg;

	public bool _isCustomed;

	public MyVector3 _petUltimateCastPoint;

	public MyVector3 _petUltimateCastBackupPoint;

	public float _petUltimateTimeSlowDuration;

	public MyCurve _petUltimateTimeSlowCurve;

	public float _petUltimateIgnoreOperateDuration;

	public float _petUltimateCehekcRadius;

	public float _petUltimateCommonCemeraDuration;

	public float _petUltimateCommonCemeraStayTime;

	public float _petUltimateCommonCemeraResumeTime;

	public float _petUltimateCommonCemeraHRotation;

	public MyCurve _petUltimateCommonCemeraHRotationCurve;

	public float _petUltimateCommonCemeraVRotation;

	public MyCurve _petUltimateCommonCemeraVRotationCurve;

	public float _petUltimateCommonCemeraDis;

	public MyCurve _petUltimateCommonCemeraDisCurve;

	public MyVector3 _petUltimateCommonCemeraOffset;

	public MyCurve _petUltimateCommonCemeraOffsetCurve;

	public float _petUltimateCommonCemeraFov;

	public MyCurve _petUltimateCommonCemeraFovCurve;

	public float _petUltimateCommonCemeraPOVX;

	public float _petUltimateCommonCemeraPOVY;

	public MyVector3 _petUltimateCastPointAroundEnemy;

	public bool _isPetCastPointEnemy;

	public bool _isGrounded = true;

	public override Type runtimeType => typeof(PetUltimateConfigCustomBehavior);

	public override bool runOnRemote => true;
}
