using System;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Atom;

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

	private const long ProfilerGraphContext = 0L;

	private DateTime m_lastScrubTime;

	private double m_lastDirectorTime;

	private CriAtomListener previewSelectedListenerObj;

	public Guid m_Guid { get; private set; }

	private static bool IsEditor
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		base.OnPlayableCreate(GJIMKFDJNAL);
		m_Guid = Guid.NewGuid();
		m_lastDirectorTime = 0.0;
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		base.OnPlayableDestroy(GJIMKFDJNAL);
		if (IsEditor && HCJILPCEJLF.IIIIEDEGGIB)
		{
			HCJILPCEJLF.ECAHOHJMFBH();
		}
		m_lastDirectorTime = 0.0;
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		base.OnGraphStop(GJIMKFDJNAL);
		if (IsEditor)
		{
			if (HCJILPCEJLF.IIIIEDEGGIB)
			{
				HCJILPCEJLF.IMEHFOJFKKB.KNALEFKBHIC();
			}
		}
		else if (m_Bind != null && m_StopAtGraphEnd)
		{
			m_Bind.Stop();
		}
		m_lastDirectorTime = 0.0;
	}

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		if (IsEditor && !CriAtomPlugin.IsLibraryInitialized())
		{
			HCJILPCEJLF.ECAHOHJMFBH();
			CriWareInitializer criWareInitializer = null;
			criWareInitializer = UnityEngine.Object.FindObjectOfType<CriWareInitializer>();
			if (criWareInitializer != null)
			{
				CriWareInitializer.InitializeAtom(criWareInitializer.atomConfig);
			}
			else
			{
				CriWareInitializer.InitializeAtom(new CriAtomConfig());
				LoggerHelper.Error("[CRIWARE] Timeline / Atom: Can't find CriWareInitializer component; Using default parameters in edit mode.");
			}
			HCJILPCEJLF.IMEHFOJFKKB.OCKPHLILIGO(UnityEngine.Object.FindObjectsOfType<CriAtomListener>());
		}
		if (IOMJJOIODFH == null || m_Director.time == m_lastDirectorTime)
		{
			return;
		}
		if (IsEditor)
		{
			HCJILPCEJLF.IMEHFOJFKKB.OOBGHBFBBNM(m_Guid, m_Bind.gameObject.transform, CBJNHMPKKCN.deltaTime);
			HCJILPCEJLF.IMEHFOJFKKB.DJJKKPBFMLM(m_Guid, CBJNHMPKKCN.deltaTime, previewSelectedListenerObj);
		}
		bool flag = m_Director.time - m_lastDirectorTime > (double)CBJNHMPKKCN.deltaTime + double.Epsilon;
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
			CriAtomBehaviour behaviour = ((ScriptPlayable<CriAtomBehaviour>)GJIMKFDJNAL.GetInput(num2)).GetBehaviour();
			CriAtomClipBase criAtomClipBase = timelineClip.asset as CriAtomClipBase;
			float num3 = (criAtomClipBase.ignoreBlend ? 1f : GJIMKFDJNAL.GetInputWeight(num2));
			if (behaviour != null)
			{
				if (((m_StopOnWrapping & flag2) || (m_CheckPosWithinClip & flag)) && behaviour.IsClipPlaying)
				{
					behaviour.OFCHJEBIIKP(criAtomClipBase.stopWithoutRelease);
				}
				if (m_Director.time > timelineClip.end || m_Director.time < timelineClip.start)
				{
					if (behaviour.IsClipPlaying && criAtomClipBase.stopAtClipEnd)
					{
						behaviour.OFCHJEBIIKP(criAtomClipBase.stopWithoutRelease);
					}
				}
				else if (!criAtomClipBase.muted)
				{
					long pGCHIDHDOHF = (long)((m_Director.time - timelineClip.start) * 1000.0);
					bool flag3 = m_Director.state == PlayState.Paused;
					LPIMAGLFCGN oHOBGIGFMNL = new LPIMAGLFCGN(criAtomClipBase, pGCHIDHDOHF, timelineClip.timeScale, criAtomClipBase.loopWithinClip);
					if (!behaviour.IsClipPlaying)
					{
						if (!IsEditor)
						{
							behaviour.PADJHECFOCO(m_Bind, oHOBGIGFMNL);
						}
						else
						{
							behaviour.EICFKADBNBF(m_Guid, flag3, oHOBGIGFMNL);
							m_lastScrubTime = DateTime.Now;
						}
						criAtomClipBase.OMIPOCDPLBC(behaviour.CueLength);
					}
					else
					{
						DateTime now = DateTime.Now;
						if ((IsEditor & flag3) && now - m_lastScrubTime > new TimeSpan(0, 0, 0, 0, 200))
						{
							behaviour.OFCHJEBIIKP(PJBDHDIMEAH: true);
							behaviour.EICFKADBNBF(m_Guid, flag3, oHOBGIGFMNL);
							m_lastScrubTime = now;
						}
					}
					if (IsEditor)
					{
						HCJILPCEJLF.IMEHFOJFKKB.CBDJJOKGKHC(m_Guid, behaviour.volume * num3);
						HCJILPCEJLF.IMEHFOJFKKB.GMOHIAKOJEA(m_Guid, behaviour.pitch);
						if (!string.IsNullOrEmpty(m_AisacControls))
						{
							HCJILPCEJLF.IMEHFOJFKKB.DCHHELKHBCI(m_Guid, m_AisacControls, behaviour.AISACValue);
						}
						HCJILPCEJLF.IMEHFOJFKKB.JKGNIOMBKLD(m_Guid, behaviour.playback);
						HCJILPCEJLF.IMEHFOJFKKB.JKLLIJIJCDC(m_Bind, m_Guid);
					}
					else
					{
						CriAtomSourceBase criAtomSourceBase = ((behaviour.HasVoiceOwner && criAtomClipBase.GF2AudioType == PIHHLFFNOCK.Voice) ? behaviour.OwnedVoiceSource : m_Bind);
						if (criAtomSourceBase == null || criAtomSourceBase.player == null)
						{
							num2++;
							continue;
						}
						float volume = behaviour.volume * num3;
						criAtomSourceBase.player.SetVolume(volume);
						float pitch;
						if (m_ApplyPlayableSpeed)
						{
							float num4 = num * (float)timelineClip.timeScale;
							float num5 = Mathf.Clamp(num4, 0.5f, 2f);
							criAtomSourceBase.player.SetDspTimeStretchRatio(1f / num5);
							pitch = 1200f * (Mathf.Log(num4 / num5) / Mathf.Log(2f)) + behaviour.pitch;
						}
						else
						{
							pitch = behaviour.pitch;
						}
						criAtomSourceBase.player.SetPitch(pitch);
						if (!string.IsNullOrEmpty(m_AisacControls))
						{
							criAtomSourceBase.player.SetAisacControl(m_AisacControls, behaviour.AISACValue);
						}
						criAtomSourceBase.player.Update(behaviour.playback);
					}
				}
			}
			num2++;
		}
	}
}
