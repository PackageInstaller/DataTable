using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Managers;
using Lens.Gameplay.QTE;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class QTEBehaviour : PlayableBehaviour, IQTEResultSink
{
	public QTEClipConfig config = new QTEClipConfig();

	private static bool s_SuppressSubsequent;

	private static PlayableDirector s_SuppressSubsequentDirector;

	private static PlayableDirector s_CurrentQteDirector;

	private RectTransform m_QteRT;

	private float m_ClipStartRealTime;

	private float m_PrevRealTime;

	private bool m_QteLifecycleStarted;

	private bool m_SuccessLogicTriggered;

	private bool m_FailureLogicTriggered;

	private bool m_StoryEventRegistered;

	[NonSerialized]
	private QTERuntime m_Runtime;

	[NonSerialized]
	private QTEUiRootMount m_UiRootMount;

	[NonSerialized]
	private PlayableDirector m_Director;

	public static void SetSuppressSubsequent(bool val)
	{
		s_SuppressSubsequent = val;
		s_SuppressSubsequentDirector = (val ? s_CurrentQteDirector : null);
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		s_CurrentQteDirector = m_Director;
		m_QteLifecycleStarted = false;
		m_SuccessLogicTriggered = false;
		m_FailureLogicTriggered = false;
		m_StoryEventRegistered = false;
		EnsureRuntimeHelpers();
		m_UiRootMount.Reset();
	}

	public override void OnGraphStop(Playable playable)
	{
		CleanupRuntime(QTEStopReason.GraphStop);
		base.OnGraphStop(playable);
		QTEGroupManager.ClearForDirector(m_Director);
		ClearSuppressIfSameDirector(m_Director);
		if ((object)s_CurrentQteDirector == m_Director)
		{
			s_CurrentQteDirector = null;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		EnsureRuntimeHelpers();
		m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		s_CurrentQteDirector = m_Director;
		if (IsSuppressedFor(m_Director))
		{
			return;
		}
		m_ClipStartRealTime = GetRealTime();
		m_PrevRealTime = m_ClipStartRealTime;
		m_SuccessLogicTriggered = false;
		m_FailureLogicTriggered = false;
		GameObject gameObject = info.output.GetUserData() as GameObject;
		m_QteRT = ((gameObject != null) ? gameObject.GetComponent<RectTransform>() : null);
		if (!(m_QteRT == null))
		{
			Lens.Gameplay.QTE.IQTEPresentationView iQTEPresentationView = FindPresentation(m_QteRT);
			if (iQTEPresentationView != null)
			{
				m_UiRootMount.Capture(m_QteRT);
				m_QteRT.gameObject.SetActive(value: true);
				m_UiRootMount.MoveToUiRootForRuntime(m_QteRT);
				StoryRuntimeHelper.SetFullScreen(m_QteRT);
				QTEGroupManager.OnClipStart(m_Director, config.qteGroup);
				RegisterStoryEvent();
				StartRuntime(playable, iQTEPresentationView);
				m_QteLifecycleStarted = true;
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (!IsSuppressedFor(playable.GetGraph().GetResolver() as PlayableDirector) && m_Runtime != null && m_Runtime.isStarted)
		{
			float unscaledTime = Time.unscaledTime;
			float realDelta = Mathf.Max(0f, unscaledTime - m_PrevRealTime);
			m_PrevRealTime = unscaledTime;
			m_Runtime.Tick(realDelta);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_QteLifecycleStarted && (m_Runtime == null || !m_Runtime.isWaitingForPresentation))
		{
			if (!m_SuccessLogicTriggered && !m_FailureLogicTriggered && m_Runtime != null && !m_Runtime.hasSucceeded && !m_Runtime.hasFailed && IsPlayableAtEnd(playable))
			{
				m_Runtime.CompleteAsFailure(dispatchBeforePresentation: true);
			}
			else
			{
				CleanupRuntime(QTEStopReason.Cancelled);
			}
		}
	}

	public void OnQTEResult(QTEResult result)
	{
		switch (result)
		{
		case QTEResult.Success:
			TriggerQTESuccessLogic();
			break;
		case QTEResult.Failure:
			TriggerQTEFailureLogic();
			break;
		}
	}

	private void StartRuntime(Playable playable, Lens.Gameplay.QTE.IQTEPresentationView presentation)
	{
		EInputKeyType runtimeKeyType = config.GetRuntimeKeyType();
		QTERunContext context = new QTERunContext
		{
			config = config.ToRuntimeConfig(),
			duration = (float)playable.GetDuration(),
			qteRoot = m_QteRT,
			presentation = presentation,
			inputService = new StoryQTEInputService(runtimeKeyType),
			audioService = ((presentation is QTEInputOnlyView) ? null : new StoryQTEAudioService()),
			resultSink = this
		};
		m_Runtime.Start(context);
	}

	private void CleanupRuntime(QTEStopReason reason)
	{
		CleanupStoryBindings();
		m_Runtime?.Stop(reason);
		if (m_QteRT != null)
		{
			if (reason == QTEStopReason.GraphStop)
			{
				m_UiRootMount?.RestoreOrDestroyIfOwnerGone(m_QteRT);
			}
			else
			{
				m_UiRootMount?.Restore(m_QteRT);
			}
		}
		m_QteLifecycleStarted = false;
	}

	private void RegisterStoryEvent()
	{
		if (!m_StoryEventRegistered)
		{
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.QTEClipSuccess, OnQTEClipSuccess);
			m_StoryEventRegistered = true;
		}
	}

	private void CleanupStoryBindings()
	{
		if (m_StoryEventRegistered)
		{
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.QTEClipSuccess, OnQTEClipSuccess);
			m_StoryEventRegistered = false;
		}
	}

	private static bool IsSuppressedFor(PlayableDirector director)
	{
		if (!s_SuppressSubsequent)
		{
			return false;
		}
		if ((object)s_SuppressSubsequentDirector != null)
		{
			return (object)s_SuppressSubsequentDirector == director;
		}
		return true;
	}

	private static void ClearSuppressIfSameDirector(PlayableDirector director)
	{
		if (s_SuppressSubsequent && ((object)s_SuppressSubsequentDirector == null || (object)s_SuppressSubsequentDirector == director))
		{
			s_SuppressSubsequent = false;
			s_SuppressSubsequentDirector = null;
		}
	}

	private void EnsureRuntimeHelpers()
	{
		if (m_Runtime == null)
		{
			m_Runtime = new QTERuntime();
		}
		if (m_UiRootMount == null)
		{
			m_UiRootMount = new QTEUiRootMount();
		}
	}

	private static Lens.Gameplay.QTE.IQTEPresentationView FindPresentation(RectTransform root)
	{
		if (!(root != null))
		{
			return null;
		}
		return root.GetComponent<QTEPresentationViewBase>();
	}

	private float GetRealTime()
	{
		if (!Application.isPlaying)
		{
			return Time.realtimeSinceStartup;
		}
		return Time.unscaledTime;
	}

	private void TriggerQTEFailureLogic()
	{
		if (!m_FailureLogicTriggered)
		{
			m_FailureLogicTriggered = true;
			CleanupStoryBindings();
			s_CurrentQteDirector = m_Director;
			QTEGroupManager.OnClipEnd(m_Director, config.qteGroup, config, hasSucceeded: false);
		}
	}

	private void TriggerQTESuccessLogic()
	{
		if (!m_SuccessLogicTriggered)
		{
			m_SuccessLogicTriggered = true;
			CleanupStoryBindings();
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.QTEClipSuccess, VarList.Get() < config.qteGroup);
			s_CurrentQteDirector = m_Director;
			QTEGroupManager.OnClipEnd(m_Director, config.qteGroup, config, hasSucceeded: true);
		}
	}

	private void OnQTEClipSuccess(EStoryEvent id, VarList args)
	{
		if (args.count > 0 && args.GetInt(0) == config.qteGroup)
		{
			m_Runtime?.MarkSucceededFromGroup();
		}
	}

	private static bool IsPlayableAtEnd(Playable playable)
	{
		double duration = playable.GetDuration();
		if (double.IsInfinity(duration) || duration <= 0.0)
		{
			return false;
		}
		return playable.GetTime() >= duration - 0.0001;
	}
}
