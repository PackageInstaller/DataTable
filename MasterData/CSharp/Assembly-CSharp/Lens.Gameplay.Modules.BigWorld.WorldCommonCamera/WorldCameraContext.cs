using System;
using Cinemachine;
using Gameplay.Utility.CinemachineExtensions;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;

public class WorldCameraContext
{
	public struct FollowResult
	{
		public bool IsBlending;

		public Vector3 BlendTargetPos;

		public float BlendTargetSight;

		public Quaternion ArmDirAtAlphaOne;
	}

	public CinemachineCameraShake ShakeExtension;

	public DepthOfField DOFComp;

	public VolumeProfile VolumeProfile;

	public float DefaultFov;

	public float DefaultSight;

	public float CurrentTime;

	public bool Enable;

	private float m_CurrentSight = 3f;

	public FollowResult followResult;

	public bool lookAtBlending;

	public bool TrackOverride;

	public Action<WorldCameraShakeInfo> OnShakeInfoChanged;

	public Action OnShakeComplete;

	public Action<bool> OnFollowBlendComplete;

	public CinemachineVirtualCamera CineMachineCamera { get; private set; }

	public Transform RealFollow { get; private set; }

	public Transform RealLookAt { get; private set; }

	public Transform Follow { get; set; }

	public Transform LookAt { get; set; }

	public Vector3 CurrentPosition
	{
		get
		{
			return CineMachineCamera.transform.position;
		}
		set
		{
			CineMachineCamera.transform.position = value;
		}
	}

	public Quaternion CurrentRotation
	{
		get
		{
			return CineMachineCamera.transform.rotation;
		}
		set
		{
			CineMachineCamera.transform.rotation = value;
		}
	}

	public float CurrentSight
	{
		get
		{
			return m_CurrentSight;
		}
		set
		{
			m_CurrentSight = value;
		}
	}

	public float CurrentFOV
	{
		get
		{
			return CineMachineCamera.m_Lens.FieldOfView;
		}
		set
		{
			CineMachineCamera.m_Lens.FieldOfView = value;
		}
	}

	public static float GetAlpha(float curTime, float duration, WorldCameraConst.EBlendStyle style)
	{
		if (duration <= 0f)
		{
			return 1f;
		}
		float num = Mathf.Clamp(curTime / duration, 0f, 1f);
		switch (style)
		{
		case WorldCameraConst.EBlendStyle.CutIn:
			num = 1f;
			break;
		case WorldCameraConst.EBlendStyle.EaseIn:
			num = 1f - Mathf.Sin(MathF.PI * (1f - num) / 2f);
			break;
		case WorldCameraConst.EBlendStyle.EaseOut:
			num = Mathf.Sin(MathF.PI * num / 2f);
			break;
		case WorldCameraConst.EBlendStyle.EaseInOut:
			num = 0.5f * (Mathf.Sin(MathF.PI * (2f * num - 1f) / 2f) + 1f);
			break;
		}
		return Mathf.Clamp(num, 0f, 1f);
	}

	public void Initialize(CinemachineVirtualCamera cam, Transform realFollow, Transform realLookAt)
	{
		CineMachineCamera = cam;
		RealFollow = realFollow;
		RealLookAt = realLookAt;
		CurrentTime = 0f;
		followResult = default;
	}
}
