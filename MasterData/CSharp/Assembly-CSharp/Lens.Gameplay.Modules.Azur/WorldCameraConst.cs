using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldCameraConst
{
	public enum ECameraAnimType
	{
		[InspectorName("美术镜头动画")]
		ArtCameraAnim = 1,
		[InspectorName("采样镜头动画")]
		OrbitCamera
	}

	public enum EBlendStyle
	{
		[InspectorName("瞬切")]
		CutIn,
		[InspectorName("线性")]
		Linear,
		[InspectorName("淡入")]
		EaseIn,
		[InspectorName("淡出")]
		EaseOut,
		[InspectorName("淡入淡出")]
		EaseInOut
	}

	public const string BlendStyle = "BlendStyle";

	public const string LookAt = "LookAt";

	public const string LookAtOffset = "LookAtOffset";

	public const string TargetOffset = "TargetOffset";

	public const string cameraArmDirType = "cameraArmDirType";

	public const string cameraArmRotation = "cameraArmRotation";

	public const string Fov = "Fov";

	public const string Sight = "Sight";

	public const string shakeType = "shakeType";

	public const string shakeStartTime = "shakeStartTime";

	public const string shakeTime = "shakeTime";

	public const string shakeRange = "shakeRange";

	public const string frequency = "frequency";

	public const string positionShakeRange = "positionShakeRange";

	public const string positionFrequency = "positionFrequency";

	public const string rotationShakeRange = "rotationShakeRange";

	public const string rotationFrequency = "rotationFrequency";

	public const string offset = "offset";

	public const string fadeOut = "fadeOut";

	public const string damping = "damping";

	public const string blurStartTime = "blurStartTime";

	public const string blurTime = "blurTime";

	public const string focusDistance = "focusDistance";

	public const string blurStrength = "blurStrength";

	public const string dollyTrackId = "dollyTrackId";

	public const string FollowStayEnd = "FollowStayEnd";

	public const string LookAtStayEnd = "LookAtStayEnd";

	public const string FromTable = "FromTable";

	public const string LookAtTargetMode = "LookAtTargetMode";

	public const string CameraType = "CameraType";

	public const string CameraFreeParameters = "CameraFreeParameters";

	public const string MaxDeflectionAngle = "MaxDeflectionAngle";

	public const string AutoExitDuration = "AutoExitDuration";

	public const string AutoExitBlendTime = "AutoExitBlendTime";

	public const string EnterBlendTime = "EnterBlendTime";

	public const string ExitBlendTime = "ExitBlendTime";

	public const string WaitTime = "WaitTime";

	public const string WaitEnter = "WaitEnter";

	public const string StayEnd = "StayEnd";

	public const string EnterBlendStyle = "EnterBlendStyle";

	public const string EnterDuration = "EnterDuration";

	public const string ExitBlendStyle = "ExitBlendStyle";

	public const string ExitDuration = "ExitDuration";

	public const float DEFAULT_FOV = 60f;

	public const string ART_CAMERA_ANIM_PATH = "Config/World/CameraAnim/ArtAnim/";

	public static CinemachineBlendDefinition.Style ToCinemachineBlendType(EBlendStyle style)
	{
		return style switch
		{
			EBlendStyle.CutIn => CinemachineBlendDefinition.Style.Cut, 
			EBlendStyle.Linear => CinemachineBlendDefinition.Style.Linear, 
			EBlendStyle.EaseIn => CinemachineBlendDefinition.Style.EaseIn, 
			EBlendStyle.EaseOut => CinemachineBlendDefinition.Style.EaseOut, 
			EBlendStyle.EaseInOut => CinemachineBlendDefinition.Style.EaseInOut, 
			_ => CinemachineBlendDefinition.Style.EaseInOut, 
		};
	}
}
