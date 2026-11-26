using UnityEngine;

namespace Azur.Gameplay.UI;

public class MusicGameAnimVFXController : MonoBehaviour
{
	[SerializeField]
	private Animation m_Animation;

	[SerializeField]
	private float m_Duration = 1.5f;

	[SerializeField]
	private string m_MainAnimation;

	[SerializeField]
	private RectTransform m_RectTransform;

	private float m_Timer;

	private bool m_IsPlaying;

	public bool IsPlaying => m_IsPlaying;

	public void Play(Vector2 anchoredPosition)
	{
		Play();
		if (anchoredPosition != Vector2.negativeInfinity)
		{
			m_RectTransform.anchoredPosition = anchoredPosition;
		}
	}

	public void Play()
	{
		m_IsPlaying = true;
		gameObject.SetActive(value: false);
		gameObject.SetActive(value: true);
		transform.SetAsLastSibling();
		m_Animation.Play(m_MainAnimation);
		m_Timer = 0f;
	}

	public void Pause()
	{
		m_IsPlaying = false;
		AnimationState animationState = m_Animation.get_Item(m_MainAnimation);
		if ((bool)animationState)
		{
			animationState.speed = 0f;
		}
	}

	public void Resume()
	{
		m_IsPlaying = true;
		AnimationState animationState = m_Animation.get_Item(m_MainAnimation);
		if ((bool)animationState)
		{
			animationState.speed = 1f;
		}
	}

	public void Stop()
	{
		if (m_IsPlaying)
		{
			m_IsPlaying = false;
			m_Animation.Stop();
			gameObject.SetActive(value: false);
		}
	}

	public void UpdateLifeTime(float dt)
	{
		if (m_IsPlaying)
		{
			if (m_Timer >= m_Duration)
			{
				Stop();
			}
			else
			{
				m_Timer += dt;
			}
		}
	}
}
