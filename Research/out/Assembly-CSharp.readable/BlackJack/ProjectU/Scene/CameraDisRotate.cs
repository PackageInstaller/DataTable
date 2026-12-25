using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Scene;

[RequireComponent(typeof(Camera))]
public class CameraDisRotate : MonoBehaviour
{
	[Header("扭曲程度")]
	public float m_twistFactor = 0.3f;

	private ScreenDisRotate m_rotateVolume;

	public void OnEnable()
	{
		if (m_rotateVolume == null)
		{
			PostProcessVolume componentInChildren = GetComponentInChildren<PostProcessVolume>();
			if (componentInChildren == null)
			{
				return;
			}
			m_rotateVolume = componentInChildren.profile.GetSetting<ScreenDisRotate>();
			if (m_rotateVolume == null)
			{
				m_rotateVolume = componentInChildren.profile.AddSettings<ScreenDisRotate>();
			}
		}
		m_rotateVolume.enabled.value = true;
		m_rotateVolume.twistFactor.overrideState = true;
		m_rotateVolume.twistFactor.value = m_twistFactor;
	}

	public void OnDisable()
	{
		if (m_rotateVolume != null)
		{
			m_rotateVolume.enabled.value = false;
		}
	}
}
