using System;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class StoryBlackScreenBehaviour : TimelineSpanBehaviour, IStoryFragmentLifecycle
{
	public BlackScreenMode mode;

	public AnimationCurve animationCurve;

	public Color color = Color.black;

	public bool ignorePlayerClick;

	[HideInInspector]
	public double currentTime;

	private int m_ProfileHandleId;

	private BlackScreen m_BlackScreen;

	private string ClipName
	{
		get
		{
			if (Clip == null)
			{
				return "?";
			}
			return Clip.displayName;
		}
	}

	public float GetWeight(double duration)
	{
		float result = 0f;
		if (duration > 0.0)
		{
			float time = (float)(currentTime / duration);
			if (animationCurve != null)
			{
				result = animationCurve.Evaluate(time);
			}
		}
		return result;
	}

	public override void OnActionUpdate(float curTime)
	{
		currentTime = curTime;
		SetWeight(GetWeight(m_duration));
		SetMode(mode);
		SetColor(color);
		EnableBlackScreen(isEnable: true);
	}

	public override void OnActionStart()
	{
		if (ignorePlayerClick)
		{
			EnableInputSystem(enable: false);
		}
		else
		{
			EnableInputSystem(enable: true);
		}
		GetVolumeProfile((GameObject)m_Binding);
	}

	public override void OnActionStop()
	{
		EnableInputSystem(enable: true);
		EnableBlackScreen(isEnable: false);
		OnRelease();
	}

	public override void OnTimelineStop()
	{
		EnableInputSystem(enable: true);
	}

	public void OnPause(bool isPause)
	{
		if (ignorePlayerClick)
		{
			EnableInputSystem(isPause);
		}
	}

	private void EnableInputSystem(bool enable)
	{
		EventSystem eventSystem = EventSystem.current;
		if (eventSystem == null)
		{
			eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
		}
		if (eventSystem != null)
		{
			eventSystem.enabled = enable;
		}
	}

	private void OnRelease()
	{
		if (m_ProfileHandleId > 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandleId);
			m_ProfileHandleId = 0;
		}
		m_BlackScreen = null;
	}

	private void GetVolumeProfile(GameObject obj)
	{
		if (m_ProfileHandleId > 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandleId);
			m_ProfileHandleId = 0;
		}
		if (obj != null)
		{
			VolumeProfile volumeProfile = obj.GetComponent<Volume>()?.profile;
			if (volumeProfile != null)
			{
				m_ProfileHandleId = VolumeProfileManager.Add(volumeProfile);
				volumeProfile.TryGet<BlackScreen>(out m_BlackScreen);
			}
		}
	}

	public void SetWeight(float weight)
	{
		if (!(m_BlackScreen == null))
		{
			m_BlackScreen.weight.value = weight;
			m_BlackScreen.weight.overrideState = true;
		}
	}

	public void SetMode(BlackScreenMode mode)
	{
		if (!(m_BlackScreen == null))
		{
			m_BlackScreen.mode.value = mode;
			m_BlackScreen.mode.overrideState = true;
		}
	}

	public void SetColor(Color color)
	{
		if (!(m_BlackScreen == null))
		{
			m_BlackScreen.screenColor.value = color;
			m_BlackScreen.screenColor.overrideState = true;
		}
	}

	public void EnableBlackScreen(bool isEnable)
	{
		if (!(m_BlackScreen == null))
		{
			m_BlackScreen.isEnable.value = isEnable;
			m_BlackScreen.screenColor.overrideState = true;
			Camera camera = GetCamera();
			if (camera != null)
			{
				m_BlackScreen.aspectRatio.value = camera.aspect;
				m_BlackScreen.aspectRatio.overrideState = true;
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
		return UnityEngine.Object.FindObjectOfType<Camera>();
	}
}
