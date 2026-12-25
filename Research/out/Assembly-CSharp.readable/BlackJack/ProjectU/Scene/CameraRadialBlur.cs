using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Scene;

[RequireComponent(typeof(Camera))]
public class CameraRadialBlur : MonoBehaviour
{
	private float m_overrideBlurFactor = -1f;

	[Header("模糊程度，不能过高")]
	[Range(0f, 0.05f)]
	public float m_blurFactor = 0.015f;

	[Header("模糊中心（0-1）屏幕空间，默认为中心点")]
	public Vector2 m_blurCenter = new Vector2(0.5f, 0.5f);

	private ScreenRadialBlur m_screenRadialBlurVolume;

	public float OverrideBlurFactor
	{
		get
		{
			return m_overrideBlurFactor;
		}
		set
		{
			m_overrideBlurFactor = value;
		}
	}

	public void OnEnable()
	{
		if (m_screenRadialBlurVolume == null)
		{
			PostProcessVolume componentInChildren = GetComponentInChildren<PostProcessVolume>();
			if (componentInChildren == null)
			{
				return;
			}
			m_screenRadialBlurVolume = componentInChildren.profile.GetSetting<ScreenRadialBlur>();
			if (m_screenRadialBlurVolume == null)
			{
				m_screenRadialBlurVolume = componentInChildren.profile.AddSettings<ScreenRadialBlur>();
			}
		}
		m_screenRadialBlurVolume.enabled.value = true;
		m_screenRadialBlurVolume.BlurFactor.overrideState = true;
		m_screenRadialBlurVolume.BlurFactor.value = m_blurFactor;
		float value = m_blurFactor;
		if ((double)OverrideBlurFactor > 0.0001)
		{
			value = OverrideBlurFactor;
			OverrideBlurFactor = -1f;
		}
		m_screenRadialBlurVolume.BlurFactor.value = value;
	}

	public void OnDisable()
	{
		if (m_screenRadialBlurVolume != null)
		{
			m_screenRadialBlurVolume.enabled.value = false;
		}
	}
}
