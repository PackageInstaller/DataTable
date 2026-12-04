using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(fileName = "CameraShakeConfig.asset", menuName = "ProjectX/CameraShake")]
public class CameraShakeConfig : CameraEffectConfigBase
{
	[Tooltip("If it should affect camera and look at")]
	public bool affectPosition = true;

	public CameraShakePositionSettings shakePositionConfig = new CameraShakePositionSettings();

	[Tooltip("If it should affect the look at and not the position")]
	public bool affectLookAt;

	public CameraShakeRotationSettings shakeRotationConfig = new CameraShakeRotationSettings();

	public bool affectFov;

	public CameraShakeFovSettings shakeFovConfig = new CameraShakeFovSettings();

	public bool useCameraDirection = true;

	public AnimationCurve ShakeAttenuationCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public float aimingModeShakeRate = 1f;
}
