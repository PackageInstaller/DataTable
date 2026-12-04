using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class CameraControllerComponent : BaseComponent
{
	public float WorldCameraFoV = 60f;

	public float3 WorldCameraRotation = 0;

	public float CameraSide = 1f;

	public int CurIDMs;

	public float NearClipPlane = 0.1f;

	public float FarClipPlane = 1000f;

	public bool IsCameraDistanceInit;

	public float CurrentCameraDistance;

	public float CurrentRoleAlpha = 1f;

	public List<CameraUtil.RemoveCameraEffectInfo> RemoveCameraEffectList = new List<CameraUtil.RemoveCameraEffectInfo>();

	public List<string> NewCameraEffectList = new List<string>();

	public List<float> NewCameraEffectAttenuationCurveXList = new List<float>();

	public override void OnReset()
	{
		CurIDMs = 0;
		NearClipPlane = 0.1f;
		FarClipPlane = 1000f;
		WorldCameraFoV = 60f;
		WorldCameraRotation = 0;
		CameraSide = 1f;
		IsCameraDistanceInit = false;
		CurrentCameraDistance = 0f;
		CurrentRoleAlpha = 1f;
		RemoveCameraEffectList.Clear();
		NewCameraEffectList.Clear();
		NewCameraEffectAttenuationCurveXList.Clear();
	}
}
