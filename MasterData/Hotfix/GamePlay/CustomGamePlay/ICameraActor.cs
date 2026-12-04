using CSnap.Core;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

public interface ICameraActor : IEntityActor
{
	float3 GetWorldCameraPosition();

	float3 GetWorldCameraRotationEuler();

	quaternion GetWorldCameraRotationQuat();

	float3 GetWorldCameraForward();

	void CameraMonoUpdate(float deltaTime);

	bool PointIsVisible(float3 targetPoint);

	bool BoundsIsVisible(float3 boundsCenter, float3 boundsSize);

	bool TimeLineCameraIsPlaying();

	Transform CreateTimelineCamera(CameraSpawnParam param);

	void DestroyTimelineCamera(CameraSpawnParam param);

	void PlayCameraAnimation(BaseCameraAnimSpawnParam param);

	void StopCameraAnimation(BaseCameraAnimSpawnParam param);
}
