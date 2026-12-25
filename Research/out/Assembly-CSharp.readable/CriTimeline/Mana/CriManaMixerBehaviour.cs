using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using BlackJack.BJFramework.Runtime;
using CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace CriTimeline.Mana;

[Serializable]
public class CriManaMixerBehaviour : PlayableBehaviour
{
	private enum MovieMixerState
	{
		Preloading,
		Ready,
		Playing,
		Stopping,
		Stopped
	}

	private enum ClipState
	{
		Idle,
		Prepare,
		Play,
		Seek
	}

	internal PlayableDirector m_PlayableDirector;

	internal IEnumerable<TimelineClip> m_clips;

	internal CriManaMovieMaterial m_boundMovieMaterial;

	internal Dictionary<int, GCHandle> m_gcHandleList;

	internal bool m_frameSync;

	private static double cPreloadTimeSec = 1.0;

	private Guid? m_lastClipId;

	private double startTime = -1.0;

	private bool m_isPlayerPaused;

	private double m_currentSeekingFrameTime;

	private float m_originalAudioVolume = float.NaN;

	private float m_originalSubAudioVolume = float.NaN;

	private float m_originalExtraAudioVolume = float.NaN;

	private MovieMixerState m_movieMixerState = MovieMixerState.Stopped;

	private static bool IsEditMode => false;

	private void KeepAudioVolume(bool p1)
	{
		m_originalAudioVolume = (p1 ? m_boundMovieMaterial.player.GetVolume() : float.NaN);
		m_originalSubAudioVolume = (p1 ? m_boundMovieMaterial.player.GetSubAudioVolume() : float.NaN);
		m_originalExtraAudioVolume = (p1 ? m_boundMovieMaterial.player.GetExtraAudioVolume() : float.NaN);
	}

