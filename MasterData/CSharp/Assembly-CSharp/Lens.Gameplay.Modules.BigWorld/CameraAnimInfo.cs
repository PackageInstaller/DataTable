using Cinemachine;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraAnimInfo
{
	public float duration;

	public float time;

	public bool isPlaying;

	public bool stayEnd;

	public CinemachineVirtualCamera tracedCamera;

	public Transform tracedBone;

	public int configId;

	public Transform centerObject;

	public WorldCameraConst.EBlendStyle enterBlendStyle;

	public float enterDuration;

	public WorldCameraConst.EBlendStyle exitBlendStyle;

	public float exitDuration;

	public void Clear()
	{
		configId = -1;
		duration = 0f;
		time = 0f;
		isPlaying = false;
		stayEnd = false;
		tracedCamera = null;
		tracedBone = null;
		centerObject = null;
		enterBlendStyle = WorldCameraConst.EBlendStyle.CutIn;
		enterDuration = 0f;
		exitBlendStyle = WorldCameraConst.EBlendStyle.CutIn;
		exitDuration = 0f;
	}
}
