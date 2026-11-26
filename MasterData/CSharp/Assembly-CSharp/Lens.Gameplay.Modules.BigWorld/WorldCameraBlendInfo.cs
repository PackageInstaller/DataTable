using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct WorldCameraBlendInfo
{
	public Transform target;

	public Vector3 targetOffset;

	public Quaternion rotateOffset;

	public WorldCameraConst.EBlendStyle blendStyle;

	public float sight;

	public float fov;

	public float leftTime;

	public float duration;

	public bool isblending;

	public bool stayAtEnd;

	public ECameraArmDirType cameraArmDirType;

	public ERotationBlendType RotBlendType;

	public Vector3 PositionCache;

	public Vector3 Position
	{
		get
		{
			if (!(target == null))
			{
				return target.TransformPoint(targetOffset);
			}
			return targetOffset;
		}
	}

	public Quaternion Rotation
	{
		get
		{
			if (!(target == null))
			{
				return rotateOffset * target.rotation;
			}
			return rotateOffset;
		}
	}

	public void Clear()
	{
		target = null;
		targetOffset = Vector3.zero;
		rotateOffset = quaternion.identity;
		blendStyle = WorldCameraConst.EBlendStyle.EaseInOut;
		fov = WorldCommonCameraTacticsManager.DefaultFov;
		sight = WorldCommonCameraTacticsManager.DefaultSight;
		leftTime = 0f;
		duration = -1f;
		isblending = false;
		cameraArmDirType = ECameraArmDirType.Current;
		RotBlendType = ERotationBlendType.LookAtBlend;
		PositionCache = Vector3.zero;
	}
}
