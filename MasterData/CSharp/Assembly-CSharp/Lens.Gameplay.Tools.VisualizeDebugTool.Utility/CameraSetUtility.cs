using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool.Utility;

public static class CameraSetUtility
{
	private static bool m_enable;

	public static bool open => m_enable;

	public static float fov { get; private set; }

	public static float dis { get; private set; }

	public static Vector3 offset { get; private set; }

	public static Vector2 clipPlane { get; private set; }

	public static Vector4 accelTime { get; private set; }

	public static bool customFov { get; private set; }

	public static bool customDis { get; private set; }

	public static bool customOffset { get; private set; }

	public static bool customClipPlane { get; private set; }

	public static bool customAccelTime { get; private set; }

	public static float defalutfov { get; private set; }

	public static Vector3 defalutoffset { get; private set; }

	public static Vector2 defaultClipPlane { get; private set; }

	public static Vector4 defaultAccelTime { get; private set; }

	public static void AllCameraIgnore(bool enable)
	{
		CameraManager.lookAtCameraIgnore = enable;
	}

	public static void ReturnFinalIgnore(bool enable)
	{
		CameraManager.resetIgnore = enable;
	}

	public static void SkillTimelineIgnore(bool enable)
	{
		CameraManager.timelineIgnore = enable;
	}

	public static void BreakIgnore(bool enable)
	{
		CameraManager.breakIgnore = enable;
	}

	public static void SwitchFovTimelineIgnore(bool enable)
	{
		CameraManager.switchFovTimelineIgnore = enable;
	}

	public static void PetTogetherSkillIgnore(bool enable)
	{
		CameraManager.petTogetherSkillIgnore = enable;
	}

	public static void BossParametersIgnore(bool enable)
	{
		CameraManager.bossParametersIgnore = enable;
	}

	public static void SetEnable(bool enable)
	{
		m_enable = enable;
		if (enable)
		{
			Init();
		}
	}

	private static void Init()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		fov = tactics.cineMachineCamera.m_Lens.FieldOfView;
		defalutfov = fov;
		dis = tactics.transposer.m_CameraDistance;
		offset = tactics.transposer.m_TrackedObjectOffset;
		defalutoffset = offset;
		clipPlane = new Vector2(tactics.cineMachineCamera.m_Lens.NearClipPlane, tactics.cineMachineCamera.m_Lens.FarClipPlane);
		defaultClipPlane = clipPlane;
		accelTime = new Vector4(tactics.pov.m_HorizontalAxis.m_AccelTime, tactics.pov.m_HorizontalAxis.m_DecelTime, tactics.pov.m_VerticalAxis.m_AccelTime, tactics.pov.m_VerticalAxis.m_DecelTime);
		defaultAccelTime = accelTime;
	}

	public static void LateUpdate()
	{
		if (!open)
		{
			return;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics.cameraType == ECameraType.NewWorld)
		{
			if (customFov)
			{
				tactics.SetCameraFov(fov);
			}
			if (customOffset)
			{
				tactics.SetCameraTrackedObjectOffset(offset);
			}
			if (customDis)
			{
				tactics.SetCameraDis(dis);
			}
			if (customClipPlane)
			{
				tactics.cineMachineCamera.m_Lens.NearClipPlane = clipPlane.x;
				tactics.cineMachineCamera.m_Lens.FarClipPlane = clipPlane.y;
			}
			if (customAccelTime)
			{
				tactics.pov.m_HorizontalAxis.m_AccelTime = accelTime.x;
				tactics.pov.m_HorizontalAxis.m_DecelTime = accelTime.y;
				tactics.pov.m_VerticalAxis.m_AccelTime = accelTime.z;
				tactics.pov.m_VerticalAxis.m_DecelTime = accelTime.w;
			}
		}
	}

	public static void EnableCustomFov(bool isEnabled)
	{
		customFov = isEnabled;
	}

	public static void EnableCustomDis(bool isEnabled)
	{
		customDis = isEnabled;
	}

	public static void EnableCustomOffset(bool isEnabled)
	{
		customOffset = isEnabled;
	}

	public static void EnableCustomClipPlane(bool isEnabled)
	{
		customClipPlane = isEnabled;
	}

	public static void EnableCustomAccelTime(bool isEnabled)
	{
		customAccelTime = isEnabled;
	}

	public static void ResetCustomClipPlane()
	{
		NewBigWorldCameraTacticsManager obj = CameraManager.GetTactics() as NewBigWorldCameraTacticsManager;
		obj.cineMachineCamera.m_Lens.NearClipPlane = defaultClipPlane.x;
		obj.cineMachineCamera.m_Lens.FarClipPlane = defaultClipPlane.y;
	}

	public static void ResetCustomAccelTime()
	{
		NewBigWorldCameraTacticsManager obj = CameraManager.GetTactics() as NewBigWorldCameraTacticsManager;
		obj.pov.m_VerticalAxis.m_AccelTime = defaultAccelTime.x;
		obj.pov.m_VerticalAxis.m_DecelTime = defaultAccelTime.y;
		obj.pov.m_HorizontalAxis.m_AccelTime = defaultAccelTime.z;
		obj.pov.m_HorizontalAxis.m_DecelTime = defaultAccelTime.w;
	}

	public static void ResetCustomOffset()
	{
		(CameraManager.GetTactics() as NewBigWorldCameraTacticsManager).SetCameraTrackedObjectOffset(defalutoffset);
	}

	public static void ResetCustomFov()
	{
		(CameraManager.GetTactics() as NewBigWorldCameraTacticsManager).SetCameraFov(defalutfov);
	}

	public static void SetCameraFov(float _fov)
	{
		if (open)
		{
			fov = _fov;
		}
	}

	public static void SetCameraNear(float _near)
	{
		if (open)
		{
			clipPlane = new Vector2(_near, clipPlane.y);
		}
	}

	public static void SetCameraFar(float _far)
	{
		if (open)
		{
			clipPlane = new Vector2(clipPlane.x, _far);
		}
	}

	public static void SetCameraOffset(Vector3 _offset)
	{
		if (open)
		{
			offset = _offset;
		}
	}

	public static void SetCameraAccelTime(Vector4 _accelTime)
	{
		if (open)
		{
			accelTime = _accelTime;
		}
	}

	public static void Reset()
	{
		if (open)
		{
			SetEnable(enable: false);
			(CameraManager.GetTactics() as NewBigWorldCameraTacticsManager)?.ResetCameraDirectionToCharacterOrientation();
			if (customClipPlane)
			{
				ResetCustomClipPlane();
			}
			if (customAccelTime)
			{
				ResetCustomAccelTime();
			}
		}
	}
}
