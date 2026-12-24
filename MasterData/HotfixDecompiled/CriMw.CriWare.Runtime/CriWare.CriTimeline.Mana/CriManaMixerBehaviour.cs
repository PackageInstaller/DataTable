namespace CriWare.CriTimeline.Mana
{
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

		private MovieMixerState m_movieMixerState = MovieMixerState.Stopped;

		private static bool IsEditMode => false;

		private void KeepAudioVolume(bool fadeAudio)
		{
			m_originalAudioVolume = (fadeAudio ? m_boundMovieMaterial.player.GetVolume() : float.NaN);
			m_originalSubAudioVolume = (fadeAudio ? m_boundMovieMaterial.player.GetSubAudioVolume() : float.NaN);
			m_originalExtraAudioVolume = (fadeAudio ? m_boundMovieMaterial.player.GetExtraAudioVolume() : float.NaN);
		}

		private bool PlayMovie(CriManaClipBase clipAsset, int startFrame, double startTime)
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
						UnityEngine.Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieController: Please add a renderer to the GameObject or specify the target manually.");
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
						UnityEngine.Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieControllerForUI: Please add a renderer to the GameObject or specify the target manually.");
						return false;
					}
				}
			}
			if (clipAsset != null)
			{
				Guid guid = clipAsset.guid;
				Guid? lastClipId = m_lastClipId;
				if (guid != lastClipId)
				{
					if (clipAsset.MovieData != null)
					{
						if (!clipAsset.gcHandle.IsAllocated)
						{
							UnityEngine.Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
							return false;
						}
						m_boundMovieMaterial.player.SetData(clipAsset.gcHandle.AddrOfPinnedObject(), clipAsset.MovieData.LongLength);
					}
					else
					{
						if (string.IsNullOrEmpty(clipAsset.MoviePath))
						{
							return false;
						}
						m_boundMovieMaterial.player.SetFile(null, clipAsset.MoviePath);
					}
					m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
					m_lastClipId = clipAsset.guid;
				}
				if (startFrame > 0)
				{
					m_boundMovieMaterial.player.SetSeekPosition(startFrame);
				}
				else
				{
					m_boundMovieMaterial.player.SetSeekPosition(0);
					KeepAudioVolume(clipAsset.m_fadeAudio);
				}
			}
			m_boundMovieMaterial.timerType = (m_frameSync ? Player.TimerType.User : Player.TimerType.Audio);
			m_boundMovieMaterial.player.Start();
			lastPlayedTime = startTime;
			return true;
		}

		private bool PrepareMovie(CriManaClipBase clipAsset)
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || m_boundMovieMaterial.player.status != Player.Status.Stop)
			{
				return false;
			}
			if (clipAsset.MovieData != null)
			{
				if (!clipAsset.gcHandle.IsAllocated)
				{
					UnityEngine.Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
					return false;
				}
				m_boundMovieMaterial.player.SetData(clipAsset.gcHandle.AddrOfPinnedObject(), clipAsset.MovieData.LongLength);
			}
			else
			{
				if (string.IsNullOrEmpty(clipAsset.MoviePath))
				{
					return false;
				}
				m_boundMovieMaterial.player.SetFile(null, clipAsset.MoviePath);
			}
			m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
			m_boundMovieMaterial.player.SetSeekPosition(0);
			m_lastClipId = clipAsset.guid;
			m_boundMovieMaterial.player.PrepareForRendering();
			KeepAudioVolume(clipAsset.m_fadeAudio);
			return true;
		}

		private bool StopMovie(bool keepLastFrame = false)
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
			{
				return false;
			}
			if (keepLastFrame)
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

		private bool StopForSeekMovie()
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
			{
				return false;
			}
			m_boundMovieMaterial.player.StopForSeek();
			return true;
		}

		private static bool IsPlayerStopped(Player player)
		{
			return player.status == Player.Status.Stop;
		}

		private async void ProcessFrameOnSeeking(TimelineClip activeClip, CriManaClipBase clip, double frameTime)
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || activeClip == null || clip == null)
			{
				return;
			}
			m_currentSeekingFrameTime = frameTime;
			if (!enableTimelineScrubPlayback)
			{
				await Task.Delay(1);
				if (m_currentSeekingFrameTime != frameTime || m_boundMovieMaterial.player == null)
				{
					return;
				}
			}
			ForceSyncedStop();
			if (clip.MovieData != null)
			{
				if (!clip.gcHandle.IsAllocated)
				{
					UnityEngine.Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
					return;
				}
				if (clip.gcHandle.Target == null)
				{
					return;
				}
				m_boundMovieMaterial.player.SetData(clip.gcHandle.AddrOfPinnedObject(), clip.MovieData.LongLength);
			}
			else
			{
				if (string.IsNullOrEmpty(clip.MoviePath))
				{
					return;
				}
				m_boundMovieMaterial.player.SetFile(null, clip.MoviePath);
			}
			int seekFrame = clip.GetSeekFrame(frameTime - activeClip.start, clip.m_loopWithinClip);
			m_boundMovieMaterial.player.SetSeekPosition(seekFrame);
			PausePlayer(pause: true);
			m_boundMovieMaterial.player.Start();
			m_lastClipId = clip.guid;
			bool movieInfoReplaced = false;
			bool whileBreaker = false;
			while (!whileBreaker)
			{
				switch (m_boundMovieMaterial.player.status)
				{
				case Player.Status.Dechead:
				case Player.Status.WaitPrep:
				case Player.Status.StopProcessing:
					m_boundMovieMaterial.PlayerManualUpdate();
					m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
					break;
				case Player.Status.Prep:
					if (!enableTimelineScrubPlayback)
					{
						await Task.Delay(1);
					}
					if (m_currentSeekingFrameTime != frameTime || m_boundMovieMaterial.player == null)
					{
						whileBreaker = true;
					}
					m_boundMovieMaterial.PlayerManualUpdate();
					m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
					break;
				case Player.Status.Stop:
				case Player.Status.Ready:
				case Player.Status.Playing:
				case Player.Status.PlayEnd:
				case Player.Status.ReadyForRendering:
					m_boundMovieMaterial.PlayerManualUpdate();
					m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
					if (!movieInfoReplaced)
					{
						clip.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
						movieInfoReplaced = true;
					}
					whileBreaker = true;
					break;
				default:
					whileBreaker = true;
					UnityEngine.Debug.LogError("[CRIWARE] An error has occured while preparing a frame.");
					break;
				}
			}
			ForceSyncedStop(keepLastFrame: true);
		}

		private void ForceSyncedStop(bool keepLastFrame = false)
		{
			if (m_boundMovieMaterial.player != null)
			{
				if (keepLastFrame)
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
			}
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			if (playable.GetInputCount() <= 0 || playerData == null)
			{
				return;
			}
			bool flag = m_PlayableDirector.time - m_lastDirectorTime > (double)(info.deltaTime + cFrameSkipTolerance);
			bool flag2 = m_PlayableDirector.time < m_lastDirectorTime;
			m_lastDirectorTime = m_PlayableDirector.time;
			double time = m_PlayableDirector.time;
			ClipState clipState = ClipState.Idle;
			TimelineClip timelineClip = null;
			CriManaClipBase criManaClipBase = null;
			TimelineClip[] clips = m_clips;
			foreach (TimelineClip timelineClip2 in clips)
			{
				if (time >= timelineClip2.start && time < timelineClip2.end)
				{
					clipState = ((!IsEditMode || m_PlayableDirector.state != PlayState.Paused) ? ClipState.Play : ClipState.Seek);
					timelineClip = timelineClip2;
					break;
				}
				if (time >= timelineClip2.start - cPreloadTimeSec && time <= timelineClip2.start)
				{
					if (m_PlayableDirector.state == PlayState.Playing)
					{
						clipState = ClipState.Prepare;
					}
					timelineClip = timelineClip2;
				}
			}
			if (m_PlayableDirector.state == PlayState.Paused)
			{
				PausePlayer(pause: true);
			}
			else if (clipState == ClipState.Play)
			{
				PausePlayer(pause: false);
			}
			if (m_CheckPosWithinClip && (flag | flag2) && StopMovie(clipState == ClipState.Play))
			{
				m_movieMixerState = MovieMixerState.Stopping;
			}
			if (clipState != ClipState.Idle)
			{
				if (timelineClip != null)
				{
					criManaClipBase = timelineClip.asset as CriManaClipBase;
				}
				if (timelineClip == null || criManaClipBase == null)
				{
					UnityEngine.Debug.LogWarning("[CRIWARE] Timeline / Mana: null clip");
					return;
				}
			}
			switch (clipState)
			{
			case ClipState.Seek:
				ProcessFrameOnSeeking(timelineClip, criManaClipBase, time);
				return;
			case ClipState.Idle:
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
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
					if (PrepareMovie(criManaClipBase))
					{
						m_movieMixerState = MovieMixerState.Preloading;
					}
					break;
				case ClipState.Play:
					if (PlayMovie(criManaClipBase, criManaClipBase.GetSeekFrame(time - timelineClip.start, criManaClipBase.m_loopWithinClip), time))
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
					Guid guid = criManaClipBase.guid;
					Guid? lastClipId = m_lastClipId;
					if (lastClipId.HasValue && guid == lastClipId.GetValueOrDefault() && PlayMovie(null, criManaClipBase.GetSeekFrame(time - timelineClip.start, criManaClipBase.m_loopWithinClip), time))
					{
						m_movieMixerState = MovieMixerState.Playing;
					}
				}
				if (clipState != ClipState.Idle)
				{
					Guid guid = criManaClipBase.guid;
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
					Guid guid = criManaClipBase.guid;
					Guid? lastClipId = m_lastClipId;
					if (!(guid != lastClipId))
					{
						if (clipState != ClipState.Idle && !criManaClipBase.IsMovieInfoReady && (status == Player.Status.Ready || status == Player.Status.ReadyForRendering || status == Player.Status.Playing))
						{
							criManaClipBase.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
						}
						if (m_boundMovieMaterial.timerType == Player.TimerType.User)
						{
							ulong timeCount = (ulong)((time - lastPlayedTime) * 1000.0);
							m_boundMovieMaterial.player.UpdateWithUserTime(timeCount, 1000uL);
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
				if (status == Player.Status.Stop)
				{
					m_movieMixerState = MovieMixerState.Stopped;
				}
				break;
			}
			if (m_boundMovieMaterial != null && m_boundMovieMaterial.player != null)
			{
				while (lastPlayedTime >= 0.0)
				{
					m_boundMovieMaterial.PlayerManualUpdate();
					if (!IsIntermediateState())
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
			if (!float.IsNaN(m_originalAudioVolume) && m_movieMixerState == MovieMixerState.Playing)
			{
				m_boundMovieMaterial.player.SetVolume(num * m_originalAudioVolume);
				m_boundMovieMaterial.player.SetSubAudioVolume(num * m_originalSubAudioVolume);
				m_boundMovieMaterial.player.SetExtraAudioVolume(num * m_originalExtraAudioVolume);
			}
			m_boundMovieMaterial.material.SetFloat("_Transparency", 1f - num);
		}

		private bool IsIntermediateState()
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

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			PausePlayer(pause: true);
		}

		private void PausePlayer(bool pause)
		{
			if (!(m_boundMovieMaterial == null) && m_boundMovieMaterial.player != null && m_boundMovieMaterial.player.IsPaused() != pause)
			{
				m_boundMovieMaterial.player.Pause(pause);
			}
		}

		public override void OnGraphStart(Playable playable)
		{
			base.OnGraphStart(playable);
			if (IsEditMode && m_boundMovieMaterial != null)
			{
				m_boundMovieMaterial.PlayerManualInitialize();
				m_boundMovieMaterial.PlayerManualSetup();
				m_boundMovieMaterial.RenderTargetManualSetup();
			}
			if (m_gcHandleList == null)
			{
				m_gcHandleList = new Dictionary<int, GCHandle>();
			}
			TimelineClip[] clips = m_clips;
			for (int i = 0; i < clips.Length; i++)
			{
				CriManaClipBase criManaClipBase = clips[i].asset as CriManaClipBase;
				if (criManaClipBase.MovieData == null)
				{
					continue;
				}
				if (!m_gcHandleList.ContainsKey(criManaClipBase.DataId))
				{
					criManaClipBase.gcHandle = GCHandle.Alloc(criManaClipBase.MovieData, GCHandleType.Pinned);
					if (criManaClipBase.gcHandle.IsAllocated)
					{
						m_gcHandleList.Add(criManaClipBase.DataId, criManaClipBase.gcHandle);
					}
					else
					{
						UnityEngine.Debug.LogError("[CRIWARE] Mana Timeline GC Alloc failed!!!");
					}
				}
				else
				{
					criManaClipBase.gcHandle = m_gcHandleList[criManaClipBase.DataId];
				}
			}
		}

		public override void OnGraphStop(Playable playable)
		{
			base.OnGraphStop(playable);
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
			m_lastDirectorTime = 0.0;
		}

		public override void OnPlayableCreate(Playable playable)
		{
			base.OnPlayableCreate(playable);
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
					UnityEngine.Debug.Log("[CRIWARE] Timeline / Mana: Can't find CriWareInitializer component; Using default parameters in edit mode.");
				}
			}
			m_lastClipId = null;
			m_movieMixerState = MovieMixerState.Stopped;
			m_lastDirectorTime = 0.0;
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			base.OnPlayableDestroy(playable);
			if (!IsEditMode)
			{
				StopMovie();
			}
			if (m_gcHandleList == null)
			{
				return;
			}
			foreach (KeyValuePair<int, GCHandle> gcHandle in m_gcHandleList)
			{
				gcHandle.Value.Free();
			}
			m_gcHandleList.Clear();
			m_gcHandleList = null;
		}
	}
}
