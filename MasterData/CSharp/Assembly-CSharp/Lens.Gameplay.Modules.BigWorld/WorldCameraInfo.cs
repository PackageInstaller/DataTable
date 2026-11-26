using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldCameraInfo
{
	public EWorldCameraMode cameraMode = EWorldCameraMode.Target;

	public float maxDeflectionAngle = 30f;

	public Vector3 cameraPosition;

	public Quaternion cameraRotation;

	public Vector3 targetOffset;

	public Vector3 lookAtOffset;

	public float sight = 3f;

	public ECameraArmDirType cameraArmDirType = ECameraArmDirType.FixedTargetDirection;

	public Quaternion cameraDirOffset;

	public float blendInTime;

	public float waitTime;

	public float blendOutTime;

	public float fov = 60f;

	public WorldCameraConst.EBlendStyle blendStyle;

	public int lookAtMode = 1;

	public int dollyTrackId;
}
