using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class CameraInfoComponent : BaseComponent
{
	public uint CurrentCameraOwnerEntityId;

	public float WorldCameraFoV = 60f;

	public float3 TrackedObjectOffset;

	public float CameraDistance;

	public float3 CameraPosition;

	public float3 CameraRotation;

	public override void OnReset()
	{
		CurrentCameraOwnerEntityId = 0u;
		TrackedObjectOffset = float3.zero;
		CameraPosition = float3.zero;
		CameraRotation = float3.zero;
		CameraDistance = 0f;
	}
}
