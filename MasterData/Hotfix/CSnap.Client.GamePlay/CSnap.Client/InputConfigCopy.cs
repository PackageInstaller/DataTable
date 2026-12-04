using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class InputConfigCopy
{
	public Vector2 InputSensitivity;

	public Vector2 PCInputExtraSensitivity;

	public Vector2 ZoomInputSensitivity;

	public Vector2 OpenMirrorSensitivity;

	public float FovCoe;

	public float StartFov = 90f;

	public AnimationCurve InputRotationYawCurve_Normal;

	public AnimationCurve InputRotationPitchCurve_Normal;

	public AnimationCurve InputRotationYawCurve_Velocity;

	public AnimationCurve InputRotationPitchCurve_Velocity;

	public AnimationCurve InputRotationYawCurve_Distance;

	public AnimationCurve InputRotationPitchCurve_Distance;

	public AnimationCurve InputRotationDistanceCurve;

	public ERotationInputAccType InputAccType;

	public float FirstFrameRotateInputFactor;

	public float DistanceRotateMode_DistanceFactor;

	public float MoveInputDeadAreaRadius;

	public float MoveInputAngleThreshold;

	public bool IsOpenMoveAreaRoll;

	public float RollDistance;

	public bool SubBtnFire;

	public int SubBtnFireMode;

	public float2 SpeedModeCoe;

	public bool bIsOpenGyroscope;

	public float GyroscopePitchRotateSpeed = 7f;

	public float GyroscopeYawRotateSpeed = 7f;

	public bool GyroscopePitchReversal;

	public bool GyroscopeYawReversal;

	public float GyroSmooth;

	public float GyroDeadZone;

	public bool GyroWpTypeEnabled;

	public float GyroSensAR;

	public float GyroSensSMG;

	public float GyroSensSG;

	public float GyroSensMG;

	public float GyroSensP;

	public float GyroSensSR;

	public void InitByInputConfigSO(InputConfigS0 inputConfigS0)
	{
		if (!(inputConfigS0 == null))
		{
			InputSensitivity = inputConfigS0.InputSensitivity;
			PCInputExtraSensitivity = inputConfigS0.PCInputExtraSensitivity;
			ZoomInputSensitivity = inputConfigS0.ZoomInputSensitivity;
			OpenMirrorSensitivity = inputConfigS0.OpenMirrorSensitivity;
			InputAccType = inputConfigS0.InputAccType;
			FovCoe = inputConfigS0.FovCoe;
			StartFov = inputConfigS0.StartFov;
			SpeedModeCoe = inputConfigS0.SpeedModeCoe;
			bIsOpenGyroscope = inputConfigS0.bIsOpenGyroscope;
			GyroscopePitchRotateSpeed = inputConfigS0.GyroscopePitchRotateSpeed;
			GyroscopeYawRotateSpeed = inputConfigS0.GyroscopeYawRotateSpeed;
			GyroscopePitchReversal = inputConfigS0.GyroscopePitchReversal;
			GyroscopeYawReversal = inputConfigS0.GyroscopeYawReversal;
			FirstFrameRotateInputFactor = inputConfigS0.FirstFrameRotateInputFactor;
			DistanceRotateMode_DistanceFactor = inputConfigS0.DistanceRotateMode_DistanceFactor;
			MoveInputDeadAreaRadius = inputConfigS0.MoveInputDeadAreaRadius;
			MoveInputAngleThreshold = inputConfigS0.MoveInputAngleThreshold;
			IsOpenMoveAreaRoll = inputConfigS0.IsOpenMoveAreaRoll;
			RollDistance = inputConfigS0.RollDistance;
			InputRotationYawCurve_Normal = inputConfigS0.InputRotationYawCurve_Normal;
			InputRotationPitchCurve_Normal = inputConfigS0.InputRotationPitchCurve_Normal;
			InputRotationYawCurve_Velocity = inputConfigS0.InputRotationYawCurve_Velocity;
			InputRotationPitchCurve_Velocity = inputConfigS0.InputRotationPitchCurve_Velocity;
			InputRotationYawCurve_Distance = inputConfigS0.InputRotationYawCurve_Distance;
			InputRotationPitchCurve_Distance = inputConfigS0.InputRotationPitchCurve_Distance;
			InputRotationDistanceCurve = inputConfigS0.InputRotationDistanceCurve;
		}
	}
}
