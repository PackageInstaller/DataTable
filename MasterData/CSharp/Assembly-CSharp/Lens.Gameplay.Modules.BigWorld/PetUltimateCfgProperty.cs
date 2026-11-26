using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetUltimateCfgProperty : IClass
{
	public bool _isCustomed;

	public bool _isPetCastPointEnemy;

	public MyVector3 _petUltimateCastPointAroundEnemy;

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

	public bool _isGrounded;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		_isCustomed = false;
		_petUltimateTimeSlowCurve = null;
		_petUltimateCommonCemeraHRotationCurve = null;
		_petUltimateCommonCemeraVRotationCurve = null;
		_petUltimateCommonCemeraDisCurve = null;
		_petUltimateCommonCemeraOffsetCurve = null;
		_petUltimateCommonCemeraFovCurve = null;
		_isGrounded = false;
	}
}
