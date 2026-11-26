using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story.ResStream;
using Lens.Gameplay.Tools;
using Spine;
using Spine.Unity;
using Spine.Unity.Playables;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua;

namespace Lens.Gameplay.Story;

public abstract class StoryFragment : MonoBehaviour
{
	public enum EMovieBGColor
	{
		EWhite,
		EBlack
	}

	public enum EStoryLodLv
	{
		Null = -3,
		Unlock,
		LockExtra,
		LockLod0,
		LockLod1,
		LockLod2
	}

	public int id;

	public string description;

	public TimelineAsset timelineAsset;

	public PlayableDirector director;

	public int nextFragmentID = -1;

	public GameObject movieObj;

	public EMovieBGColor movieBGType;

	public EFragmentBgAudio muteBg;

	public EStoryLodLv charaLodLv = EStoryLodLv.Null;

	public float overTimer = 0.5f;

	public float noSkipDuration;

	public bool config_IsCanSkip = true;

	public bool config_IsAutoSkipNext;

	public bool config_IsSkipBreak;

	private HashSet<IStoryFragmentLifecycle> m_Lifecycles = new HashSet<IStoryFragmentLifecycle>();

	private List<KeyValuePair<SkeletonGraphic, int>> m_SkeletonGraphicList;

	protected float m_PlayTime;

	protected float m_TimelineTime;

	protected double m_FixedDurationMarkerTime = -1.0;

	public bool IsEnding;

	public int EndingNum;

	public string tlAssetPath;

	protected FragmentState m_fragmentState;

	[BlackList]
	public List<StoryCharacterModelTimelineInfo> CharacterModelBindingInfos = new List<StoryCharacterModelTimelineInfo>();

	public List<StoryActor> listHideCharacter = new List<StoryActor>();

	public List<StoryActor> listShowCharacter = new List<StoryActor>();

	private List<AssetOperation> m_listHandle = new List<AssetOperation>();

	private bool m_lastIsCanSkip;

	private List<StoryActor> m_TempleActorList = new List<StoryActor>();

	protected StorySection m_Section;

	private bool m_IsReadyToEnd;

	private bool m_IsReadyToEndInterrupted;

	private Action m_IsReadyToEndContinue;

	private Action<PlayableDirector> m_DirectorStopCb;

	private bool m_IsDestroy;

	public abstract string FragmentTypeName { get; }

	public abstract StoryFragmentType FragmentType { get; }

	public virtual bool HasTimeline => true;

	public PlayableDirector GetDirector => director;

	public StoryFragment controlLastFrag { get; private set; }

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

	public FragmentState GetFragmentState => m_fragmentState;

	protected bool IsPlayAborted
	{
		get
		{
			if (!m_IsDestroy)
			{
				return m_Section == null;
			}
			return true;
		}
	}

	public void SetControlTime(double startTime, double endTime)
	{
		controlStartTime = startTime;
		controlEndTime = endTime;
	}

	public void SetControlLastFrag(StoryFragment frag)
	{
		controlLastFrag = frag;
	}

