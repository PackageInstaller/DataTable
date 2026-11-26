using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class BlackScreenManager : Singleton<BlackScreenManager>
{
	private bool m_IsSetuped;

	private int m_ProfileHandleId;

	private BlackScreen m_BlackScreen;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	public override void Dispose()
	{
		OnRelease();
		base.Dispose();
	}

	public static void LoadGameobject(GameObject go)
	{
		if (go == null || Singleton<BlackScreenManager>.p_instance == null)
		{
			return;
		}
		if (!Singleton<BlackScreenManager>.p_instance.m_IsSetuped)
		{
			Volume component = go.GetComponent<Volume>();
			if (component != null && component.profile != null)
			{
				Singleton<BlackScreenManager>.p_instance.m_ProfileHandleId = VolumeProfileManager.Add(component.profile);
				VolumeProfileManager.GetVolume(Singleton<BlackScreenManager>.p_instance.m_ProfileHandleId).sharedProfile.TryGet<BlackScreen>(out Singleton<BlackScreenManager>.p_instance.m_BlackScreen);
				component.enabled = false;
			}
		}
		Singleton<BlackScreenManager>.p_instance.m_IsSetuped = true;
	}

	private void OnRelease()
	{
		if (m_IsSetuped)
		{
			if (m_ProfileHandleId > 0)
			{
				VolumeProfileManager.Remove(m_ProfileHandleId);
				m_ProfileHandleId = 0;
			}
			m_BlackScreen = null;
		}
		m_IsSetuped = false;
	}

	public static void SetWeight(float weight)
	{
		if (Singleton<BlackScreenManager>.p_instance != null && Singleton<BlackScreenManager>.p_instance.m_IsSetuped && Singleton<BlackScreenManager>.p_instance.m_BlackScreen != null)
		{
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.weight.value = weight;
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.weight.overrideState = true;
		}
	}

	public static void SetMode(BlackScreenMode mode)
	{
		if (Singleton<BlackScreenManager>.p_instance != null && Singleton<BlackScreenManager>.p_instance.m_IsSetuped && Singleton<BlackScreenManager>.p_instance.m_BlackScreen != null)
		{
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.mode.value = mode;
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.mode.overrideState = true;
		}
	}

	public static void SetColor(Color color)
	{
		if (Singleton<BlackScreenManager>.p_instance != null && Singleton<BlackScreenManager>.p_instance.m_IsSetuped && Singleton<BlackScreenManager>.p_instance.m_BlackScreen != null)
		{
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.screenColor.value = color;
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.screenColor.overrideState = true;
		}
	}

	public static void EnableBlackScreen(bool isEnable)
	{
		if (Singleton<BlackScreenManager>.p_instance != null && Singleton<BlackScreenManager>.p_instance.m_IsSetuped && Singleton<BlackScreenManager>.p_instance.m_BlackScreen != null)
		{
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.active = isEnable;
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.isEnable.value = isEnable;
			Singleton<BlackScreenManager>.p_instance.m_BlackScreen.isEnable.overrideState = true;
			Camera camera = Singleton<BlackScreenManager>.p_instance.GetCamera();
			if (camera != null)
			{
				Singleton<BlackScreenManager>.p_instance.m_BlackScreen.aspectRatio.value = camera.aspect;
				Singleton<BlackScreenManager>.p_instance.m_BlackScreen.aspectRatio.overrideState = true;
			}
		}
	}

	private Camera GetCamera()
	{
		if (CameraManager.mainCamera != null)
		{
			return CameraManager.mainCamera;
		}
		if (Camera.main != null)
		{
			return Camera.main;
		}
		return Object.FindObjectOfType<Camera>();
	}
}
