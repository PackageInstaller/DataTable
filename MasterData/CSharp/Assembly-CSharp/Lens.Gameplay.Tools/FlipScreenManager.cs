using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class FlipScreenManager : Singleton<FlipScreenManager>
{
	private bool m_IsSetuped;

	private int m_ProfileHandleId;

	private FlipScreen m_FlipScreen;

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
		if (go == null || Singleton<FlipScreenManager>.p_instance == null)
		{
			return;
		}
		if (!Singleton<FlipScreenManager>.p_instance.m_IsSetuped)
		{
			Volume component = go.GetComponent<Volume>();
			if (component != null && component.Profile != null)
			{
				VolumeProfile profile = component.profile;
				profile.TryGet<FlipScreen>(out Singleton<FlipScreenManager>.p_instance.m_FlipScreen);
				Singleton<FlipScreenManager>.p_instance.m_ProfileHandleId = VolumeProfileManager.Add(profile);
			}
		}
		Singleton<FlipScreenManager>.p_instance.m_IsSetuped = true;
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
			m_FlipScreen = null;
		}
		m_IsSetuped = false;
	}

	public static void SetMode(FlipScreenMode mode)
	{
		if (Singleton<FlipScreenManager>.p_instance != null && Singleton<FlipScreenManager>.p_instance.m_IsSetuped && Singleton<FlipScreenManager>.p_instance.m_FlipScreen != null)
		{
			Singleton<FlipScreenManager>.p_instance.m_FlipScreen.mode.value = mode;
			Singleton<FlipScreenManager>.p_instance.m_FlipScreen.mode.overrideState = true;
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
