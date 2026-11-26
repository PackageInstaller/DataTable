using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using Spine;
using Spine.Unity;
using Spine.Unity.Playables;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua;

namespace Lens.Gameplay.DormProcess;

public abstract class DormProcessFragment : MonoBehaviour
{
	public enum EMovieBGColor
	{
		EWhite,
		EBlack
	}

	public int id;

	public string description;

	public TimelineAsset timelineAsset;

	public PlayableDirector director;

	public int nextFragmentID = -1;

	public GameObject movieObj;

	public EMovieBGColor movieBGType;

	public EDormProcessFragmentBgAudio muteBg;

	[HideInInspector]
	public EDormProcessFragmentBlackScreen blackScreen;

	public float overTimer = 0.5f;

	public float noSkipDuration;

	public bool config_IsCanSkip = true;

	public bool config_IsAutoSkipNext = true;

	public bool config_IsSkipBreak;

	public bool config_IsStopToEndFrame = true;

	private HashSet<IDormProcessFragmentLifeCycle> m_Lifecycles = new HashSet<IDormProcessFragmentLifeCycle>();

	private List<KeyValuePair<SkeletonGraphic, int>> m_SkeletonGraphicList;

	protected float m_PlayTime;

	protected float m_TimelineTime;

	public bool IsEnding;

	public int EndingNum;

	public string tlAssetPath;

	protected EDormProcessFragmentState m_fragmentState;

	[BlackList]
	public List<DormProcessCharacterModelTimelineInfo> CharacterModelBindingInfos = new List<DormProcessCharacterModelTimelineInfo>();

	public List<DormProcessActor> listHideCharacter = new List<DormProcessActor>();

	public List<DormProcessActor> listShowCharacter = new List<DormProcessActor>();

	private List<AssetOperation> m_listHandle = new List<AssetOperation>();

	private bool m_lastIsCanSkip;

	private List<DormProcessActor> m_TempleActorList = new List<DormProcessActor>();

	protected DormProcessSection m_Section;

	private bool m_IsReadyToEnd;

	private bool m_IsReadyToEndInterrupted;

	private Action m_IsReadyToEndContinue;

	private Action<PlayableDirector> m_DirectorStopCb;

	private bool m_IsDestroy;

	public abstract string FragmentTypeName { get; }

	public abstract EDormProcessFragmentType FragmentType { get; }

	public virtual bool HasTimeline => true;

	public PlayableDirector GetDirector => director;

	public double controlStartTime { get; private set; }

	public double controlEndTime { get; private set; }

	protected float playSpeed
	{
		get
		{
			if (!(m_Section != null))
			{
				return 1f;
			}
			return m_Section.playSpeed;
		}
	}

	public int optionalEndNum { get; protected set; }

	public EDormProcessFragmentState GetFragmentState => m_fragmentState;

	public void SetControlTime(double startTime, double endTime)
	{
		controlStartTime = startTime;
		controlEndTime = endTime;
	}

	public virtual bool IsCanSkip()
	{
		if (!config_IsCanSkip || !(m_PlayTime >= Mathf.Max(noSkipDuration, 1f)))
		{
			return m_fragmentState == EDormProcessFragmentState.kTimeLineEnd;
		}
		return true;
	}

	public bool IsAutoSkipNext()
	{
		return config_IsAutoSkipNext;
	}