	private bool PlayMovie(CriManaClip p1, int p2, double p3)
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || m_boundMovieMaterial.player.status == Player.Status.StopProcessing || m_boundMovieMaterial.player.status == Player.Status.Error)
		{
			return false;
		}
		if (IsEditMode)
		{
			if (m_boundMovieMaterial is CriManaMovieController)
			{
				CriManaMovieController criManaMovieController = m_boundMovieMaterial as CriManaMovieController;
				if (criManaMovieController.target == null)
				{
					criManaMovieController.target = criManaMovieController.gameObject.GetComponent<Renderer>();
				}
				if (criManaMovieController.target == null)
				{
					Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieController: Please add a renderer to the GameObject or specify the target manually.");
					return false;
				}
			}
			else if (m_boundMovieMaterial is CriManaMovieControllerForUI)
			{
				CriManaMovieControllerForUI criManaMovieControllerForUI = m_boundMovieMaterial as CriManaMovieControllerForUI;
				if (criManaMovieControllerForUI.target == null)
				{
					criManaMovieControllerForUI.target = criManaMovieControllerForUI.gameObject.GetComponent<Graphic>();
				}
				if (criManaMovieControllerForUI.target == null)
				{
					Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieControllerForUI: Please add a renderer to the GameObject or specify the target manually.");
					return false;
				}
			}
		}
		if (p1 != null)
		{
			Guid guid = p1.guid;
			Guid? lastClipId = m_lastClipId;
			if (guid != lastClipId)
			{
				if (p1.m_movieData != null)
				{
					if (!p1.gcHandle.IsAllocated)
					{
						Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
						return false;
					}
					m_boundMovieMaterial.player.SetData(p1.gcHandle.AddrOfPinnedObject(), p1.m_movieData.bytes.LongLength);
				}
				else
				{
					string videoPath;
					if (string.IsNullOrEmpty(videoPath = GetVideoPath(p1.m_moviePath)))
					{
						return false;
					}
					m_boundMovieMaterial.player.SetFile(null, videoPath);
				}
				m_boundMovieMaterial.player.Loop(p1.m_loopWithinClip);
				m_lastClipId = p1.guid;
			}
			if (p2 > 0)
			{
				m_boundMovieMaterial.player.SetSeekPosition(p2);
			}
			else
			{
				m_boundMovieMaterial.player.SetSeekPosition(0);
				KeepAudioVolume(p1.m_fadeAudio);
			}
		}
		m_boundMovieMaterial.timerType = (m_frameSync ? Player.TimerType.User : Player.TimerType.Audio);
		m_boundMovieMaterial.player.Start();
		startTime = p3;
		m_isPlayerPaused = m_boundMovieMaterial.player.IsPaused();
		return true;
	}

	private bool PrepareMovie(CriManaClip p1)
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || m_boundMovieMaterial.player.status != Player.Status.Stop)
		{
			return false;
		}
		if (p1.m_movieData != null)
		{
			if (!p1.gcHandle.IsAllocated)
			{
				Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
				return false;
			}
			m_boundMovieMaterial.player.SetData(p1.gcHandle.AddrOfPinnedObject(), p1.m_movieData.bytes.LongLength);
		}
		else
		{
			string videoPath;
			if (string.IsNullOrEmpty(videoPath = GetVideoPath(p1.m_moviePath)))
			{
				return false;
			}
			m_boundMovieMaterial.player.SetFile(null, videoPath);
		}
		m_boundMovieMaterial.player.Loop(p1.m_loopWithinClip);
		m_boundMovieMaterial.player.SetSeekPosition(0);
		m_lastClipId = p1.guid;
		m_boundMovieMaterial.player.Prepare();
		KeepAudioVolume(p1.m_fadeAudio);
		return true;
	}

	private bool StopMovie()
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
		{
			return false;
		}
		m_boundMovieMaterial.player.Stop();
		m_lastClipId = null;
		m_isPlayerPaused = false;
		if (!float.IsNaN(m_originalAudioVolume))
		{
			m_boundMovieMaterial.player.SetVolume(m_originalAudioVolume);
			m_boundMovieMaterial.player.SetSubAudioVolume(m_originalSubAudioVolume);
			m_boundMovieMaterial.player.SetExtraAudioVolume(m_originalExtraAudioVolume);
		}
		return true;
	}

	private bool StopForSeekMovie()
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
		{
			return false;
		}
		m_boundMovieMaterial.player.StopForSeek();
		return true;
	}

	private static bool IsPlayerPreparing(Player p1)
	{
		Player.Status status = p1.status;
		if (status != Player.Status.Dechead && status != Player.Status.Prep)
		{
			return status == Player.Status.WaitPrep;
		}
		return true;
	}

	private static bool IsPlayerStopped(Player p1)
	{
		return p1.status == Player.Status.Stop;
	}

	private static bool IsPlayerError(Player p1)
	{
		return p1.status == Player.Status.Error;
	}

	private static bool IsPlayerReadyOrPlaying(Player p1)
	{
		if (p1.status != Player.Status.Ready && p1.status != Player.Status.ReadyForRendering)
		{
			return p1.status == Player.Status.Playing;
		}
		return true;
	}

	private IEnumerator ProcessFrameOnSeeking(TimelineClip p1, CriManaClip p2, double p3)
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || p1 == null || p2 == null)
		{
			yield break;
		}
		m_currentSeekingFrameTime = p3;
		yield return null;
		if (m_currentSeekingFrameTime != p3 || m_boundMovieMaterial.player == null)
		{
			yield break;
		}
		ForceSyncedStop();
		if (p2.m_movieData != null)
		{
			if (!p2.gcHandle.IsAllocated)
			{
				Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
				yield break;
			}
			if (p2.gcHandle.Target == null)
			{
				yield break;
			}
			m_boundMovieMaterial.player.SetData(p2.gcHandle.AddrOfPinnedObject(), p2.m_movieData.bytes.LongLength);
		}
		else
		{
			string videoPath;
			if (string.IsNullOrEmpty(videoPath = GetVideoPath(p2.m_moviePath)))
			{
				yield break;
			}
			m_boundMovieMaterial.player.SetFile(null, videoPath);
		}
		int seekFrame = p2.GetSeekFrame(p3 - p1.start, p2.m_loopWithinClip);
		m_boundMovieMaterial.player.SetSeekPosition(seekFrame);
		PausePlayer(p1: true);
		m_boundMovieMaterial.player.Start();
		m_lastClipId = p2.guid;
		bool movieInfoReplaced = false;
		while (IsPlayerPreparing(m_boundMovieMaterial.player) || !m_boundMovieMaterial.player.HasRenderedNewFrame())
		{
			yield return null;
			if (m_boundMovieMaterial.player == null)
			{
				yield break;
			}
			if (m_currentSeekingFrameTime != p3)
			{
				break;
			}
			m_boundMovieMaterial.PlayerManualUpdate();
			m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
			if (!movieInfoReplaced && IsPlayerReadyOrPlaying(m_boundMovieMaterial.player))
			{
				p2.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
				movieInfoReplaced = true;
			}
			if (IsPlayerError(m_boundMovieMaterial.player))
			{
				Debug.LogError("[CRIWARE] An error has occured while preparing a frame.");
				break;
			}
		}
		ForceSyncedStop(p1: true);
	}

	private void ForceSyncedStop(bool p1 = false)
	{
		if (m_boundMovieMaterial.player != null)
		{
			if (p1)
			{
				m_boundMovieMaterial.player.StopForSeek();
			}
			else
			{
				m_boundMovieMaterial.player.Stop();
			}
			while (!IsPlayerStopped(m_boundMovieMaterial.player))
			{
				m_boundMovieMaterial.PlayerManualUpdate();
			}
			m_boundMovieMaterial.PlayerManualUpdate();
			m_isPlayerPaused = false;
		}
	}

	public override void ProcessFrame(Playable p1, FrameData p2, object p3)
	{
		if (p1.GetInputCount() <= 0 || p3 == null)
		{
			return;
		}
		if (m_PlayableDirector.state == PlayState.Paused)
		{
			PausePlayer(p1: true);
		}
		else
		{
			PausePlayer(p1: false);
		}
		double time = m_PlayableDirector.time;
		ClipState clipState = ClipState.Idle;
		TimelineClip timelineClip = null;
		CriManaClip criManaClip = null;
		foreach (TimelineClip clip in m_clips)
		{
			if (time >= clip.start && time < clip.end)
			{
				clipState = ((!IsEditMode || m_PlayableDirector.state != PlayState.Paused) ? ClipState.Play : ClipState.Seek);
				timelineClip = clip;
				break;
			}
			if (time >= clip.start - cPreloadTimeSec && time <= clip.start)
			{
				if (m_PlayableDirector.state == PlayState.Playing)
				{
					clipState = ClipState.Prepare;
				}
				timelineClip = clip;
			}
		}
		if (clipState != ClipState.Idle)
		{
			if (timelineClip != null)
			{
				criManaClip = timelineClip.asset as CriManaClip;
			}
			if (timelineClip == null || criManaClip == null)
			{
				Debug.LogWarning("[CRIWARE] Timeline / Mana: null clip");
				return;
			}
		}
		switch (clipState)
		{
		case ClipState.Seek:
			StartCorutine(ProcessFrameOnSeeking(timelineClip, criManaClip, time));
			return;
		case ClipState.Idle:
			StopMovie();
			m_boundMovieMaterial.PlayerManualUpdate();
			return;
		}
		Player.Status status = m_boundMovieMaterial.player.status;
		switch (m_movieMixerState)
		{
		case MovieMixerState.Stopped:
			switch (clipState)
			{
			case ClipState.Prepare:
				if (PrepareMovie(criManaClip))
				{
					m_movieMixerState = MovieMixerState.Preloading;
				}
				break;
			case ClipState.Play:
				if (PlayMovie(criManaClip, criManaClip.GetSeekFrame(time - timelineClip.start, criManaClip.m_loopWithinClip), time))
				{
					m_movieMixerState = MovieMixerState.Playing;
				}
				break;
			}
			break;
		case MovieMixerState.Preloading:
			if (clipState != ClipState.Prepare && clipState != ClipState.Play)
			{
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
			}
			else if (status == Player.Status.Ready || status == Player.Status.ReadyForRendering)
			{
				if (m_boundMovieMaterial.player.movieInfo != null)
				{
					m_movieMixerState = MovieMixerState.Ready;
				}
				else if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
			}
			else
			{
				m_boundMovieMaterial.PlayerManualUpdate();
			}
			break;
		case MovieMixerState.Ready:
			if (clipState == ClipState.Play || clipState == ClipState.Seek)
			{
				Guid guid = criManaClip.guid;
				Guid? lastClipId = m_lastClipId;
				if (lastClipId.HasValue && guid == lastClipId.GetValueOrDefault() && PlayMovie(null, criManaClip.GetSeekFrame(time - timelineClip.start, criManaClip.m_loopWithinClip), time))
				{
					m_movieMixerState = MovieMixerState.Playing;
				}
			}
			if (clipState != ClipState.Idle)
			{
				Guid guid = criManaClip.guid;
				Guid? lastClipId = m_lastClipId;
				if (!(guid != lastClipId))
				{
					break;
				}
			}
			if (StopMovie())
			{
				m_movieMixerState = MovieMixerState.Stopping;
			}
			break;
		case MovieMixerState.Playing:
			if (clipState == ClipState.Play)
			{
				Guid guid = criManaClip.guid;
				Guid? lastClipId = m_lastClipId;
				if (!(guid != lastClipId))
				{
					if (clipState != ClipState.Idle && !criManaClip.IsMovieInfoReady && (status == Player.Status.Ready || status == Player.Status.ReadyForRendering || status == Player.Status.Playing))
					{
						criManaClip.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
					}
					if (m_boundMovieMaterial.timerType == Player.TimerType.User)
					{
						uint num2 = (uint)((time - startTime) * 1000.0);
						m_boundMovieMaterial.player.UpdateWithUserTime(num2, 1000uL);
					}
					break;
				}
			}
			if (StopMovie())
			{
				m_movieMixerState = MovieMixerState.Stopping;
			}
			break;
		case MovieMixerState.Stopping:
			if (m_boundMovieMaterial.timerType == Player.TimerType.User)
			{
				uint num = (uint)((time - startTime) * 1000.0);
				m_boundMovieMaterial.player.UpdateWithUserTime(num, 1000uL);
			}
			if (status == Player.Status.Stop)
			{
				m_movieMixerState = MovieMixerState.Stopped;
			}
			break;
		}
		if (m_boundMovieMaterial != null && m_boundMovieMaterial.player != null)
		{
			IEnumerator enumerator2 = seekPlaybackEnumerator();
			do
			{
				if (startTime >= 0.0)
				{
					m_boundMovieMaterial.PlayerManualUpdate();
				}
			}
			while (enumerator2.MoveNext());
			if (m_boundMovieMaterial.renderMode == CriManaMovieMaterial.RenderMode.Always)
			{
				m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
			}
		}
		float num3 = Mathf.Min(criManaClip.m_fadeinCurve.Evaluate(Mathf.Approximately(criManaClip.m_fadeinDuration, 0f) ? 1f : Mathf.InverseLerp((float)timelineClip.start, (float)timelineClip.start + criManaClip.m_fadeinDuration, (float)time)), criManaClip.m_fadeoutCurve.Evaluate(Mathf.Approximately(criManaClip.m_fadeoutDuration, 0f) ? 0f : Mathf.InverseLerp((float)timelineClip.end - criManaClip.m_fadeoutDuration, (float)timelineClip.end, (float)time)));
		if (!float.IsNaN(m_originalAudioVolume) && m_movieMixerState == MovieMixerState.Playing)
		{
			m_boundMovieMaterial.player.SetVolume(num3 * m_originalAudioVolume);
			m_boundMovieMaterial.player.SetSubAudioVolume(num3 * m_originalSubAudioVolume);
			m_boundMovieMaterial.player.SetExtraAudioVolume(num3 * m_originalExtraAudioVolume);
		}
		m_boundMovieMaterial.material.SetFloat("_Transparency", 1f - num3);
	}

	private IEnumerator seekPlaybackEnumerator()
	{
		if (m_PlayableDirector.state != PlayState.Playing)
		{
			Player.Status status = m_boundMovieMaterial.player.status;
			if ((uint)(status - 1) <= 2u || status == Player.Status.StopProcessing)
			{
				yield return 0;
			}
		}
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		base.OnBehaviourPlay(p1, p2);
		PausePlayer(p1: false);
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		base.OnBehaviourPause(p1, p2);
		PausePlayer(p1: true);
	}

	private void PausePlayer(bool p1)
	{
		if (!(m_boundMovieMaterial == null) && m_boundMovieMaterial.player != null && m_isPlayerPaused != p1)
		{
			m_boundMovieMaterial.player.Pause(p1);
			m_isPlayerPaused = p1;
		}
	}

	public override void OnGraphStart(Playable p1)
	{
		base.OnGraphStart(p1);
		if (IsEditMode && m_boundMovieMaterial != null)
		{
			m_boundMovieMaterial.PlayerManualInitialize();
			m_boundMovieMaterial.PlayerManualSetup();
			m_boundMovieMaterial.RenderTargetManualSetup();
		}
		m_gcHandleList = new Dictionary<int, GCHandle>();
		foreach (TimelineClip clip in m_clips)
		{
			CriManaClip criManaClip = clip.asset as CriManaClip;
			if (!(criManaClip.m_movieData == null))
			{
				if (!m_gcHandleList.ContainsKey(criManaClip.m_movieData.GetInstanceID()))
				{
					criManaClip.gcHandle = GCHandle.Alloc(criManaClip.m_movieData.bytes, GCHandleType.Pinned);
					m_gcHandleList.Add(criManaClip.m_movieData.GetInstanceID(), criManaClip.gcHandle);
				}
				else
				{
					criManaClip.gcHandle = m_gcHandleList.get_Item(criManaClip.m_movieData.GetInstanceID());
				}
			}
		}
	}

	public override void OnGraphStop(Playable p1)
	{
		base.OnGraphStop(p1);
		if (IsEditMode)
		{
			if (StopMovie())
			{
				m_movieMixerState = MovieMixerState.Stopping;
			}
			if (m_boundMovieMaterial != null)
			{
				m_boundMovieMaterial.PlayerManualFinalize();
				m_boundMovieMaterial.RenderTargetManualFinalize();
			}
		}
		foreach (KeyValuePair<int, GCHandle> gcHandle in m_gcHandleList)
		{
			gcHandle.Value.Free();
		}
	}

	public override void OnPlayableCreate(Playable p1)
	{
		base.OnPlayableCreate(p1);
		if (IsEditMode)
		{
			Debug.LogError("[CriManaMixerBehaviour] Is Initialized:" + CriManaPlugin.IsLibraryInitialized());
			if (!CriManaPlugin.IsLibraryInitialized())
			{
				CriWareInitializer criWareInitializer = UnityEngine.Object.FindObjectOfType<CriWareInitializer>();
				if (criWareInitializer != null)
				{
					CriWareInitializer.InitializeMana(criWareInitializer.manaConfig);
				}
				else
				{
					CriWareInitializer.InitializeMana(new CriManaConfig());
					Debug.Log("[CRIWARE] Timeline / Mana: Can't find CriWareInitializer component; Using default parameters in edit mode.");
				}
			}
			AddListener();
		}
		m_lastClipId = null;
		m_movieMixerState = MovieMixerState.Stopped;
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		base.OnPlayableDestroy(p1);
		if (!IsEditMode)
		{
			StopMovie();
			DelListener();
		}
	}

	private void AddListener()
	{
	}

	private void DelListener()
	{
	}

	private void StartCorutine(IEnumerator p1)
	{
	}

	public static string GetVideoPath(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return "";
		}
		GameClientSetting gameClientSetting = null;
		if (GameManager.Instance != null)
		{
			gameClientSetting = GameManager.Instance.GameClientSetting;
		}
		if (gameClientSetting == null)
		{
			return "";
		}
		string text = "";
		if (Application.isEditor && gameClientSetting.ResourcesSetting.DisableAssetBundle)
		{
			text = $"{Application.dataPath}/{gameClientSetting.AudioSetting.CRIVideoAssetPathRootForEditor}/{p1}.usm";
			if (File.Exists(text))
			{
				return text;
			}
			return "";
		}
		text = $"{Application.persistentDataPath}/{gameClientSetting.ResourcesSetting.ResaveFileDestDir}/{gameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{p1}.usm";
		if (File.Exists(text))
		{
			return text;
		}
		return $"{gameClientSetting.ResourcesSetting.ResaveFileDestDir}/{gameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{p1}.usm";
	}
}
