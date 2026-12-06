using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CriWare.CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace CriWare.CriTimeline.Mana;

[Serializable]
public class CriManaMixerBehaviour : PlayableBehaviour
{
	private enum PPJIPGNNLPE
	{
		Preloading,
		Ready,
		Playing,
		Stopping,
		Stopped
	}

	private enum EMGMILPAMAL
	{
		Idle,
		Prepare,
		Play,
		Seek
	}

	internal PlayableDirector m_PlayableDirector;

	internal TimelineClip[] m_clips;

	internal CriManaMovieMaterialBase m_boundMovieMaterial;

	internal Dictionary<int, GCHandle> m_gcHandleList;

	internal bool m_frameSync;

	internal bool m_CheckPosWithinClip;

	private static double cPreloadTimeSec = 1.0;

	private static float cFrameSkipTolerance = float.Epsilon;

	private Guid? m_lastClipId;

	private double lastPlayedTime = -1.0;

	private double m_currentSeekingFrameTime;

	private float m_originalAudioVolume = float.NaN;

	private float m_originalSubAudioVolume = float.NaN;

	private float m_originalExtraAudioVolume = float.NaN;

	private bool enableTimelineScrubPlayback;

	private double m_lastDirectorTime;

	private PPJIPGNNLPE m_movieMixerState = PPJIPGNNLPE.Stopped;