	protected virtual void InitFragment(bool isMale)
	{
		if (!HasTimeline)
		{
			return;
		}
		if (GetDirector.playableAsset == null)
		{
			DormProcessLog.LogError(m_Section.name + "的" + GetDirector.name + "缺少timeline asset");
			return;
		}
		if (Application.isPlaying && m_Section.StoryType == EDormProcessType.NormalStory)
		{
			DormProcessRuntimeHelper.GetTimelineTime(GetDirector.playableAsset as TimelineAsset);
			DormProcessRuntimeHelper.CloneTimelineAssetAndInitTracks(GetDirector, isMale);
			this.timelineAsset = GetDirector.playableAsset as TimelineAsset;
			CollectSpineTrackInfos();
		}
		CinemachineBrain mainCinemachineBrain = DormProcessRuntimeHelper.GetMainCinemachineBrain();
		TimelineAsset timelineAsset = GetDirector.playableAsset as TimelineAsset;
		foreach (DormProcessCharacterActor charaActor in m_Section.layout.characterActors)
		{
			if (charaActor.IsLoadCompleted)
			{
				BindCharacterModelTimeline(charaActor);
				continue;
			}
			charaActor.AddLoadCompleteAction(() =>
			{
				BindCharacterModelTimeline(charaActor);
			});
		}
		if (Application.isPlaying)
		{
			GameObject mainPlayerGo = AzurWorld.DormProcessMgr.controller.mainPlayerGo;
			bool flag = m_Section.storyReplaceParam != null && m_Section.storyReplaceParam.replaceItems.Count > 0;
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				if (mainCinemachineBrain != null && outputTrack is CinemachineTrack)
				{
					GetDirector.SetGenericBinding(outputTrack, mainCinemachineBrain);
				}
				UnityEngine.Object genericBinding = director.GetGenericBinding(outputTrack);
				if (genericBinding != null)
				{
					bool flag2 = false;
					if (genericBinding is GameObject gameObject && (bool)gameObject)
					{
						if (gameObject == mainPlayerGo)
						{
							flag2 = true;
						}
					}
					else if (genericBinding is Transform transform && (bool)transform)
					{
						if (transform == mainPlayerGo?.transform)
						{
							flag2 = true;
						}
					}
					else if (genericBinding is Component component && (bool)component && component.transform == mainPlayerGo?.transform)
					{
						flag2 = true;
					}
					if (flag2 && Application.isPlaying)
					{
						DormProcessRuntimeHelper.InitMainPlayerAnimationTrack(outputTrack, GetDirector, isMale);
					}
					if (flag)
					{
						DormProcessRuntimeHelper.CheckReplaceParam(director, outputTrack, genericBinding);
					}
				}
				DormProcessRuntimeHelper.AutoMuteMaleFemaleTrack(outputTrack, isMale);
			}
			if (m_Section.hasControlAudioTrack)
			{
				foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
				{
					if (rootTrack.name == "Audio Group")
					{
						rootTrack.muted = true;
					}
				}
			}
		}
		GetDirector.enabled = true;
		GetDirector.enabled = true;
		GetDirector.stopped -= OnDirectorStopCallback;
		GetDirector.stopped += OnDirectorStopCallback;
	}

	public virtual void Init(DormProcessSection section, bool isMale)
	{
		m_Section = section;
		m_fragmentState = EDormProcessFragmentState.kIdle;
		if (!m_Section.IsAsyncLoad)
		{
			InitFragment(isMale);
			optionalEndNum = 0;
		}
	}

	public virtual void Play()
	{
		bool isMale = AzurWorld.DormProcessMgr.IsMale;
		m_IsReadyToEnd = false;
		m_IsReadyToEndInterrupted = false;
		m_IsReadyToEndContinue = null;
		if (m_Section.GetLastFragmentBlackScreen)
		{
			UIManager.Close("pageMask");
			m_Section.SetFragmentBlackScreen(isBlackScreen: false);
		}
		_ = blackScreen;
		_ = 1;
		m_fragmentState = EDormProcessFragmentState.kPlaying;
		if (m_Section.IsAsyncLoad && !DormProcessManager.IsEditingMode)
		{
			DelayLoadTl(isMale);
		}
		m_Section.layout.GetActors(ref m_TempleActorList);
		foreach (DormProcessActor templeActor in m_TempleActorList)
		{
			templeActor.OnFragmentStart();
		}
		m_TempleActorList.Clear();
		foreach (DormProcessActor item in listShowCharacter)
		{
			if (!(item == null))
			{
				item.gameObject.SetActive(value: true);
			}
		}
		if (HasTimeline)
		{
			if (m_Section.controlDirector != null && controlEndTime > 0.0)
			{
				m_Section.controlDirector.time = controlStartTime;
				m_Section.controlDirector.Play();
				m_Section.controlDirector.Evaluate();
			}
			else
			{
				GetDirector.Play();
				GetDirector.Evaluate();
			}
			if (m_Section.storyActorFollowTargets != null)
			{
				DormProcessActorFollowTarget[] storyActorFollowTargets = m_Section.storyActorFollowTargets;
				foreach (DormProcessActorFollowTarget dormProcessActorFollowTarget in storyActorFollowTargets)
				{
					if (dormProcessActorFollowTarget != null)
					{
						dormProcessActorFollowTarget.UpdateTransform();
					}
				}
			}
		}
		RefreshPlaySpeed();
		foreach (DormProcessActor item2 in listHideCharacter)
		{
			if (!(item2 == null))
			{
				item2.gameObject.SetActive(value: false);
			}
		}
		DormProcessManager.StoryOnPlayFragment();
		m_lastIsCanSkip = IsCanSkip();
		DormProcessManager.StoryOnSkipChanged(IsCanSkip());
	}

	public virtual void SetPlaySpeed(float speed)
	{
		RefreshPlaySpeed();
	}

	public virtual void OnTimelineStop()
	{
		m_fragmentState = EDormProcessFragmentState.kTimeLineEnd;
		m_Section.PlayNextDialog();
	}

	public virtual void Stop()
	{
		if (m_Section.GetLastFragmentBlackScreen || blackScreen != EDormProcessFragmentBlackScreen.EStartOver)
		{
			if (m_fragmentState == EDormProcessFragmentState.kDone)
			{
				return;
			}
			foreach (IDormProcessFragmentLifeCycle lifecycle in m_Lifecycles)
			{
				lifecycle?.OnFragmentPreEnd(this);
			}
			if (HasTimeline)
			{
				if (GetDirector.state == PlayState.Playing && config_IsStopToEndFrame)
				{
					GetDirector.time = GetDirector.duration;
					GetDirector.Evaluate();
				}
				GetDirector.Stop();
			}
			foreach (IDormProcessFragmentLifeCycle lifecycle2 in m_Lifecycles)
			{
				lifecycle2?.OnFragmentEnd(this);
			}
			OnStop();
		}
		else if (blackScreen == EDormProcessFragmentBlackScreen.EStartOver)
		{
			m_Section.SetFragmentBlackScreen(isBlackScreen: true);
		}
		if (movieObj != null)
		{
			movieObj.SetActive(value: false);
		}
	}

	public virtual void OnStop()
	{
		if (m_IsDestroy)
		{
			return;
		}
		m_fragmentState = EDormProcessFragmentState.kDone;
		m_Section.layout.GetActors(ref m_TempleActorList);
		foreach (DormProcessActor templeActor in m_TempleActorList)
		{
			templeActor.OnFragmentStop();
		}
		m_TempleActorList.Clear();
		m_Lifecycles.Clear();
	}

	public void SetDirectorCallBack(Action<PlayableDirector> stopCb)
	{
		if (HasTimeline && stopCb != null)
		{
			m_DirectorStopCb = (Action<PlayableDirector>)Delegate.Remove(m_DirectorStopCb, stopCb);
			m_DirectorStopCb = (Action<PlayableDirector>)Delegate.Combine(m_DirectorStopCb, stopCb);
		}
	}

	public void RemoveDirectorCallBack(Action<PlayableDirector> stopCb)
	{
		if (HasTimeline && stopCb != null)
		{
			m_DirectorStopCb = (Action<PlayableDirector>)Delegate.Remove(m_DirectorStopCb, stopCb);
		}
	}

	public void OnDirectorStopCallback(PlayableDirector director)
	{
		if (Application.isPlaying && m_Section != null && m_Section.controlDirector != null)
		{
			m_Section.controlDirector.Pause();
		}
		m_DirectorStopCb?.Invoke(director);
	}

	public void InterruptFragEnd()
	{
		m_IsReadyToEndInterrupted = true;
	}

	public void ContinueFragEnd()
	{
		m_IsReadyToEndInterrupted = false;
		m_IsReadyToEndContinue?.Invoke();
	}

	public void OnFragmentReadyEnd(out bool isInterrupted, Action continueCb)
	{
		isInterrupted = false;
		if (!m_IsReadyToEnd)
		{
			m_IsReadyToEnd = true;
			foreach (IDormProcessFragmentLifeCycle lifecycle in m_Lifecycles)
			{
				lifecycle?.OnFragmentReadyEnd(this);
			}
		}
		if (m_IsReadyToEndInterrupted)
		{
			isInterrupted = true;
			m_IsReadyToEndContinue = continueCb;
		}
	}

	public virtual void Skip()
	{
		if (m_IsDestroy)
		{
			return;
		}
		OnFragmentReadyEnd(out var isInterrupted, Skip);
		if (isInterrupted)
		{
			return;
		}
		m_Section.GetNextIndex(out var nextIndex, out var isEnd);
		if (blackScreen == EDormProcessFragmentBlackScreen.EStopOver)
		{
			m_Section.SetFragmentBlackScreen(isBlackScreen: true);
			if (!m_IsDestroy && m_Section != null)
			{
				m_Section.PlayWithIndex(nextIndex, isEnd);
			}
		}
		else if (m_Section != null)
		{
			m_Section.PlayWithIndex(nextIndex, isEnd);
		}
	}

	public virtual void PlayNextDialog()
	{
		m_Section.Skip();
	}

	public virtual bool IsFragmentEnd()
	{
		return m_fragmentState == EDormProcessFragmentState.kTimeLineEnd;
	}

	public virtual void OnUpdate(float delta)
	{
		m_TimelineTime += delta * playSpeed;
		if (m_fragmentState != EDormProcessFragmentState.kPlaying)
		{
			return;
		}
		if (HasTimeline && GetDirector != null && GetDirector.extrapolationMode == DirectorWrapMode.Hold && (double)m_PlayTime >= GetDirector.duration)
		{
			m_DirectorStopCb?.Invoke(GetDirector);
			return;
		}
		m_PlayTime += delta * playSpeed;
		if (config_IsCanSkip && m_PlayTime >= noSkipDuration && m_lastIsCanSkip != IsCanSkip())
		{
			m_lastIsCanSkip = IsCanSkip();
			DormProcessManager.StoryOnSkipChanged(IsCanSkip());
		}
	}

	public virtual void Destroy()
	{
		if (m_IsDestroy)
		{
			return;
		}
		m_IsDestroy = true;
		if (Application.isPlaying)
		{
			foreach (AssetOperation item in m_listHandle)
			{
				item.Dispose();
			}
			m_listHandle.Clear();
		}
		m_Lifecycles.Clear();
		m_SkeletonGraphicList?.Clear();
		m_SkeletonGraphicList = null;
		m_DirectorStopCb = null;
		m_Section = null;
	}

	private void OnDestroy()
	{
		Destroy();
	}

	public void RegisterLifecycle(IDormProcessFragmentLifeCycle lifecycle)
	{
		m_Lifecycles.Add(lifecycle);
	}

	public virtual void RefreshPlaySpeed()
	{
		if (HasTimeline)
		{
			PlayableGraph playableGraph = GetDirector.playableGraph;
			if (playableGraph.IsValid())
			{
				playableGraph.GetRootPlayable(0).SetSpeed(playSpeed);
			}
		}
		if (movieObj != null)
		{
			StoryMovieController component = movieObj.GetComponent<StoryMovieController>();
			if (component != null && component.movieCtrl != null && component.movieCtrl.player != null)
			{
				component.movieCtrl.player.SetSpeed(playSpeed);
			}
		}
		if (m_SkeletonGraphicList != null)
		{
			foreach (KeyValuePair<SkeletonGraphic, int> skeletonGraphic in m_SkeletonGraphicList)
			{
				if (skeletonGraphic.Key != null)
				{
					TrackEntry current2 = skeletonGraphic.Key.AnimationState.GetCurrent(skeletonGraphic.Value);
					if (current2 != null)
					{
						current2.TimeScale = playSpeed;
					}
				}
			}
		}
		foreach (IDormProcessFragmentLifeCycle lifecycle in m_Lifecycles)
		{
			lifecycle?.OnSetSpeed(playSpeed);
		}
	}

	protected string GetSpeaker(TDStoryText textData)
	{
		if (textData == null)
		{
			return string.Empty;
		}
		return textData.speaker_Name.value.Replace("{playerName}", AzurWorld.DormProcessMgr.PlayerName);
	}

	protected string GetContent(TDStoryText textData)
	{
		return DormProcessRuntimeHelper.GetRealHeroDialogContent(textData);
	}

	protected string GetVoiceEventId(TDStoryText textData)
	{
		return textData.voiceEventId;
	}

	private void BindCharacterModelTimeline(DormProcessCharacterActor characterActor)
	{
		if (this == null || m_Section == null)
		{
			return;
		}
		List<DormProcessCharacterActor> characterActors = m_Section.layout.characterActors;
		TimelineAsset timelineAsset = GetDirector.playableAsset as TimelineAsset;
		List<ITImelineRetarget> scripts = characterActor.GetComponentsInChildren<ITImelineRetarget>().ToList();
		DormProcessRuntimeHelper.StoryRetarget(characterActor.GetEntityGo, scripts);
		for (int i = 0; i < CharacterModelBindingInfos.Count; i++)
		{
			DormProcessCharacterModelTimelineInfo dormProcessCharacterModelTimelineInfo = CharacterModelBindingInfos.get_Item(i);
			if (dormProcessCharacterModelTimelineInfo.CharacterIdx < 0 || dormProcessCharacterModelTimelineInfo.CharacterIdx >= characterActors.Count)
			{
				continue;
			}
			DormProcessCharacterActor dormProcessCharacterActor = characterActors.get_Item(dormProcessCharacterModelTimelineInfo.CharacterIdx);
			if (!(dormProcessCharacterActor.GetEntityGo == null) && !(dormProcessCharacterActor != characterActor) && dormProcessCharacterModelTimelineInfo.TrackIdx >= 0 && dormProcessCharacterModelTimelineInfo.TrackIdx < timelineAsset.outputTrackCount)
			{
				TrackAsset outputTrack = timelineAsset.GetOutputTrack(dormProcessCharacterModelTimelineInfo.TrackIdx);
				UnityEngine.Object obj = null;
				if (dormProcessCharacterModelTimelineInfo.BinderType == "GameObject")
				{
					obj = dormProcessCharacterActor.GetEntityGo;
				}
				else
				{
					obj = ((!(dormProcessCharacterModelTimelineInfo.BinderType == "Transform")) ? dormProcessCharacterActor.GetEntityGo.GetComponent(dormProcessCharacterModelTimelineInfo.BinderType) : dormProcessCharacterActor.GetEntityGo.transform);
				}
				if (!(obj == null))
				{
					GetDirector.SetGenericBinding(outputTrack, obj);
				}
			}
		}
	}

	public void DelayLoadTl(bool isMale)
	{
		AssetOperation item = DormProcessResManager.LoadRes<TimelineAsset>(tlAssetPath);
		timelineAsset = item.GetAsset<TimelineAsset>();
		GetDirector.playableAsset = timelineAsset;
		m_listHandle.Add(item);
		InitFragment(isMale);
	}

	public void SetPause(bool isPause)
	{
		foreach (IDormProcessFragmentLifeCycle lifecycle in m_Lifecycles)
		{
			lifecycle?.OnPause(isPause);
		}
	}

	private void CollectSpineTrackInfos()
	{
		if (!Application.isPlaying || timelineAsset == null)
		{
			return;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (!(outputTrack is SpineAnimationStateGraphicTrack spineAnimationStateGraphicTrack))
			{
				continue;
			}
			UnityEngine.Object genericBinding = director.GetGenericBinding(outputTrack);
			if (!(genericBinding == null) && genericBinding is SkeletonGraphic key)
			{
				if (m_SkeletonGraphicList == null)
				{
					m_SkeletonGraphicList = new List<KeyValuePair<SkeletonGraphic, int>>();
				}
				m_SkeletonGraphicList.Add(new KeyValuePair<SkeletonGraphic, int>(key, spineAnimationStateGraphicTrack.trackIndex));
			}
		}
	}
}
