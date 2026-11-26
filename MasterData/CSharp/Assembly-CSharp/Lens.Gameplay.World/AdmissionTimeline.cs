using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.World;

[ExecuteInEditMode]
[RequireComponent(typeof(PlayableDirector))]
public class AdmissionTimeline : MonoBehaviour
{
	public PlayableDirector playableDirector;

	public Action onPlayeredHandler;

	private float m_playableTime;

	private bool m_isPlaying;

	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			playableDirector = GetComponent<PlayableDirector>();
			playableDirector.playOnAwake = false;
		}
	}

	public void Play()
	{
		if (Application.isPlaying)
		{
			m_isPlaying = true;
			m_playableTime = Time.time;
			playableDirector.Play();
		}
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
		if (Application.isPlaying && m_isPlaying && playableDirector != null && (double)(Time.time - m_playableTime) >= playableDirector.duration)
		{
			playableDirector.Stop();
			onPlayeredHandler?.Invoke();
			m_isPlaying = false;
		}
	}

	public void CloseTimeline()
	{
		if (Application.isPlaying)
		{
			playableDirector.Stop();
			onPlayeredHandler?.Invoke();
			m_isPlaying = false;
		}
	}

	public void Destory()
	{
		gameObject.SetActive(value: false);
	}
}
