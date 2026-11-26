using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public struct DormProcessDormCameraTrackParam : IDormProcessTrackParam
{
	public bool IsHasPos;

	public Vector3 CameraPos;

	public Vector3 CameraRot;

	public EDormProcessTrackType TrackType => EDormProcessTrackType.DormCamera;
}
