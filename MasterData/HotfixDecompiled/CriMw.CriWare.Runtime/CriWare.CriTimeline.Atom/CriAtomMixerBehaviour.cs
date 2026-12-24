namespace CriWare.CriTimeline.Atom
{
	[Serializable]
	public class CriAtomMixerBehaviour : PlayableBehaviour
	{
		internal PlayableDirector m_Director;

		internal TimelineClip[] m_Clips;

		internal CriAtomSourceBase m_Bind;

		internal string m_AisacControls;

		internal bool m_StopOnWrapping;

		internal bool m_StopAtGraphEnd;

		internal bool m_ApplyPlayableSpeed;

		internal bool m_CheckPosWithinClip;

		private const int cScratchTimeIntervalMs = 200;

		private const double cFrameSkipTolerance = double.Epsilon;

		private DateTime m_lastScrubTime;

		private double m_lastDirectorTime;

		private CriAtomListener previewSelectedListenerObj;

		public Guid m_Guid { get; private set; }

		private static bool IsEditor => false;

		public override void OnPlayableCreate(Playable playable)
		{
			base.OnPlayableCreate(playable);
			m_Guid = Guid.NewGuid();
			m_lastDirectorTime = 0.0;
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			base.OnPlayableDestroy(playable);
			if (IsEditor && CriAtomTimelinePreviewer.IsInitialized)
			{
				CriAtomTimelinePreviewer.InstanceDispose();
			}
			m_lastDirectorTime = 0.0;
		}

		public override void OnGraphStop(Playable playable)
		{
			base.OnGraphStop(playable);
			if (IsEditor)
			{
				if (CriAtomTimelinePreviewer.IsInitialized)
				{
					CriAtomTimelinePreviewer.Instance.StopAllTracks();
				}
			}
			else if (m_Bind != null && m_StopAtGraphEnd)
			{
				m_Bind.Stop();
			}
			m_lastDirectorTime = 0.0;
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			if (IsEditor && !CriAtomPlugin.IsLibraryInitialized())
			{
				CriAtomTimelinePreviewer.InstanceDispose();
				CriWareInitializer criWareInitializer = null;
				criWareInitializer = UnityEngine.Object.FindObjectOfType<CriWareInitializer>();
				if (criWareInitializer != null)
				{
					CriWareInitializer.InitializeAtom(criWareInitializer.atomConfig);
				}
				else
				{
					CriWareInitializer.InitializeAtom(new CriAtomConfig());
					UnityEngine.Debug.Log("[CRIWARE] Timeline / Atom: Can't find CriWareInitializer component; Using default parameters in edit mode.");
				}
				CriAtomTimelinePreviewer.Instance.InitPreviewListenerList(UnityEngine.Object.FindObjectsOfType<CriAtomListener>());
			}
			if (playerData == null || m_Director.time == m_lastDirectorTime)
			{
				return;
			}
			if (IsEditor)
			{
				CriAtomTimelinePreviewer.Instance.Update3dTransform(m_Guid, m_Bind.gameObject.transform, info.deltaTime);
				CriAtomTimelinePreviewer.Instance.UpdateAllListeners(m_Guid, info.deltaTime, previewSelectedListenerObj);
			}
			bool flag = m_Director.time - m_lastDirectorTime > (double)info.deltaTime + double.Epsilon;
			bool flag2 = m_Director.state == PlayState.Playing && m_Director.time < m_lastDirectorTime;
			m_lastDirectorTime = m_Director.time;
			float num = 1f;
			if (m_ApplyPlayableSpeed)
			{
				num = Convert.ToSingle(m_Director.playableGraph.GetRootPlayable(0).GetSpeed());
			}
			int num2 = 0;
			TimelineClip[] clips = m_Clips;
			foreach (TimelineClip timelineClip in clips)
			{
				CriAtomBehaviour behaviour = ((ScriptPlayable<CriAtomBehaviour>)playable.GetInput(num2)).GetBehaviour();
				CriAtomClipBase criAtomClipBase = timelineClip.asset as CriAtomClipBase;
				float num3 = (criAtomClipBase.ignoreBlend ? 1f : playable.GetInputWeight(num2));
				if (behaviour != null)
				{
					if (((m_StopOnWrapping & flag2) || (m_CheckPosWithinClip & flag)) && behaviour.IsClipPlaying)
					{
						behaviour.Stop(criAtomClipBase.stopWithoutRelease);
					}
					if (m_Director.time > timelineClip.end || m_Director.time < timelineClip.start)
					{
						if (behaviour.IsClipPlaying)
						{
							behaviour.Stop(criAtomClipBase.stopWithoutRelease, !criAtomClipBase.stopAtClipEnd);
						}
					}
					else if (!criAtomClipBase.muted)
					{
						long startTimeMs = (long)((m_Director.time + timelineClip.clipIn - timelineClip.start) * 1000.0);
						bool flag3 = m_Director.state == PlayState.Paused;
						CriAtomClipPlayConfig config = new CriAtomClipPlayConfig(criAtomClipBase, startTimeMs, timelineClip.timeScale, criAtomClipBase.loopWithinClip);
						if (!behaviour.IsClipPlaying)
						{
							if (!IsEditor)
							{
								behaviour.Play(m_Bind, config);
							}
							else
							{
								behaviour.PreviewPlay(m_Guid, flag3, config);
								m_lastScrubTime = DateTime.Now;
							}
							criAtomClipBase.SetClipDuration(behaviour.CueLength);
						}
						else
						{
							DateTime now = DateTime.Now;
							if ((IsEditor & flag3) && now - m_lastScrubTime > new TimeSpan(0, 0, 0, 0, 200))
							{
								behaviour.Stop(noReleaseTime: true);
								behaviour.PreviewPlay(m_Guid, flag3, config);
								m_lastScrubTime = now;
							}
						}
						if (IsEditor)
						{
							CriAtomTimelinePreviewer.Instance.SetVolume(m_Guid, behaviour.volume * num3);
							CriAtomTimelinePreviewer.Instance.SetPitch(m_Guid, behaviour.pitch);
							if (!string.IsNullOrEmpty(m_AisacControls))
							{
								CriAtomTimelinePreviewer.Instance.SetAISAC(m_Guid, m_AisacControls, behaviour.AISACValue);
							}
							CriAtomTimelinePreviewer.Instance.PlayerUpdateParameter(m_Guid, behaviour.playback);
							CriAtomTimelinePreviewer.Instance.UpdateTimelineExtension(m_Bind, m_Guid);
						}
						else
						{
							m_Bind.player.SetVolume(behaviour.volume * num3);
							if (m_ApplyPlayableSpeed)
							{
								float num4 = num * (float)timelineClip.timeScale;
								float num5 = Mathf.Clamp(num4, 0.5f, 2f);
								m_Bind.player.SetDspTimeStretchRatio(1f / num5);
								float num6 = 1200f * (Mathf.Log(num4 / num5) / Mathf.Log(2f));
								m_Bind.player.SetPitch(num6 + behaviour.pitch);
							}
							else
							{
								m_Bind.player.SetPitch(behaviour.pitch);
							}
							if (!string.IsNullOrEmpty(m_AisacControls))
							{
								m_Bind.player.SetAisacControl(m_AisacControls, behaviour.AISACValue);
							}
							m_Bind.player.Update(behaviour.playback);
						}
					}
				}
				num2++;
			}
		}
	}
}
