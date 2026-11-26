using CriWare;
using CriWare.CriTimeline.Mana;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.UI;

public class SplashScreenView : MonoBehaviour
{
	private CriManaMovieControllerForUI m_videoController;

	private PlayableDirector m_director;

	private float m_volume = 0.6f;

	private string m_region;

	public bool isLang;

	public string videoPath;

	private const string resourcesLangPath = "Assets/ResourcesLang/{0}/Video/{1}/{2}";

	private void Awake()
	{
		m_videoController = GetComponentInChildren<CriManaMovieControllerForUI>();
		m_director = GetComponentInChildren<PlayableDirector>();
	}

	public void Play()
	{
		if (m_videoController != null && !string.IsNullOrEmpty(videoPath) && m_director != null)
		{
			string empty = string.Empty;
			empty = "Standalone";
			string timelineMoviePath = videoPath;
			if (isLang)
			{
				timelineMoviePath = $"Assets/ResourcesLang/{InfoManager.Language}/Video/{empty}/{videoPath}";
			}
			SetTimelineMoviePath(timelineMoviePath);
			m_videoController.player.SetVolume(0f);
			m_director.Play();
		}
	}

	private void OnDestroy()
	{
		if (m_videoController != null)
		{
			m_videoController.Stop();
		}
	}

	private void SetTimelineMoviePath(string path)
	{
		TimelineAsset timelineAsset = m_director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			if (!(rootTrack is CriManaTrack criManaTrack))
			{
				continue;
			}
			foreach (TimelineClip clip in criManaTrack.GetClips())
			{
				CriManaClip criManaClip = clip.asset as CriManaClip;
				if (criManaClip != null)
				{
					criManaClip.m_moviePath = path;
				}
			}
		}
	}

	public void Init(float volume, string region)
	{
		m_volume = volume;
		m_region = region;
	}
}
