using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityStandardAssets.ImageEffects;

namespace BlackJack.ProjectU.Scene;

[RequireComponent(typeof(Camera))]
public class CameraPostEffectHandler : MonoBehaviour
{
	private Camera m_mainCamera;

	private CameraRadialBlur m_cameraRadialBlur;

	private CameraColorReverse m_cameraColorReverse;

	private CameraFadeOut m_cameraFadeOut;

	private DistortionRender m_distortionRender;

	private DepthOfField m_depthOfFieldEffect;

	public Camera MainCamera
	{
		get
		{
			if (m_mainCamera == null)
			{
				m_mainCamera = ((gameObject == null) ? Camera.main : gameObject.GetComponent<Camera>());
			}
			return m_mainCamera;
		}
	}

	protected void Awake()
	{
		m_mainCamera = GetComponent<Camera>();
		UnityStandardAssets.ImageEffects.ScreenRadialBlur component = MainCamera.gameObject.GetComponent<UnityStandardAssets.ImageEffects.ScreenRadialBlur>();
		if (component != null)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
		UnityStandardAssets.ImageEffects.ScreenColorReverse component2 = MainCamera.gameObject.GetComponent<UnityStandardAssets.ImageEffects.ScreenColorReverse>();
		if (component2 != null)
		{
			UnityEngine.Object.DestroyImmediate(component2);
		}
		m_cameraRadialBlur = MainCamera.gameObject.GetComponent<CameraRadialBlur>();
		m_cameraColorReverse = MainCamera.gameObject.GetComponent<CameraColorReverse>();
		m_cameraFadeOut = MainCamera.gameObject.GetComponent<CameraFadeOut>();
		if (m_cameraRadialBlur != null)
		{
			UnityEngine.Object.DestroyImmediate(m_cameraRadialBlur);
		}
		if (m_cameraColorReverse != null)
		{
			UnityEngine.Object.DestroyImmediate(m_cameraColorReverse);
		}
		if (m_cameraFadeOut != null)
		{
			UnityEngine.Object.DestroyImmediate(m_cameraFadeOut);
		}
		m_cameraRadialBlur = MainCamera.gameObject.AddComponent<CameraRadialBlur>();
		m_cameraRadialBlur.enabled = false;
		m_cameraColorReverse = MainCamera.gameObject.AddComponent<CameraColorReverse>();
		m_cameraColorReverse.enabled = false;
		m_cameraFadeOut = MainCamera.gameObject.AddComponent<CameraFadeOut>();
		m_cameraFadeOut.enabled = false;
		m_distortionRender = MainCamera.gameObject.GetOrAddComponent<DistortionRender>();
		if (m_distortionRender.IsEmpty())
		{
			m_distortionRender.enabled = false;
		}
		PostProcessVolume componentInChildren = MainCamera.GetComponentInChildren<PostProcessVolume>();
		if (componentInChildren != null)
		{
			m_depthOfFieldEffect = componentInChildren.profile.GetSetting<DepthOfField>();
			if (m_depthOfFieldEffect == null)
			{
				m_depthOfFieldEffect = componentInChildren.profile.AddSettings<DepthOfField>();
				m_depthOfFieldEffect.focusDistance.value = 5f;
				m_depthOfFieldEffect.aperture.value = 10.5f;
				m_depthOfFieldEffect.focalLength.value = 85f;
				m_depthOfFieldEffect.kernelSize.value = KernelSize.Medium;
				m_depthOfFieldEffect.SetAllOverridesTo(state: true);
			}
			if (m_depthOfFieldEffect != null)
			{
				m_depthOfFieldEffect.enabled.value = false;
			}
		}
	}

	public void UnitySceneRadialBlur(bool _1, Vector2 _1, float _1 = 0f)
	{
		if (m_cameraRadialBlur == null)
		{
			m_cameraRadialBlur = MainCamera.gameObject.GetOrAddComponent<CameraRadialBlur>();
		}
		m_cameraRadialBlur.m_blurCenter = _1;
		m_cameraRadialBlur.m_blurFactor = _1;
		m_cameraRadialBlur.enabled = _1;
	}

	public void UnitySceneColorReverse(bool _1, bool _1)
	{
		if (m_cameraColorReverse == null)
		{
			m_cameraColorReverse = MainCamera.gameObject.GetOrAddComponent<CameraColorReverse>();
		}
		m_cameraColorReverse.m_isGray = _1;
		m_cameraColorReverse.enabled = _1;
	}

	public void UnitySceneColorReverse(float _1, bool _1)
	{
		if (m_cameraColorReverse == null)
		{
			m_cameraColorReverse = MainCamera.gameObject.GetOrAddComponent<CameraColorReverse>();
		}
		if ((double)_1 > 1E-05)
		{
			m_cameraColorReverse.StartScreenColorReverse(_1, _1);
		}
	}

	public void ExecuteCaptureScreen(Action _1 = null)
	{
		if (m_cameraFadeOut == null)
		{
			m_cameraFadeOut = MainCamera.gameObject.GetOrAddComponent<CameraFadeOut>();
		}
		if (m_cameraFadeOut != null)
		{
			m_cameraFadeOut.ExecuteCaptureScreen(_1);
		}
	}

	public void ExecuteCameraFadeOut(float _1, Action _1 = null)
	{
		if (m_cameraFadeOut == null)
		{
			m_cameraFadeOut = MainCamera.gameObject.GetOrAddComponent<CameraFadeOut>();
		}
		if (m_cameraFadeOut != null)
		{
			m_cameraFadeOut.ExecuteCameraFadeOut(_1, _1);
		}
	}

	public void AddDistortionEffect(GameObject _1)
	{
		if (m_distortionRender == null)
		{
			m_distortionRender = MainCamera.gameObject.GetOrAddComponent<DistortionRender>();
		}
		if (m_distortionRender != null)
		{
			m_distortionRender.AddDistortionEffect(_1);
		}
	}

	public void DelDistortionEffect(GameObject _1)
	{
		if (m_distortionRender == null)
		{
			m_distortionRender = MainCamera.gameObject.GetOrAddComponent<DistortionRender>();
		}
		if (m_distortionRender != null)
		{
			m_distortionRender.RemoveDistortionEffect(_1);
		}
	}

	public void EnableDepthOfFieldEffect(bool _1)
	{
		if (m_depthOfFieldEffect != null)
		{
			m_depthOfFieldEffect.enabled.value = _1;
		}
	}
}
