using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotatePlate;

public struct RotatePlateInitData
{
	public string inCircleCfgStr;

	public string midCircleCfgStr;

	public string outCircleCfgStr;

	public int circlePosCount;

	public int posChangePerRotate;

	public int startPos;

	public int finishPos;

	public int cameraConfigId;

	public float cutInBlendTime;

	public float cutOutBlendTime;

	public float flowSpeed;

	public WorldCameraConst.EBlendStyle cameraBlendStyle;

	public string sfxFlowStart;

	public string sfxFlowStop;

	public string sfxCenterSpecial;

	public string sfxRotate;

	public Vector3 axisPos;

	public Quaternion axisRot;

	public float inCircleRadius;

	public float midCircleRadius;

	public float outCircleRadius;

	public float rotateSpeedAngle;

	public string mainObjLeftDoorNamePrefix;

	public string mainObjRightDoorNamePrefix;

	public string mainObjDoorPath;

	public string mainObjCenterPath;

	public float openDoorDistance;

	public float openDoorTime;

	public bool isFinishedBeforeStart;

	public Action onSuccess;

	public Action onStop;

	public Action onFinish;
}