	public virtual bool IsCanSkip()
	{
		if (!config_IsCanSkip || !(m_PlayTime >= Mathf.Max(noSkipDuration, 2f)))
		{
			return m_fragmentState == FragmentState.kTimeLineEnd;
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
			StoryLog.LogError(m_Section.name + "的" + GetDirector.name + "缺少timeline asset");
			return;
		}
		if (Application.isPlaying && m_Section.StoryType == StoryType.NormalStory)
		{
			StoryRuntimeHelper.CloneTimelineAssetAndInitTracks(GetDirector, isMale);
			StoryRuntimeHelper.CloneAudioClipsToFragment(this, m_Section.GetAudioTimelineClips(name), isMale, m_Section.hasControlAudioTrack);
			double timelineTime = StoryRuntimeHelper.GetTimelineTime(GetDirector.playableAsset as TimelineAsset);
			StoryRuntimeHelper.AdjustTimelineLength(this, m_Section.controlDirector, timelineTime);
			StoryRuntimeHelper.AddAudioSubtitleClip(this, m_Section.GetAudioSubtitleClips(name));
			timelineAsset = GetDirector.playableAsset as TimelineAsset;
			CollectFixedDurationMarker();
		}
		CinemachineBrain mainCinemachineBrain = StoryRuntimeHelper.GetMainCinemachineBrain();
		TimelineAsset tAsset = GetDirector.playableAsset as TimelineAsset;
		foreach (CharacterActor charaActor in m_Section.layout.characterActors)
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
			InitStructureTracks(tAsset, mainCinemachineBrain, isMale);
		}
		GetDirector.enabled = true;
		GetDirector.stopped -= OnDirectorStopCallback;
		GetDirector.stopped += OnDirectorStopCallback;
	}

	public void InitFragmentBindings(bool isMale)
	{
		if (HasTimeline && !(GetDirector.playableAsset == null) && Application.isPlaying)
		{
			InitBindingTracks(GetDirector.playableAsset as TimelineAsset, isMale);
			if (m_Section.StoryType == StoryType.NormalStory)
			{
				CollectSpineTrackInfos();
			}
		}
	}

	private void InitStructureTracks(TimelineAsset tAsset, UnityEngine.Object mainCameraBrain, bool isMale)
	{
		foreach (TrackAsset outputTrack in tAsset.GetOutputTracks())
		{
			if (mainCameraBrain != null && outputTrack is CinemachineTrack)
			{
				GetDirector.SetGenericBinding(outputTrack, mainCameraBrain);
			}
			StoryRuntimeHelper.AutoMuteMaleFemaleTrack(outputTrack, isMale);
		}
		StoryRuntimeHelper.AutoMutePlatformGroups(tAsset);
	}

	private void InitBindingTracks(TimelineAsset tAsset, bool isMale)
	{
		GameObject mainPlayerGo = AzurWorld.StoryMgr.controller.mainPlayerGo;
		List<GameObject> list = new List<GameObject>();
		foreach (CharacterActor characterActor in m_Section.layout.characterActors)
		{
			if (characterActor.isMainPlayer)
			{
				list.Add(characterActor.gameObject);
			}
		}
		bool flag = m_Section.storyReplaceParam != null && m_Section.storyReplaceParam.replaceItems.Count > 0;
		foreach (TrackAsset outputTrack in tAsset.GetOutputTracks())
		{
			UnityEngine.Object genericBinding = director.GetGenericBinding(outputTrack);
			if (genericBinding == null)
			{
				WarnTrackBindingMissing(outputTrack);
				continue;
			}
			if (IsBindMainPlayer(genericBinding, mainPlayerGo, list))
			{
				StoryRuntimeHelper.InitMainPlayerAnimationTrack(outputTrack, GetDirector, isMale);
			}
			else if (outputTrack is StoryCharacterMouthShapeTrack)
			{
				foreach (TimelineClip clip in outputTrack.GetClips())
				{
					if (clip != null && !(clip.asset == null))
					{
						StoryCharacterMouthShapeClip storyCharacterMouthShapeClip = clip.asset as StoryCharacterMouthShapeClip;
						if (!(storyCharacterMouthShapeClip?.config?.clip == null))
						{
							StoryRuntimeHelper.LoadAndApplyLocalizedMouthShapeClip(storyCharacterMouthShapeClip, clip);
						}
					}
				}
			}
			if (flag)
			{
				StoryRuntimeHelper.CheckReplaceParam(director, outputTrack, genericBinding);
			}
		}
	}

	private void WarnTrackBindingMissing(TrackAsset track)
	{
		StoryResController resStream = m_Section.ResStream;
		if (resStream != null && !(track == null))
		{
			long num = resStream.ResolveTrackTargetUid(track);
			if (num != 0L && resStream.IsUnitMounted(num))
			{
				MJLog.LogError("[StoryProject][f{0}]:【剧情初始化】轨道绑定未接回 frag={1} track={2}", Time.frameCount, name, track.name, ELogModule.Story);
			}
		}
	}

	private static bool IsBindMainPlayer(UnityEngine.Object bindObj, GameObject mainGo, List<GameObject> mainCharacterGos)
	{
		if (bindObj is GameObject gameObject && (bool)gameObject)
		{
			if (!(gameObject == mainGo))
			{
				return mainCharacterGos.Contains(gameObject);
			}
			return true;
		}
		if (bindObj is Transform transform && (bool)transform)
		{
			if (!(transform == mainGo?.transform))
			{
				return mainCharacterGos.Contains(transform.gameObject);
			}
			return true;
		}
		if (bindObj is Component component && (bool)component)
		{
			if (!(component.transform == mainGo?.transform))
			{
				return mainCharacterGos.Contains(component.gameObject);
			}
			return true;
		}
		return false;
	}

	public virtual void Init(StorySection section, bool isMale)
	{
		m_Section = section;
		m_fragmentState = FragmentState.kIdle;
		if (!m_Section.IsAsyncLoad)
		{
			InitFragment(isMale);
			optionalEndNum = 0;
		}
	}

	public virtual void Play()
	{
		if (IsPlayAborted)
		{
			StoryLog.LogWarning("[StoryFragment.Play] " + name + " 已销毁或 Section 为空，中止播放");
			return;
		}
		bool isMale = AzurWorld.StoryMgr.IsMale;
		m_IsReadyToEnd = false;
		m_IsReadyToEndInterrupted = false;
		m_IsReadyToEndContinue = null;
		m_PlayTime = 0f;
		m_TimelineTime = 0f;
		m_fragmentState = FragmentState.kPlaying;
		if (m_Section.IsAsyncLoad && !StoryManager.IsEditingMode)
		{
			DelayLoadTl(isMale);
		}
		m_Section.layout.GetActors(ref m_TempleActorList);
		foreach (StoryActor templeActor in m_TempleActorList)
		{
			templeActor.OnFragmentStart();
		}
		m_TempleActorList.Clear();
		foreach (StoryActor item in listShowCharacter)
		{
			if (!(item == null))
			{
				item.gameObject.SetActive(value: true);
				if (item is CharacterActor { control: { PlayableAnimancer: { } playableAnimancer } })
				{
					playableAnimancer.Evaluate();
				}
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
				StoryActorFollowTarget[] storyActorFollowTargets = m_Section.storyActorFollowTargets;
				foreach (StoryActorFollowTarget storyActorFollowTarget in storyActorFollowTargets)
				{
					if (storyActorFollowTarget != null)
					{
						storyActorFollowTarget.UpdateTransform();
					}
				}
			}
		}
		RefreshPlaySpeed();
		foreach (StoryActor item2 in listHideCharacter)
		{
			if (!(item2 == null))
			{
				item2.gameObject.SetActive(value: false);
			}
		}
		StoryManager.StoryOnPlayFragment();
		m_lastIsCanSkip = IsCanSkip();
		StoryManager.StoryOnSkipChanged(IsCanSkip());
	}

	public virtual void SetPlaySpeed(float speed)
	{
		RefreshPlaySpeed();
	}

	public virtual void OnTimelineStop()
	{
		m_fragmentState = FragmentState.kTimeLineEnd;
		m_lastIsCanSkip = IsCanSkip();
		StoryManager.StoryOnSkipChanged(IsCanSkip());
		if (IsAutoSkipNext() || (config_IsAutoSkipNext && m_Section.IsLastFragment()))
		{
			m_Section.PlayNextDialog();
		}
		else
		{
			StoryManager.StoryCheckAuto();
		}
	}

	public virtual void Stop()
	{
		if (m_fragmentState == FragmentState.kDone)
		{
			return;
		}
		foreach (IStoryFragmentLifecycle lifecycle in m_Lifecycles)
		{
			lifecycle?.OnFragmentPreEnd(this);
		}
		if (HasTimeline)
		{
			if (GetDirector.state == PlayState.Playing)
			{
				GetDirector.time = GetDirector.duration;
				GetDirector.Evaluate();
			}
			GetDirector.Stop();
		}
		foreach (IStoryFragmentLifecycle lifecycle2 in m_Lifecycles)
		{
			lifecycle2?.OnFragmentEnd(this);
		}
		OnStop();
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
		m_fragmentState = FragmentState.kDone;
		m_Section.layout.GetActors(ref m_TempleActorList);
		foreach (StoryActor templeActor in m_TempleActorList)
		{
			templeActor.OnFragmentStop();
		}
		m_TempleActorList.Clear();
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
			foreach (IStoryFragmentLifecycle lifecycle in m_Lifecycles)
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
		if (!isInterrupted)
		{
			m_Section.GetNextIndex(out var nextIndex, out var isEnd);
			if (m_Section != null)
			{
				m_Section.PlayWithIndex(nextIndex, isEnd);
			}
		}
	}

	public virtual void PlayNextDialog()
	{
		m_Section.Skip();
	}

	public virtual bool IsFragmentEnd()
	{
		return m_fragmentState == FragmentState.kTimeLineEnd;
	}

	public virtual void OnUpdate(float delta)
	{
		m_TimelineTime += delta * playSpeed;
		if (m_fragmentState != FragmentState.kPlaying)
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
			StoryManager.StoryOnSkipChanged(IsCanSkip());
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

	public void RegisterLifecycle(IStoryFragmentLifecycle lifecycle)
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
		foreach (IStoryFragmentLifecycle lifecycle in m_Lifecycles)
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
		return textData.speaker_Name.value.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
	}

	protected string GetContent(TDStoryText textData)
	{
		return StoryRuntimeHelper.GetRealHeroDialogContent(textData);
	}

	protected string GetVoiceEventId(TDStoryText textData)
	{
		return textData.voiceEventId;
	}

	protected StoryFragmentConfigAsset.FragmentConfigData GetFragmentConfig()
	{
		return m_Section?.controller?.dataConfig?.GetConfig<StoryFragmentConfigAsset>()?.Get(id);
	}

	private void BindCharacterModelTimeline(CharacterActor characterActor)
	{
		if (this == null || m_Section == null)
		{
			return;
		}
		List<CharacterActor> characterActors = m_Section.layout.characterActors;
		TimelineAsset timelineAsset = GetDirector.playableAsset as TimelineAsset;
		ITImelineRetarget[] componentsInChildren = characterActor.GetComponentsInChildren<ITImelineRetarget>();
		StoryRuntimeHelper.StoryRetarget(characterActor.GetEntityGo, componentsInChildren);
		for (int i = 0; i < CharacterModelBindingInfos.Count; i++)
		{
			StoryCharacterModelTimelineInfo storyCharacterModelTimelineInfo = CharacterModelBindingInfos.get_Item(i);
			if (storyCharacterModelTimelineInfo.CharacterIdx < 0 || storyCharacterModelTimelineInfo.CharacterIdx >= characterActors.Count)
			{
				continue;
			}
			CharacterActor characterActor2 = characterActors.get_Item(storyCharacterModelTimelineInfo.CharacterIdx);
			if (!(characterActor2.GetEntityGo == null) && !(characterActor2 != characterActor) && storyCharacterModelTimelineInfo.TrackIdx >= 0 && storyCharacterModelTimelineInfo.TrackIdx < timelineAsset.outputTrackCount)
			{
				TrackAsset outputTrack = timelineAsset.GetOutputTrack(storyCharacterModelTimelineInfo.TrackIdx);
				UnityEngine.Object obj = null;
				if (storyCharacterModelTimelineInfo.BinderType == "GameObject")
				{
					obj = characterActor2.GetEntityGo;
				}
				else
				{
					obj = ((!(storyCharacterModelTimelineInfo.BinderType == "Transform")) ? characterActor2.GetEntityGo.GetComponent(storyCharacterModelTimelineInfo.BinderType) : characterActor2.GetEntityGo.transform);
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
		AssetOperation item = StoryResManager.LoadRes<TimelineAsset>(tlAssetPath);
		timelineAsset = item.GetAsset<TimelineAsset>();
		GetDirector.playableAsset = timelineAsset;
		m_listHandle.Add(item);
		InitFragment(isMale);
		m_Section.ResStream?.BuildTrackIndex();
		m_Section.ResStream?.Build();
		InitFragmentBindings(isMale);
	}

	public void SetPause(bool isPause)
	{
		foreach (IStoryFragmentLifecycle lifecycle in m_Lifecycles)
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

	private void CollectFixedDurationMarker()
	{
		m_FixedDurationMarkerTime = -1.0;
		if (I18NManager.CurAudioLanguage == I18NConst.ELanguage.Chs || timelineAsset == null || timelineAsset.markerTrack == null)
		{
			return;
		}
		double? num = null;
		int num2 = 0;
		foreach (IMarker marker in timelineAsset.markerTrack.GetMarkers())
		{
			if (marker is StoryFixedDurationMarker)
			{
				num2++;
				if (!num.HasValue || marker.time < num)
				{
					num = marker.time;
				}
			}
		}
		if (num2 != 0)
		{
			if (num2 > 1)
			{
				StoryLog.LogWarning($"[FixedDurationMarker] Fragment '{gameObject.name}' 存在 {num2} 个固定时长标记，" + $"规范要求仅允许1个，将使用时间最近的标记: {num.Value}");
			}
			double num3 = ((GetDirector != null) ? GetDirector.duration : 0.0);
			if (num.Value > num3)
			{
				StoryLog.LogWarning($"[FixedDurationMarker] Fragment '{gameObject.name}' 标记时间 {num.Value} " + $"超过 Timeline 总时长 {num3}，请策划检查配置");
			}
			m_FixedDurationMarkerTime = num.Value;
		}
	}

	protected bool ShouldApplyFixedDurationMarker()
	{
		if (m_FixedDurationMarkerTime > 0.0 && I18NManager.CurAudioLanguage != I18NConst.ELanguage.Chs)
		{
			return AzurWorld.StoryMgr.IsAutoPlay();
		}
		return false;
	}

	public virtual bool IsReadyToAutoSkip()
	{
		bool flag = IsFragmentEnd();
		if (ShouldApplyFixedDurationMarker() && (double)m_PlayTime < m_FixedDurationMarkerTime && !flag)
		{
			return false;
		}
		return flag;
	}

	public double GetRemainingTimelineSec()
	{
		if (!HasTimeline || director == null)
		{
			return 3.4028234663852886E+38;
		}
		double num = director.duration - director.time;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num;
	}

	protected DialogUpdateExtParams BuildDialogExtParams(DialogUIStyle style)
	{
		StoryFragmentConfigAsset.FragmentConfigData fragmentConfigData = ((style == DialogUIStyle.kBlackScreen) ? GetFragmentConfig() : null);
		return new DialogUpdateExtParams
		{
			isBlackFadeIn = (fragmentConfigData?.isBlackScreenFadeIn ?? true),
			isBlackFadeOut = (fragmentConfigData?.isBlackScreenFadeOut ?? true)
		};
	}

	public bool IsTimelinePassed(double time)
	{
		if (IsFragmentEnd())
		{
			return true;
		}
		if (director != null)
		{
			return director.time >= time;
		}
		return false;
	}
}
