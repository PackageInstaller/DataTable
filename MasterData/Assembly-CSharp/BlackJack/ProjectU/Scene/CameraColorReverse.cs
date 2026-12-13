using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Scene;

[RequireComponent(typeof(Camera))]
public class CameraColorReverse : MonoBehaviour
{
	[Header("是否置灰")]
	public bool m_isGray;

	private float m_duration;

	private ScreenColorReverse m_screenColorReverseVolume;

	protected void Update()
	{
		m_duration -= Time.unscaledDeltaTime;
		if (m_duration <= 0f)
		{
			End();
		}
	}

	public void StartScreenColorReverse(float _1, bool _1)
	{
		m_isGray = _1;
		m_duration = _1;
		enabled = true;
		PostProcessVolume componentInChildren = GetComponentInChildren<PostProcessVolume>();
		if (componentInChildren == null)
		{
			End();
			return;
		}
		m_screenColorReverseVolume = componentInChildren.profile.GetSetting<ScreenColorReverse>();
		if (m_screenColorReverseVolume == null)
		{
			m_screenColorReverseVolume = componentInChildren.profile.AddSettings<ScreenColorReverse>();
		}
		m_screenColorReverseVolume.enabled.value = true;
		m_screenColorReverseVolume.IsGray.overrideState = true;
		m_screenColorReverseVolume.IsGray.value = _1;
	}

	public void End()
	{
		if (m_screenColorReverseVolume != null)
		{
			m_screenColorReverseVolume.enabled.value = false;
		}
		enabled = false;
	}
}
