using System;
using System.Collections.Generic;
using AK.Wwise;
using Assets.Scripts.Gameplay.Tools.TimelineExtensions.PetCatch;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchTimelineControl : TimelineControl, ITimeline, IPetCatchTimeline
{
	private LoopTime loopTime;

	private float m_curAnimationTime;

	private float m_curResultEventTime;

	private IModel m_owner;

	private IModel m_catchTarget;

	private Vector3 m_SphereOffset;

	private float m_maxCatchDistance;

	private PetCatchAnimationTimelineState m_animationState;

	private EPetCatchResultState m_resultState;

	private List<PetCatchEvent> m_animationEvents = new List<PetCatchEvent>();

	private PetCatchResultInfo m_petCatchResultInfo = new PetCatchResultInfo();

	private Dictionary<EPetCatchResultType, List<PetCatchEvent>> m_resultEvents = new Dictionary<EPetCatchResultType, List<PetCatchEvent>>
	{
		{
			EPetCatchResultType.First_Sucess,
			new List<PetCatchEvent>()
		},
		{
			EPetCatchResultType.Second_Sucess,
			new List<PetCatchEvent>()
		},
		{
			EPetCatchResultType.Third_Sucess,
			new List<PetCatchEvent>()
		},
		{
			EPetCatchResultType.First_Faild,
			new List<PetCatchEvent>()
		},
		{
			EPetCatchResultType.Second_Faild,
			new List<PetCatchEvent>()
		},
		{
			EPetCatchResultType.Third_Faild,
			new List<PetCatchEvent>()
		}
	};

	[NonSerialized]
	public EPetCatchResultType catchResultType;

	public PetCatchLineRender petCatchLineRender;

	public PetCatchChooseEffect petCatchChooseEffect;

	public PetCatchSphereEffect petCatchSphereEffect;

	public PetResultEffect petResultEffect;

	public PetCatchingEffect petCatchingEffect;

	public PetCatchBigNumEffect petCatchBigNumEffect;

	public PetCatchDarkEffect petCatchDarkEffect;

	private List<ICatchEffectt> catchEffectts = new List<ICatchEffectt>();

	private bool m_IsPause;

	private bool m_IsNeedChooseEffect = true;

	public event Action<EPetCatchTimelineEventType, PetCatchTimelineEventArgs> timeLineEvent;

	public event Action<EPetCatchTimelineEventType, EPetCatchResultType, PetCatchTimelineEventArgs> resultTimeLineEvent;

	public void SetResult(PetCatchResultInfo _info)
	{
		m_petCatchResultInfo = _info;
	}

	public void Sort()
	{
		CollectTimelineEventClips();
	}

	public void Play()
	{
		BindAnimationClip();
		OnAddEffect();
		m_animationState = PetCatchAnimationTimelineState.Start;
		m_resultState = EPetCatchResultState.None;
		m_curAnimationTime = 0f;
		m_curResultEventTime = 0f;
		playableDirector.extrapolationMode = DirectorWrapMode.Hold;
		playableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
		Sort();
		playableDirector?.Play();
	}

	private void BindAnimationClip()
	{
		foreach (TrackAsset outputTrack in (playableDirector.playableAsset as TimelineAsset).GetOutputTracks())
		{
			if (!(outputTrack is PetCatchEventTrack petCatchEventTrack))
			{
				continue;
			}
			foreach (TimelineClip clip in petCatchEventTrack.GetClips())
			{
				if (clip.asset is PetCatchAnimationClip petCatchAnimationClip)
				{
					petCatchAnimationClip.behavior.animator = m_owner.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
				}
			}
		}
	}

	private void OnAddEffect()
	{
		catchEffectts.Add(petCatchLineRender);
		catchEffectts.Add(petCatchChooseEffect);
		catchEffectts.Add(petCatchSphereEffect);
		catchEffectts.Add(petResultEffect);
		catchEffectts.Add(petCatchingEffect);
		catchEffectts.Add(petCatchBigNumEffect);
		catchEffectts.Add(petCatchDarkEffect);
		for (int i = 0; i < catchEffectts.Count; i++)
		{
			catchEffectts.get_Item(i).Init();
		}
	}

	private void OnRemoveEffect()
	{
		for (int i = 0; i < catchEffectts.Count; i++)
		{
			catchEffectts.get_Item(i).Stop();
		}
		catchEffectts.Clear();
	}

	private void CollectTimelineEventClips()
	{
		foreach (TrackAsset outputTrack in (playableDirector.playableAsset as TimelineAsset).GetOutputTracks())
		{
			if (outputTrack is PetCatchEventResultTrack petCatchEventResultTrack)
			{
				foreach (TimelineClip clip in petCatchEventResultTrack.GetClips())
				{
					List<PetCatchEvent> value2;
					if (clip.asset is PetCatchResultEventClip petCatchResultEventClip)
					{
						if (m_resultEvents.TryGetValue(petCatchEventResultTrack.petCatchResultType, out var value))
						{
							PetCatchEvent petCatchEvent = ClassManager.Get<PetCatchEvent>();
							petCatchEvent.startTime = petCatchResultEventClip.timelineClip.start;
							petCatchEvent.petCatchTimelineEventType = petCatchResultEventClip.petCatchTimelineEventType;
							petCatchEvent.petCatchResultType = petCatchEventResultTrack.petCatchResultType;
							petCatchEvent.args = petCatchResultEventClip.petCatchTimelineEventArgs;
							petCatchEvent.timelineEvent = OnTimelineResultEvent;
							value.Add(petCatchEvent);
						}
					}
					else if (clip.asset is PetCatchAudioClip petCatchAudioClip && m_resultEvents.TryGetValue(petCatchEventResultTrack.petCatchResultType, out value2))
					{
						PetCatchEvent petCatchEvent2 = ClassManager.Get<PetCatchEvent>();
						petCatchEvent2.startTime = petCatchAudioClip.timelineClip.start;
						petCatchEvent2.petCatchTimelineEventType = petCatchAudioClip.petCatchTimelineEventType;
						petCatchEvent2.petCatchResultType = petCatchEventResultTrack.petCatchResultType;
						petCatchEvent2.args = petCatchAudioClip.petCatchTimelineEventArgs;
						petCatchEvent2.timelineEvent = OnTimelineResultEvent;
						value2.Add(petCatchEvent2);
					}
				}
			}
			else if (outputTrack is PetCatchEventTrack petCatchEventTrack)
			{
				foreach (TimelineClip clip2 in petCatchEventTrack.GetClips())
				{
					if (clip2.asset is PetCatchEventClip petCatchEventClip)
					{
						PetCatchEvent petCatchEvent3 = ClassManager.Get<PetCatchEvent>();
						petCatchEvent3.startTime = petCatchEventClip.timelineClip.start;
						petCatchEvent3.petCatchTimelineEventType = petCatchEventClip.petCatchTimelineEventType;
						petCatchEvent3.args = petCatchEventClip.petCatchTimelineEventArgs;
						petCatchEvent3.timelineEvent = OnCatchTimelineAnimationEvent;
						m_animationEvents.Add(petCatchEvent3);
					}
					else if (clip2.asset is PetCatchAudioClip petCatchAudioClip2)
					{
						PetCatchEvent petCatchEvent4 = ClassManager.Get<PetCatchEvent>();
						petCatchEvent4.startTime = petCatchAudioClip2.timelineClip.start;
						petCatchEvent4.petCatchTimelineEventType = petCatchAudioClip2.petCatchTimelineEventType;
						petCatchEvent4.args = petCatchAudioClip2.petCatchTimelineEventArgs;
						petCatchEvent4.timelineEvent = OnCatchTimelineAnimationEvent;
						m_animationEvents.Add(petCatchEvent4);
					}
				}
			}
			else
			{
				if (!(outputTrack is PetCatchLoopTrack petCatchLoopTrack))
				{
					continue;
				}
				foreach (TimelineClip clip3 in petCatchLoopTrack.GetClips())
				{
					loopTime.startLoop = (float)clip3.start;
					loopTime.endLoop = (float)clip3.end;
				}
			}
		}
	}

	public void Evaluate(float deltaTime)
	{
		if (!m_IsPause)
		{
			UpdateAnimation(deltaTime);
			UpdateAnimationEvents();
			UpdateResultEvents(deltaTime);
			UpdateEffects(deltaTime);
		}
	}

	public void PauseTimeLine(bool _isPause)
	{
		m_IsPause = _isPause;
	}

	private void UpdateEffects(float deltaTime)
	{
		petCatchSphereEffect?.Update();
	}

	private void UpdateAnimation(float deltaTime)
	{
		if (m_animationState == PetCatchAnimationTimelineState.Start)
		{
			UpdateStart(deltaTime);
		}
		else if (m_animationState == PetCatchAnimationTimelineState.Loop)
		{
			UpdateLoop(deltaTime);
		}
		m_curAnimationTime += deltaTime;
		playableDirector.time = m_curAnimationTime;
		playableDirector.Evaluate();
		m_owner.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>()?.OnUpdate(deltaTime);
	}

	private void UpdateAnimationEvents()
	{
		for (int i = 0; i < m_animationEvents.Count; i++)
		{
			PetCatchEvent petCatchEvent = m_animationEvents.get_Item(i);
			if ((double)m_curAnimationTime >= petCatchEvent.startTime)
			{
				petCatchEvent.Execute();
			}
		}
	}

	private void UpdateResultEvents(float deltaTime)
	{
		if (m_resultState == EPetCatchResultState.None)
		{
			return;
		}
		m_curResultEventTime += deltaTime;
		List<PetCatchEvent> list = m_resultEvents.get_Item(m_petCatchResultInfo.catchResultType);
		for (int i = 0; i < list.Count; i++)
		{
			PetCatchEvent petCatchEvent = list.get_Item(i);
			if ((double)m_curResultEventTime >= petCatchEvent.startTime)
			{
				petCatchEvent.Execute();
			}
		}
	}

	public void Stop()
	{
		OnRemoveEffect();
		for (int i = 0; i < m_animationEvents.Count; i++)
		{
			ClassManager.Free(m_animationEvents.get_Item(i));
		}
		m_animationEvents.Clear();
		foreach (List<PetCatchEvent> value in m_resultEvents.Values)
		{
			for (int j = 0; j < value.Count; j++)
			{
				ClassManager.Free(value.get_Item(j));
			}
			value.Clear();
		}
		HideLineRender();
		m_resultState = EPetCatchResultState.None;
		m_animationState = PetCatchAnimationTimelineState.Start;
		playableDirector?.Stop();
		m_IsPause = false;
	}

	public void Switch(PetCatchAnimationTimelineState state)
	{
		m_animationState = state;
		m_curAnimationTime = loopTime.endLoop;
	}

	private void UpdateStart(float deltaTime)
	{
		if (m_curAnimationTime >= loopTime.startLoop)
		{
			m_animationState = PetCatchAnimationTimelineState.Loop;
		}
		if (petCatchLineRender != null)
		{
			petCatchLineRender.Update();
		}
	}

	private void UpdateLoop(float deltaTime)
	{
		if (m_curAnimationTime + deltaTime >= loopTime.endLoop)
		{
			m_curAnimationTime = loopTime.startLoop;
		}
		if (petCatchLineRender != null)
		{
			petCatchLineRender.Update();
		}
	}

	public void PlayLineRender()
	{
		if (m_owner != null && m_catchTarget != null)
		{
			Transform transform = m_catchTarget.GetTransform("Body");
			if (transform == null)
			{
				transform = m_catchTarget.transform;
			}
			petCatchLineRender?.ChangeTarget(m_owner.GetTransform("LeftHand"), transform, m_maxCatchDistance);
		}
	}

	public void SetTarget(IModel model)
	{
		if (model != null)
		{
			m_catchTarget = model;
			m_IsPause = false;
		}
	}

	public void SetOwner(IModel model, Vector3 sphereOffset)
	{
		if (model != null)
		{
			m_owner = model;
			m_SphereOffset = sphereOffset;
			m_IsPause = false;
		}
	}

	public void SetMaxCatchDistance(float maxCatchDistance)
	{
		m_maxCatchDistance = maxCatchDistance;
	}

	public void SetIsNeedChooseEffect(bool isNeedChooseEffect)
	{
		m_IsNeedChooseEffect = isNeedChooseEffect;
	}

	public void ShowLineRender()
	{
		petCatchLineRender?.Show();
	}

	public void HideLineRender()
	{
		petCatchLineRender?.Hide();
	}

	public void ChooseTarget(IModel model)
	{
		m_IsPause = false;
		m_catchTarget = model;
		if (m_IsNeedChooseEffect)
		{
			petCatchChooseEffect?.SetTarget(model);
			petCatchChooseEffect?.SetOwner(m_owner);
			PlayLineRender();
		}
		else
		{
			HideChooseEffect();
			HideLineRender();
		}
	}

	public void ChangeBallData()
	{
		petCatchSphereEffect.ChangeBallEff();
	}

	public void PlayChooseAudio()
	{
		if (!string.IsNullOrEmpty(petCatchChooseEffect.audioEvent))
		{
			AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(petCatchChooseEffect.audioEvent);
			if (audioSourceWrap.IsValid())
			{
				audioSourceWrap.SetAudioGameObject(m_owner.gameObject);
				audioSourceWrap.SetAutoRelease(isAutoRelease: true);
				audioSourceWrap.Play();
			}
		}
	}

	public void HideRimEffect()
	{
		petCatchChooseEffect?.HideRimEffet();
	}

	public void HideChooseEffect()
	{
		petCatchChooseEffect?.Hide();
	}

	public void DarkEndImmediately()
	{
		petCatchDarkEffect.EndImmediately();
	}

	public void StartCatch()
	{
		m_IsPause = false;
		m_resultState = EPetCatchResultState.Start;
	}

	private void OnCatchTimelineAnimationEvent(EPetCatchTimelineEventType type, EPetCatchResultType petCatchResultType, PetCatchTimelineEventArgs eventArgs)
	{
		timeLineEvent?.Invoke(type, eventArgs);
		switch (type)
		{
		case EPetCatchTimelineEventType.Timeline_CastShpere:
			petCatchSphereEffect.SetTarget(m_owner, m_SphereOffset);
			break;
		case EPetCatchTimelineEventType.Timeline_CastLineRender:
			ChooseTarget(m_catchTarget);
			break;
		case EPetCatchTimelineEventType.Timeline_LineRenderHide:
			HideLineRender();
			break;
		case EPetCatchTimelineEventType.Timeline_ChooseHide:
			HideRimEffect();
			break;
		case EPetCatchTimelineEventType.Timeline_SphereHide:
			petCatchSphereEffect?.HideSphere();
			break;
		case EPetCatchTimelineEventType.Timeline_ShpereBroke:
			petCatchSphereEffect?.Broke();
			break;
		case EPetCatchTimelineEventType.Timeline_StartDark:
			petCatchDarkEffect.Start();
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCatchRemoveMonster:
		case EPetCatchTimelineEventType.Timeline_ShowPetCatchResult:
			HideChooseEffect();
			break;
		}
		PlayAudio(eventArgs);
	}

	private void PlayAudio(PetCatchTimelineEventArgs args)
	{
		if (args.playAudio && !string.IsNullOrEmpty(args.audioEvent))
		{
			AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(args.audioEvent);
			if (audioSourceWrap.IsValid())
			{
				audioSourceWrap.SetAudioGameObject(m_owner.gameObject);
				audioSourceWrap.SetAutoRelease(isAutoRelease: true);
				audioSourceWrap.Play();
			}
		}
	}

	private void OnTimelineResultEvent(EPetCatchTimelineEventType type, EPetCatchResultType petCatchResultType, PetCatchTimelineEventArgs eventArgs)
	{
		resultTimeLineEvent?.Invoke(type, petCatchResultType, eventArgs);
		switch (type)
		{
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFirstMoveLineVfx:
			if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager6)
			{
				Transform camera5 = petCatchTacticsManager6.cineMachineCamera.transform;
				Transform monster5 = m_catchTarget.transform;
				petCatchingEffect.Play(camera5, monster5, 0, isStar: false);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraSecondMoveLineVfx:
			if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager2)
			{
				Transform camera = petCatchTacticsManager2.cineMachineCamera.transform;
				Transform monster = m_catchTarget.transform;
				_ = m_petCatchResultInfo.resultEffectInfos.get_Item(1).resultEffectType;
				petCatchingEffect.Play(camera, monster, 1, isStar: false);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraThirdMoveLineVfx:
			if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager4)
			{
				Transform camera3 = petCatchTacticsManager4.cineMachineCamera.transform;
				Transform monster3 = m_catchTarget.transform;
				_ = m_petCatchResultInfo.resultEffectInfos.get_Item(2).resultEffectType;
				petCatchingEffect.Play(camera3, monster3, 2, isStar: false);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFirstMoveStarVfx:
			if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager7)
			{
				Transform camera6 = petCatchTacticsManager7.cineMachineCamera.transform;
				Transform monster6 = m_catchTarget.transform;
				_ = m_petCatchResultInfo.resultEffectInfos.get_Item(0).lineRetEffectType;
				petCatchingEffect.Play(camera6, monster6, 0, isStar: true);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraSecondMoveStarVfx:
			if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager5)
			{
				Transform camera4 = petCatchTacticsManager5.cineMachineCamera.transform;
				Transform monster4 = m_catchTarget.transform;
				_ = m_petCatchResultInfo.resultEffectInfos.get_Item(1).lineRetEffectType;
				petCatchingEffect.Play(camera4, monster4, 1, isStar: true);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraThirdMoveStarVfx:
			if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager3)
			{
				Transform camera2 = petCatchTacticsManager3.cineMachineCamera.transform;
				Transform monster2 = m_catchTarget.transform;
				_ = m_petCatchResultInfo.resultEffectInfos.get_Item(2).lineRetEffectType;
				petCatchingEffect.Play(camera2, monster2, 2, isStar: true);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_UISuccessBigNum:
			if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager)
			{
				Transform target = petCatchTacticsManager.cineMachineCamera.transform;
				petCatchBigNumEffect.Play(target);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCatchSuccessEffect:
			petResultEffect.Play(m_catchTarget);
			break;
		case EPetCatchTimelineEventType.Timeline_EndDark:
			petCatchDarkEffect.End();
			break;
		}
		PlayAudio(eventArgs);
	}
}
