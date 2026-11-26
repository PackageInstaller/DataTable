using System;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessSection : MonoBehaviour
{
	private GameObject m_BPlusSectionNode;

	public string BPlusABPath;

	public string BPlusABName;

	public GameObject BPlusParent;

	[NonSerialized]
	public GameObject m_BPlusTimeline;

	public const string MainPlayerNameMale = "pre_1_15_199002";

	public const string MainPlayerNameFemale = "pre_1_06_199001";

	public EDormProcessType StoryType;

	public const string AUDIO_SPEED_KEY = "RTPC_Narrative_PlaySpeed";

	public const float MAX_PLAY_SPEED = 10f;

	public DormProcessLayout layout;

	public List<DormProcessFragment> fragments;

	public DormProcessFragment CurrentFragment;

	public Transform fragmentsRoot;

	public PlayableDirector controlDirector;

	[FormerlySerializedAs("rootPos")]
	public Vector3 RootPos;

	public Vector3 RootRot;

	[FormerlySerializedAs("folderPath")]
	public string FolderPath;

	[FormerlySerializedAs("sceneId")]
	public int SceneId;

	public List<string> SceneList = new List<string>();

	public EDormProcessAudioMode AudioMode;

	[FormerlySerializedAs("isRefusePlayTransformOffset")]
	public bool isIgnoreCallParamTransformSet;

	public bool isPresetStory;

	public bool IsAsyncLoad;

	public bool isOpenFlare;

	public DormProcessReplaceParam storyReplaceParam = new DormProcessReplaceParam();

	[NonSerialized]
	public Dictionary<GameObject, DormProcessReplaceRecord> storyReplacedObjs = new Dictionary<GameObject, DormProcessReplaceRecord>();

	[NonSerialized]
	public DormProcessActorFollowTarget[] storyActorFollowTargets;

	private EDormProcessAutoNextBlockReason m_AutoNextBlockReason = EDormProcessAutoNextBlockReason.None;

	private bool m_IsDestroy;

	private bool m_IsBlackScreen;

	public bool isMale { get; private set; }

	public bool hasControlAudioTrack { get; private set; }

	public int playFragCount { get; private set; }

	public Transform playRootTransform { get; private set; }

	public float playSpeed { get; private set; } = 1f;

	public bool isBlockAutoNext => m_AutoNextBlockReason != EDormProcessAutoNextBlockReason.None;

	public bool GetLastFragmentBlackScreen => m_IsBlackScreen;

	public void Init(bool isMale, Action initEndCb = null)
	{
		this.isMale = isMale;
		AzurWorld.DormProcessMgr.controller?.SetStoryState(EDormProcessState.InitSectionStart);
		Canvas canvas = transform.Find("[OtherAssets]/[UICanvas]")?.GetComponent<Canvas>();
		if (canvas != null)
		{
			canvas.enabled = false;
		}
		bool isRunEnd = false;
		bool layoutIsReady = false;
		bool bplusIsReady = false;
		InitSectionPos();
		InitControlTrack();
		storyReplacedObjs.Clear();
		storyActorFollowTargets = GetComponentsInChildren<DormProcessActorFollowTarget>(includeInactive: true);
		if (layout != null)
		{
			layout.OnAllCharacterActorLoaded += () =>
			{
				layoutIsReady = true;
				CheckInitIsReady();
			};
			layout.Init();
		}
		bplusIsReady = true;
		SetSectionPlayRootTransform(transform);
		InitStoryReplaceParam();
		if (fragments != null)
		{
			foreach (DormProcessFragment fragment in fragments)
			{
				fragment.Init(this, isMale);
			}
		}
		_ = IsAsyncLoad;
		isRunEnd = true;
		CheckInitIsReady();
		void CheckInitIsReady()
		{
			if (isRunEnd & layoutIsReady & bplusIsReady)
			{
				AzurWorld.DormProcessMgr.controller?.SetStoryState(EDormProcessState.InitSectionEnd);
				initEndCb?.Invoke();
			}
		}
	}

	private void InitSectionPos()
	{
		transform.position = RootPos;
	}

	private void SetSectionPlayRootTransform(Transform transform)
	{
		if (!transform)
		{
			DormProcessLog.LogError("设置剧情播放位置失败！输入的位置节点为空");
		}
		else
		{
			playRootTransform = transform;
		}
	}

	public void Play()
	{
		PlayWithIndex(0);
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		CheckControlDirectorFragEnd(deltaTime);
		if (CurrentFragment != null)
		{
			CurrentFragment.OnUpdate(deltaTime);
		}
	}

	public void Skip()
	{
		if (!(CurrentFragment == null))
		{
			CurrentFragment.RemoveDirectorCallBack(OnFragmentStopCb);
			CurrentFragment.Skip();
		}
	}

	public void Stop()
	{
		if (controlDirector != null)
		{
			controlDirector.Stop();
		}
		foreach (DormProcessFragment fragment in fragments)
		{
			fragment.RemoveDirectorCallBack(OnFragmentStopCb);
			fragment.Stop();
		}
		foreach (DormProcessCameraActor cameraActor in layout.cameraActors)
		{
			if (cameraActor.VirtualCamera != null)
			{
				cameraActor.VirtualCamera.enabled = false;
			}
		}
		m_IsBlackScreen = false;
	}

	public void GetNextIndex(out int nextIndex, out bool isEnd)
	{
		nextIndex = -1;
		isEnd = false;
		int nextFragmentID = CurrentFragment.nextFragmentID;
		if (nextFragmentID == -1)
		{
			int num = fragments.IndexOf(CurrentFragment);
			if (num == fragments.Count - 1 || CurrentFragment.IsEnding)
			{
				isEnd = true;
			}
			else
			{
				nextIndex = num + 1;
			}
			return;
		}
		for (int i = 0; i < fragments.Count; i++)
		{
			if (fragments.get_Item(i).id == nextFragmentID)
			{
				nextIndex = i;
				break;
			}
		}
	}

	public void PlayWithFragmentID(int fragmentID)
	{
		if (CurrentFragment != null)
		{
			CurrentFragment.OnFragmentReadyEnd(out var isInterrupted, () =>
			{
				PlayWithFragmentID(fragmentID);
			});
			if (isInterrupted)
			{
				return;
			}
		}
		bool isEnd = false;
		int num = fragments.FindIndex((DormProcessFragment a) => a.id == fragmentID);
		if (num == -1)
		{
			int num2 = fragments.IndexOf(CurrentFragment);
			if (num2 == fragments.Count - 1 || CurrentFragment.IsEnding)
			{
				isEnd = true;
			}
			else
			{
				num = num2 + 1;
			}
		}
		PlayWithIndex(num, isEnd);
	}

	public void PlayWithIndex(int index, bool isEnd = false)
	{
		if (isEnd)
		{
			AzurWorld.DormProcessMgr.controller.OnSectionEnd();
			return;
		}
		if (index < 0 || index >= fragments.Count)
		{
			DormProcessLog.LogError($"{name} 没有该索引片段:{index}");
			return;
		}
		EDormProcessFragmentBgAudio eDormProcessFragmentBgAudio = EDormProcessFragmentBgAudio.None;
		if (CurrentFragment != null)
		{
			eDormProcessFragmentBgAudio = CurrentFragment.muteBg;
			CurrentFragment.RemoveDirectorCallBack(OnFragmentStopCb);
			CurrentFragment.Stop();
		}
		CurrentFragment = GetFragmentByIdx(index);
		SetStory2DObj();
		if (!CurrentFragment.gameObject.activeSelf)
		{
			CurrentFragment.gameObject.SetActive(value: true);
		}
		CurrentFragment.SetDirectorCallBack(OnFragmentStopCb);
		CurrentFragment.Play();
		if (CurrentFragment != null)
		{
			_ = CurrentFragment.muteBg;
		}
		playFragCount++;
	}

	private DormProcessFragment GetFragmentByIdx(int idx)
	{
		if (idx >= fragments.Count || idx < 0)
		{
			return null;
		}
		return fragments.get_Item(idx);
	}

	private DormProcessFragment GetFragmentByID(int id)
	{
		if (id != -1)
		{
			return fragments.SingleOrDefault((DormProcessFragment a) => a.id == id);
		}
		return null;
	}

	public bool IsLastFragment()
	{
		if (CurrentFragment.nextFragmentID == -1 && (fragments.IndexOf(CurrentFragment) == fragments.Count - 1 || CurrentFragment.IsEnding))
		{
			return true;
		}
		return false;
	}

	public void ClearCurrentFragmentStopCb()
	{
		CurrentFragment.RemoveDirectorCallBack(OnFragmentStopCb);
	}

	private void OnFragmentStopCb(PlayableDirector director)
	{
		CurrentFragment.RemoveDirectorCallBack(OnFragmentStopCb);
		CurrentFragment.OnTimelineStop();
		AzurWorld.DormProcessMgr?.controller?.OnFragEndEvent(CurrentFragment.id);
	}

	public void ReleaseStoryVolume()
	{
		VolumeProfileManager.RemoveAll(EPriorityType.Story);
	}

	private void SetStory2DObj()
	{
		if (CurrentFragment.movieObj != null)
		{
			if (CurrentFragment.movieBGType == DormProcessFragment.EMovieBGColor.EBlack)
			{
				CurrentFragment.movieObj.GetComponent<StoryMovieController>().bg.color = Color.black;
			}
			if (CurrentFragment.movieBGType == DormProcessFragment.EMovieBGColor.EWhite)
			{
				CurrentFragment.movieObj.GetComponent<StoryMovieController>().bg.color = Color.white;
			}
			DormProcessManager.StorySetMovieObjParent(CurrentFragment.movieObj.transform);
		}
	}

	public void RuntimeStoryEnd(bool forceDispose = false)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (!isOpenFlare)
		{
			UnityEngine.Rendering.Azur.Flare.RemoveForceClose(UnityEngine.Rendering.Azur.Flare.EForceCloseReason.Story);
		}
		AzurWorld.DormProcessMgr.ClearPlayedFrag();
		if (controlDirector != null)
		{
			controlDirector.Stop();
		}
		if (!(CurrentFragment == null))
		{
			CurrentFragment = null;
			if (!forceDispose)
			{
				ReleaseStoryVolume();
				DormProcessRuntimeHelper.RevertReplaceWorldObj();
				OnSectionEndStoryCharacterCallback();
			}
		}
	}

	public void Destroy()
	{
		if (m_IsDestroy)
		{
			return;
		}
		m_IsDestroy = true;
		if (fragments != null)
		{
			foreach (DormProcessFragment fragment in fragments)
			{
				if (fragment != null)
				{
					fragment.Destroy();
				}
			}
		}
		if (layout != null)
		{
			layout.Destroy();
		}
		ReleaseStoryVolume();
		ReleaseBPlus();
		CurrentFragment = null;
	}

	private void OnDestroy()
	{
		Destroy();
	}

	public void SetFragmentBlackScreen(bool isBlackScreen)
	{
		m_IsBlackScreen = isBlackScreen;
	}

	private void InitStoryReplaceParam()
	{
		for (int i = 0; i < storyReplaceParam.replaceItems.Count; i++)
		{
			DormProcessReplaceItem dormProcessReplaceItem = storyReplaceParam.replaceItems.get_Item(i);
			if (!string.IsNullOrEmpty(dormProcessReplaceItem.targetPath) && dormProcessReplaceItem.target == null)
			{
				Transform transform = base.transform.Find(dormProcessReplaceItem.targetPath);
				if (transform != null)
				{
					dormProcessReplaceItem.target = transform;
				}
			}
		}
	}

	private void OnSectionEndStoryCharacterCallback()
	{
		foreach (DormProcessCameraActor cameraActor in layout.cameraActors)
		{
			cameraActor?.OnSectionEnd();
		}
		foreach (DormProcessFurnitureActor dormFurnitureActor in layout.dormFurnitureActors)
		{
			dormFurnitureActor?.OnSectionEnd();
		}
		foreach (DormProcessDormCameraActor dormCameraActor in layout.dormCameraActors)
		{
			dormCameraActor?.OnSectionEnd();
		}
		foreach (DormProcessCharacterActor characterActor in layout.characterActors)
		{
			characterActor?.OnSectionEnd();
		}
		foreach (DormProcessEffectActor effectActor in layout.effectActors)
		{
			effectActor?.OnSectionEnd();
		}
		foreach (DormProcessDynaItemActor dynaItemActor in layout.dynaItemActors)
		{
			dynaItemActor?.OnSectionEnd();
		}
		if (layout.dynaPropActors == null)
		{
			return;
		}
		foreach (DormProcessDynaPropActor dynaPropActor in layout.dynaPropActors)
		{
			dynaPropActor?.OnSectionEnd();
		}
	}

	public void SetBlockAutoNext(EDormProcessAutoNextBlockReason reason, bool isBlock)
	{
		if (isBlock)
		{
			m_AutoNextBlockReason |= reason;
			return;
		}
		m_AutoNextBlockReason ^= reason;
		if (AzurWorld.DormProcessMgr.IsAutoPlay() && IsWaitToNextFragment())
		{
			PlayNextDialog();
		}
	}

	public void PlayNextDialog()
	{
		CurrentFragment?.PlayNextDialog();
	}

	public bool IsWaitToNextFragment()
	{
		if (CurrentFragment != null && CurrentFragment.IsFragmentEnd())
		{
			return !isBlockAutoNext;
		}
		return false;
	}

	public void ReleaseBPlus()
	{
	}

	private void CheckControlDirectorFragEnd(float deltaTime)
	{
		if (!Application.isPlaying || controlDirector == null || controlDirector.state != PlayState.Playing)
		{
			return;
		}
		double time = controlDirector.time;
		DormProcessFragment dormProcessFragment = null;
		for (int i = 0; i < fragments.Count; i++)
		{
			if (fragments.get_Item(i).HasTimeline && time >= fragments.get_Item(i).controlStartTime && time <= fragments.get_Item(i).controlEndTime)
			{
				dormProcessFragment = fragments.get_Item(i);
				break;
			}
		}
		if (!(dormProcessFragment == null) && time < dormProcessFragment.controlEndTime && time + (double)(deltaTime * playSpeed) > dormProcessFragment.controlEndTime)
		{
			controlDirector.time = dormProcessFragment.controlEndTime;
			if (dormProcessFragment.director.state == PlayState.Playing)
			{
				dormProcessFragment.director.Stop();
			}
			else
			{
				dormProcessFragment.OnDirectorStopCallback(dormProcessFragment.director);
			}
		}
	}

	private void InitControlTrack()
	{
		if (!Application.isPlaying || controlDirector == null || controlDirector.playableAsset == null)
		{
			return;
		}
		TimelineUtility.CloneAndReBindTimelineAsset(controlDirector);
		TimelineAsset obj = controlDirector.playableAsset as TimelineAsset;
		CinemachineBrain mainCinemachineBrain = DormProcessRuntimeHelper.GetMainCinemachineBrain();
		ControlTrack controlTrack = null;
		bool flag = false;
		bool flag2 = false;
		foreach (TrackAsset rootTrack in obj.GetRootTracks())
		{
			if (rootTrack is ControlTrack controlTrack2)
			{
				controlTrack = controlTrack2;
			}
			else if (rootTrack is GroupTrack && rootTrack.name == "Control Camera Program Track")
			{
				flag2 = true;
				rootTrack.muted = false;
			}
			else if (rootTrack is GroupTrack && rootTrack.name == "Control Camera Track")
			{
				flag = true;
				List<TrackAsset> list = new List<TrackAsset>();
				TimelineUtility.GetAllSubTracks(rootTrack, list);
				foreach (TrackAsset item in list)
				{
					if (item is CinemachineTrack)
					{
						if (mainCinemachineBrain != null)
						{
							controlDirector.SetGenericBinding(item, mainCinemachineBrain);
						}
					}
					else if (item is AnimationTrack)
					{
						item.muted = true;
					}
				}
			}
			else if (rootTrack is GroupTrack && rootTrack.name == "Control 2D Track")
			{
				Transform transform = base.transform.Find("[OtherAssets]");
				if (transform == null)
				{
					continue;
				}
				List<TrackAsset> list2 = new List<TrackAsset>();
				TimelineUtility.GetAllSubTracks(rootTrack, list2);
				foreach (TrackAsset item2 in list2)
				{
					if (!(item2 is AnimationTrack))
					{
						continue;
					}
					string n = ((item2.parent is GroupTrack groupTrack) ? groupTrack.name : item2.name);
					Transform transform2 = transform.Find(n);
					if (transform2 != null)
					{
						RectTransform component = transform2.GetComponent<RectTransform>();
						if (component != null)
						{
							controlDirector.SetGenericBinding(item2, component);
						}
					}
				}
			}
			if ((controlTrack != null) & flag & flag2)
			{
				break;
			}
		}
		if (controlTrack == null)
		{
			return;
		}
		foreach (TimelineClip clip in controlTrack.GetClips())
		{
			if (clip != null && !(clip.asset == null) && clip.asset is ControlPlayableAsset controlPlayableAsset)
			{
				DormProcessFragment dormProcessFragment = controlPlayableAsset.sourceGameObject.Resolve(controlDirector)?.GetComponent<DormProcessFragment>();
				if (!(dormProcessFragment == null))
				{
					dormProcessFragment.SetControlTime(clip.start, clip.end);
				}
			}
		}
	}
}
