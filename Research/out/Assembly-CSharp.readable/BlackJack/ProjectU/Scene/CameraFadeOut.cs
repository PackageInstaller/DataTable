using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Scene;

[RequireComponent(typeof(Camera))]
public class CameraFadeOut : MonoBehaviour
{
	public bool m_isInTest;

	public int m_testDelaycount = 1;

	private float m_totalFadeTime;

	private float m_currentFadeTime;

	public RenderTexture m_renderTexture;

	private Action m_captureScreenEnd;

	private Action m_cameraFadeOutEnd;

	private ScreenBlend m_screenBlendVolume;

	public bool IsFading { get; private set; }

	private bool IsCapture { get; set; }

	public void OnEnable()
	{
		if (m_isInTest)
		{
			if (m_renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(m_renderTexture);
				m_renderTexture = null;
			}
			ExecuteCaptureScreen();
		}
	}

	public void ExecuteCaptureScreen(Action p1 = null)
	{
		IsCapture = true;
		enabled = true;
		m_captureScreenEnd = p1;
		if (m_renderTexture == null)
		{
			m_renderTexture = RenderTexture.GetTemporary(Screen.width >> 1, Screen.height >> 1);
		}
		int delayCount = ((!m_isInTest) ? 1 : m_testDelaycount);
		gameObject.GetComponent<PostProcessLayer>().ExecuteCaptureScreen(m_renderTexture, delayCount, () =>
		{
			IsCapture = false;
			if (m_captureScreenEnd != null)
			{
				StartCoroutine(DelayRunCaptureEndAction());
			}
		});
	}

	public IEnumerator DelayRunCaptureEndAction()
	{
		yield return null;
		if (m_captureScreenEnd != null)
		{
			m_captureScreenEnd();
			m_captureScreenEnd = null;
		}
	}

	public void ExecuteCameraFadeOut(float p1, Action p2 = null)
	{
		m_cameraFadeOutEnd = p2;
		m_totalFadeTime = p1;
		m_currentFadeTime = 0f;
		IsFading = true;
		enabled = true;
		PostProcessVolume componentInChildren = GetComponentInChildren<PostProcessVolume>();
		if (componentInChildren == null)
		{
			EndFadeOut();
			return;
		}
		m_screenBlendVolume = componentInChildren.profile.GetSetting<ScreenBlend>();
		if (m_screenBlendVolume == null)
		{
			m_screenBlendVolume = componentInChildren.profile.AddSettings<ScreenBlend>();
		}
		m_screenBlendVolume.enabled.value = true;
		m_screenBlendVolume.BlendTexture.overrideState = true;
		m_screenBlendVolume.BlendTexture.value = m_renderTexture;
		m_screenBlendVolume.BlendRatio.overrideState = true;
		m_screenBlendVolume.BlendRatio.value = 0f;
	}

	public IEnumerator CaptureScreen()
	{
		yield return new WaitForEndOfFrame();
		Camera component = GetComponent<Camera>();
		if (m_renderTexture == null)
		{
			m_renderTexture = RenderTexture.GetTemporary(Screen.width >> 1, Screen.height >> 1);
		}
		Graphics.Blit(component.activeTexture, m_renderTexture);
		if (m_captureScreenEnd != null)
		{
			IsCapture = false;
			m_captureScreenEnd();
			m_captureScreenEnd = null;
		}
	}

	public void Update()
	{
		if (IsFading && m_renderTexture != null)
		{
			m_currentFadeTime += Time.deltaTime;
			float value = Math.Min(1f, m_currentFadeTime / m_totalFadeTime);
			m_screenBlendVolume.BlendRatio.value = value;
			if (m_currentFadeTime > m_totalFadeTime)
			{
				EndFadeOut();
			}
		}
	}

	public void EndFadeOut()
	{
		m_currentFadeTime = 0f;
		IsFading = false;
		if (m_cameraFadeOutEnd != null)
		{
			m_cameraFadeOutEnd();
			m_cameraFadeOutEnd = null;
		}
		if (m_renderTexture != null)
		{
			RenderTexture.ReleaseTemporary(m_renderTexture);
			m_renderTexture = null;
		}
		if (m_screenBlendVolume != null)
		{
			m_screenBlendVolume.BlendTexture.value = null;
			m_screenBlendVolume.enabled.value = false;
		}
		enabled = false;
	}
}