	private static bool IsEditMode
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool JJLDALFOMEG(CriManaClipBase MEADDOELAFA, int MCABHKJINNH, double BKAHDCCPEHL)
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
		if (MEADDOELAFA != null)
		{
			Guid guid = MEADDOELAFA.guid;
			Guid? lastClipId = m_lastClipId;
			if (guid != lastClipId)
			{
				if (MEADDOELAFA.MovieData != null)
				{
					if (!MEADDOELAFA.gcHandle.IsAllocated)
					{
						Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
						return false;
					}
					m_boundMovieMaterial.player.SetData(MEADDOELAFA.gcHandle.AddrOfPinnedObject(), MEADDOELAFA.MovieData.LongLength);
				}
				else
				{
					if (string.IsNullOrEmpty(MEADDOELAFA.MoviePath))
					{
						return false;
					}
					m_boundMovieMaterial.player.SetFile(null, MEADDOELAFA.MoviePath);
				}
				m_boundMovieMaterial.player.Loop(MEADDOELAFA.m_loopWithinClip);
				m_lastClipId = MEADDOELAFA.guid;
			}
			if (MCABHKJINNH > 0)
			{
				m_boundMovieMaterial.player.SetSeekPosition(MCABHKJINNH);
			}
			else
			{
				m_boundMovieMaterial.player.SetSeekPosition(0);
				IBNCPICDFNM(MEADDOELAFA.m_fadeAudio);
			}
		}
		m_boundMovieMaterial.timerType = (m_frameSync ? Player.TimerType.User : Player.TimerType.Audio);
		m_boundMovieMaterial.player.Start();
		lastPlayedTime = BKAHDCCPEHL;
		return true;
	}

	private async void KCGGDEICJKJ(TimelineClip MGMEJILEKBE, CriManaClipBase LPGLJLFKGKP, double NICMADNFDJB)
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || MGMEJILEKBE == null || LPGLJLFKGKP == null)
		{
			return;
		}
		m_currentSeekingFrameTime = NICMADNFDJB;
		if (!enableTimelineScrubPlayback)
		{
			await Task.Delay(1);
			if (m_currentSeekingFrameTime != NICMADNFDJB || m_boundMovieMaterial.player == null)
			{
				return;
			}
		}
		ELBOIJPGKMA();
		if (LPGLJLFKGKP.MovieData != null)
		{
			if (!LPGLJLFKGKP.gcHandle.IsAllocated)
			{
				Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
				return;
			}
			if (LPGLJLFKGKP.gcHandle.Target == null)
			{
				return;
			}
			m_boundMovieMaterial.player.SetData(LPGLJLFKGKP.gcHandle.AddrOfPinnedObject(), LPGLJLFKGKP.MovieData.LongLength);
		}
		else
		{
			if (string.IsNullOrEmpty(LPGLJLFKGKP.MoviePath))
			{
				return;
			}
			m_boundMovieMaterial.player.SetFile(null, LPGLJLFKGKP.MoviePath);
		}
		int seekPosition = LPGLJLFKGKP.NCFIHHLJFME(NICMADNFDJB - MGMEJILEKBE.start, LPGLJLFKGKP.m_loopWithinClip);
		m_boundMovieMaterial.player.SetSeekPosition(seekPosition);
		BLLHECKHHFI(KCILNKKMMAA: true);
		m_boundMovieMaterial.player.Start();
		m_lastClipId = LPGLJLFKGKP.guid;
		bool movieInfoReplaced = false;
		while (AINOEHCABCD(m_boundMovieMaterial.player) || !m_boundMovieMaterial.player.HasRenderedNewFrame())
		{
			if (!enableTimelineScrubPlayback)
			{
				await Task.Delay(1);
				if (m_boundMovieMaterial.player == null)
				{
					return;
				}
				if (m_currentSeekingFrameTime != NICMADNFDJB)
				{
					break;
				}
			}
			else if (m_boundMovieMaterial.player == null)
			{
				return;
			}
			m_boundMovieMaterial.PlayerManualUpdate();
			m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
			if (!movieInfoReplaced && HKEKODMDFCO(m_boundMovieMaterial.player))
			{
				LPGLJLFKGKP.GMOLADNJBKC(m_boundMovieMaterial.player.movieInfo);
				movieInfoReplaced = true;
			}
			if (EOAMOJEALCM(m_boundMovieMaterial.player))
			{
				Debug.LogError("[CRIWARE] An error has occured while preparing a frame.");
				break;
			}
		}
		ELBOIJPGKMA(EBDPLFEPCNN: true);
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		base.OnGraphStop(GJIMKFDJNAL);
		if (IsEditMode)
		{
			if (GLAFBEJJHAF())
			{
				m_movieMixerState = PPJIPGNNLPE.Stopping;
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
		m_lastDirectorTime = 0.0;
	}

	private bool APAOMNFKIHP(CriManaClipBase MEADDOELAFA)
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || m_boundMovieMaterial.player.status != Player.Status.Stop)
		{
			return false;
		}
		if (MEADDOELAFA.MovieData != null)
		{
			if (!MEADDOELAFA.gcHandle.IsAllocated)
			{
				Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
				return false;
			}
			m_boundMovieMaterial.player.SetData(MEADDOELAFA.gcHandle.AddrOfPinnedObject(), MEADDOELAFA.MovieData.LongLength);
		}
		else
		{
			if (string.IsNullOrEmpty(MEADDOELAFA.MoviePath))
			{
				return false;
			}
			m_boundMovieMaterial.player.SetFile(null, MEADDOELAFA.MoviePath);
		}
		m_boundMovieMaterial.player.Loop(MEADDOELAFA.m_loopWithinClip);
		m_boundMovieMaterial.player.SetSeekPosition(0);
		m_lastClipId = MEADDOELAFA.guid;
		m_boundMovieMaterial.player.PrepareForRendering();
		IBNCPICDFNM(MEADDOELAFA.m_fadeAudio);
		return true;
	}

	private static bool BEGEFFECGJC(Player FOKCCMBPPMC)
	{
		return FOKCCMBPPMC.status == Player.Status.Stop;
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.OnBehaviourPause(GJIMKFDJNAL, CBJNHMPKKCN);
		BLLHECKHHFI(KCILNKKMMAA: true);
	}

	private void IBNCPICDFNM(bool PNOGOHDABDG)
	{
		m_originalAudioVolume = (PNOGOHDABDG ? m_boundMovieMaterial.player.GetVolume() : float.NaN);
		m_originalSubAudioVolume = (PNOGOHDABDG ? m_boundMovieMaterial.player.GetSubAudioVolume() : float.NaN);
		m_originalExtraAudioVolume = (PNOGOHDABDG ? m_boundMovieMaterial.player.GetExtraAudioVolume() : float.NaN);
	}

	private void BLLHECKHHFI(bool KCILNKKMMAA)
	{
		if (!(m_boundMovieMaterial == null) && m_boundMovieMaterial.player != null && m_boundMovieMaterial.player.IsPaused() != KCILNKKMMAA)
		{
			m_boundMovieMaterial.player.Pause(KCILNKKMMAA);
		}
	}

	private bool GLAFBEJJHAF(bool EBDPLFEPCNN = false)
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
		{
			return false;
		}
		if (EBDPLFEPCNN)
		{
			m_boundMovieMaterial.player.StopForSeek();
		}
		else
		{
			m_boundMovieMaterial.player.Stop();
		}
		m_lastClipId = null;
		if (!float.IsNaN(m_originalAudioVolume))
		{
			m_boundMovieMaterial.player.SetVolume(m_originalAudioVolume);
			m_boundMovieMaterial.player.SetSubAudioVolume(m_originalSubAudioVolume);
			m_boundMovieMaterial.player.SetExtraAudioVolume(m_originalExtraAudioVolume);
		}
		return true;
	}

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		base.OnPlayableCreate(GJIMKFDJNAL);
		if (IsEditMode && !CriManaPlugin.IsLibraryInitialized())
		{
			CriWareInitializer criWareInitializer = null;
			criWareInitializer = UnityEngine.Object.FindObjectOfType<CriWareInitializer>();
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
		m_lastClipId = null;
		m_movieMixerState = PPJIPGNNLPE.Stopped;
		m_lastDirectorTime = 0.0;
	}

	private void ELBOIJPGKMA(bool EBDPLFEPCNN = false)
	{
		if (m_boundMovieMaterial.player != null)
		{
			if (EBDPLFEPCNN)
			{
				m_boundMovieMaterial.player.StopForSeek();
			}
			else
			{
				m_boundMovieMaterial.player.Stop();
			}
			while (!BEGEFFECGJC(m_boundMovieMaterial.player))
			{
				m_boundMovieMaterial.PlayerManualUpdate();
			}
			m_boundMovieMaterial.PlayerManualUpdate();
		}
	}

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		if (GJIMKFDJNAL.GetInputCount() <= 0 || IOMJJOIODFH == null)
		{
			return;
		}
		bool flag = m_PlayableDirector.time - m_lastDirectorTime > (double)(CBJNHMPKKCN.deltaTime + cFrameSkipTolerance);
		bool flag2 = m_PlayableDirector.time < m_lastDirectorTime;
		m_lastDirectorTime = m_PlayableDirector.time;
		double time = m_PlayableDirector.time;
		EMGMILPAMAL eMGMILPAMAL = EMGMILPAMAL.Idle;
		TimelineClip timelineClip = null;
		CriManaClipBase criManaClipBase = null;
		TimelineClip[] clips = m_clips;
		foreach (TimelineClip timelineClip2 in clips)
		{
			if (time >= timelineClip2.start && time < timelineClip2.end)
			{
				eMGMILPAMAL = ((!IsEditMode || m_PlayableDirector.state != PlayState.Paused) ? EMGMILPAMAL.Play : EMGMILPAMAL.Seek);
				timelineClip = timelineClip2;
				break;
			}
			if (time >= timelineClip2.start - cPreloadTimeSec && time <= timelineClip2.start)
			{
				if (m_PlayableDirector.state == PlayState.Playing)
				{
					eMGMILPAMAL = EMGMILPAMAL.Prepare;
				}
				timelineClip = timelineClip2;
			}
		}
		if (m_PlayableDirector.state == PlayState.Paused)
		{
			BLLHECKHHFI(KCILNKKMMAA: true);
		}
		else if (eMGMILPAMAL == EMGMILPAMAL.Play)
		{
			BLLHECKHHFI(KCILNKKMMAA: false);
		}
		if (m_CheckPosWithinClip && (flag | flag2) && GLAFBEJJHAF(eMGMILPAMAL == EMGMILPAMAL.Play))
		{
			m_movieMixerState = PPJIPGNNLPE.Stopping;
		}
		if (eMGMILPAMAL != EMGMILPAMAL.Idle)
		{
			if (timelineClip != null)
			{
				criManaClipBase = timelineClip.asset as CriManaClipBase;
			}
			if (timelineClip == null || criManaClipBase == null)
			{
				Debug.LogWarning("[CRIWARE] Timeline / Mana: null clip");
				return;
			}
		}
		switch (eMGMILPAMAL)
		{
		case EMGMILPAMAL.Seek:
			KCGGDEICJKJ(timelineClip, criManaClipBase, time);
			return;
		case EMGMILPAMAL.Idle:
			if (GLAFBEJJHAF())
			{
				m_movieMixerState = PPJIPGNNLPE.Stopping;
			}
			m_boundMovieMaterial.PlayerManualUpdate();
			return;
		}
		Player.Status status = m_boundMovieMaterial.player.status;
		switch (m_movieMixerState)
		{
		case PPJIPGNNLPE.Stopped:
			switch (eMGMILPAMAL)
			{
			case EMGMILPAMAL.Prepare:
				if (APAOMNFKIHP(criManaClipBase))
				{
					m_movieMixerState = PPJIPGNNLPE.Preloading;
				}
				break;
			case EMGMILPAMAL.Play:
				if (JJLDALFOMEG(criManaClipBase, criManaClipBase.NCFIHHLJFME(time - timelineClip.start, criManaClipBase.m_loopWithinClip), time))
				{
					m_movieMixerState = PPJIPGNNLPE.Playing;
				}
				break;
			}
			break;
		case PPJIPGNNLPE.Preloading:
			if (eMGMILPAMAL != EMGMILPAMAL.Prepare && eMGMILPAMAL != EMGMILPAMAL.Play)
			{
				if (GLAFBEJJHAF())
				{
					m_movieMixerState = PPJIPGNNLPE.Stopping;
				}
			}
			else if (status == Player.Status.Ready || status == Player.Status.ReadyForRendering)
			{
				if (m_boundMovieMaterial.player.movieInfo != null)
				{
					m_movieMixerState = PPJIPGNNLPE.Ready;
				}
				else if (GLAFBEJJHAF())
				{
					m_movieMixerState = PPJIPGNNLPE.Stopping;
				}
			}
			else
			{
				m_boundMovieMaterial.PlayerManualUpdate();
			}
			break;
		case PPJIPGNNLPE.Ready:
			if (eMGMILPAMAL == EMGMILPAMAL.Play || eMGMILPAMAL == EMGMILPAMAL.Seek)
			{
				Guid guid = criManaClipBase.guid;
				Guid? lastClipId = m_lastClipId;
				if (lastClipId.HasValue && guid == lastClipId.GetValueOrDefault() && JJLDALFOMEG(null, criManaClipBase.NCFIHHLJFME(time - timelineClip.start, criManaClipBase.m_loopWithinClip), time))
				{
					m_movieMixerState = PPJIPGNNLPE.Playing;
				}
			}
			if (eMGMILPAMAL != EMGMILPAMAL.Idle)
			{
				Guid guid = criManaClipBase.guid;
				Guid? lastClipId = m_lastClipId;
				if (!(guid != lastClipId))
				{
					break;
				}
			}
			if (GLAFBEJJHAF())
			{
				m_movieMixerState = PPJIPGNNLPE.Stopping;
			}
			break;
		case PPJIPGNNLPE.Playing:
			if (eMGMILPAMAL == EMGMILPAMAL.Play)
			{
				Guid guid = criManaClipBase.guid;
				Guid? lastClipId = m_lastClipId;
				if (!(guid != lastClipId))
				{
					if (eMGMILPAMAL != EMGMILPAMAL.Idle && !criManaClipBase.IsMovieInfoReady && (status == Player.Status.Ready || status == Player.Status.ReadyForRendering || status == Player.Status.Playing))
					{
						criManaClipBase.GMOLADNJBKC(m_boundMovieMaterial.player.movieInfo);
					}
					if (m_boundMovieMaterial.timerType == Player.TimerType.User)
					{
						ulong timeCount = (ulong)((time - lastPlayedTime) * 1000.0);
						m_boundMovieMaterial.player.UpdateWithUserTime(timeCount, 1000uL);
					}
					break;
				}
			}
			if (GLAFBEJJHAF())
			{
				m_movieMixerState = PPJIPGNNLPE.Stopping;
			}
			break;
		case PPJIPGNNLPE.Stopping:
			if (status == Player.Status.Stop)
			{
				m_movieMixerState = PPJIPGNNLPE.Stopped;
			}
			break;
		}
		if (m_boundMovieMaterial != null && m_boundMovieMaterial.player != null)
		{
			while (lastPlayedTime >= 0.0)
			{
				m_boundMovieMaterial.PlayerManualUpdate();
				if (!JJDCCIKOCJO())
				{
					break;
				}
			}
			if (m_boundMovieMaterial.renderMode == CriManaMovieMaterialBase.RenderMode.Always)
			{
				m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
			}
		}
		float num = Mathf.Min(criManaClipBase.m_fadeinCurve.Evaluate(Mathf.Approximately(criManaClipBase.m_fadeinDuration, 0f) ? 1f : Mathf.InverseLerp((float)timelineClip.start, (float)timelineClip.start + criManaClipBase.m_fadeinDuration, (float)time)), criManaClipBase.m_fadeoutCurve.Evaluate(Mathf.Approximately(criManaClipBase.m_fadeoutDuration, 0f) ? 0f : Mathf.InverseLerp((float)timelineClip.end - criManaClipBase.m_fadeoutDuration, (float)timelineClip.end, (float)time)));
		if (!float.IsNaN(m_originalAudioVolume) && m_movieMixerState == PPJIPGNNLPE.Playing)
		{
			m_boundMovieMaterial.player.SetVolume(num * m_originalAudioVolume);
			m_boundMovieMaterial.player.SetSubAudioVolume(num * m_originalSubAudioVolume);
			m_boundMovieMaterial.player.SetExtraAudioVolume(num * m_originalExtraAudioVolume);
		}
		m_boundMovieMaterial.material.SetFloat("_Transparency", 1f - num);
	}

	private static bool AINOEHCABCD(Player FOKCCMBPPMC)
	{
		Player.Status status = FOKCCMBPPMC.status;
		if (status != Player.Status.Dechead && status != Player.Status.Prep)
		{
			return status == Player.Status.WaitPrep;
		}
		return true;
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		base.OnPlayableDestroy(GJIMKFDJNAL);
		if (!IsEditMode)
		{
			GLAFBEJJHAF();
		}
	}

	private bool JJDCCIKOCJO()
	{
		if (m_PlayableDirector.state != PlayState.Playing)
		{
			Player.Status status = m_boundMovieMaterial.player.status;
			if ((uint)(status - 1) <= 2u || status == Player.Status.StopProcessing)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnGraphStart(Playable GJIMKFDJNAL)
	{
		base.OnGraphStart(GJIMKFDJNAL);
		if (IsEditMode && m_boundMovieMaterial != null)
		{
			m_boundMovieMaterial.PlayerManualInitialize();
			m_boundMovieMaterial.PlayerManualSetup();
			m_boundMovieMaterial.RenderTargetManualSetup();
		}
		m_gcHandleList = new Dictionary<int, GCHandle>();
		TimelineClip[] clips = m_clips;
		for (int i = 0; i < clips.Length; i++)
		{
			CriManaClipBase criManaClipBase = clips[i].asset as CriManaClipBase;
			if (criManaClipBase.MovieData != null)
			{
				if (!m_gcHandleList.ContainsKey(criManaClipBase.DataId))
				{
					criManaClipBase.gcHandle = GCHandle.Alloc(criManaClipBase.MovieData, GCHandleType.Pinned);
					m_gcHandleList.Add(criManaClipBase.DataId, criManaClipBase.gcHandle);
				}
				else
				{
					criManaClipBase.gcHandle = m_gcHandleList.get_Item(criManaClipBase.DataId);
				}
			}
		}
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.OnBehaviourPlay(GJIMKFDJNAL, CBJNHMPKKCN);
	}

	private bool DGHKKMMKCEO()
	{
		if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
		{
			return false;
		}
		m_boundMovieMaterial.player.StopForSeek();
		return true;
	}

	private static bool HKEKODMDFCO(Player FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC.status != Player.Status.Ready && FOKCCMBPPMC.status != Player.Status.ReadyForRendering)
		{
			return FOKCCMBPPMC.status == Player.Status.Playing;
		}
		return true;
	}

	private static bool EOAMOJEALCM(Player FOKCCMBPPMC)
	{
		return FOKCCMBPPMC.status == Player.Status.Error;
	}
}
