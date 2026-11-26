using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Story;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Cinemachine;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story.ResStream;
using Lens.Gameplay.Tools;
using Lens.Gameplay.Tools.TimelineExtensions;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Serialization;
using UnityEngine.Timeline;
using YooAsset;

namespace Lens.Gameplay.Story;

public class StorySection : MonoBehaviour
{
	public const string AUDIO_SPEED_KEY = "RTPC_Narrative_PlaySpeed";

	public const float MAX_PLAY_SPEED = 10f;

	public StoryLayout layout;

	public List<StoryFragment> fragments;

	private StoryFragment m_CurrentFragment;

	private List<PreloadBankHandle> m_preloadBankHandleList = new List<PreloadBankHandle>();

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

	public StoryType StoryType;

	public EStoryAudioMode AudioMode;

	[FormerlySerializedAs("isRefusePlayTransformOffset")]
	public bool isIgnoreCallParamTransformSet;

	public string mark;

	[HideInInspector]
	public bool IsHideAllNpc;

	[HideInInspector]
	public int EndNum;

	public bool IsAsyncLoad;

	public bool isOpenPara;

	public bool isCameraBlend;

	public int cameraBlendTimeMs;

	public AnimationCurve cameraBlendCurve;

	public bool isCameraResetPos;

	public bool isClearOther;

	public bool isSkip;

	public bool IsMuteBgAudio;

	public StoryWeatherControllers storyWeatherControllers = new StoryWeatherControllers();

	public StoryReplaceParam storyReplaceParam = new StoryReplaceParam();

	[NonSerialized]
	public Dictionary<GameObject, StoryReplaceRecord> storyReplacedObjs = new Dictionary<GameObject, StoryReplaceRecord>();

	[NonSerialized]
	public StoryActorFollowTarget[] storyActorFollowTargets;

	[NonSerialized]
	public StoryController controller;

	private EStoryAutoNextBlockReason m_AutoNextBlockReason = EStoryAutoNextBlockReason.None;

	private HashSet<IStoryLifecycle> m_Lifecycles = new HashSet<IStoryLifecycle>();

	private RealWeatherController m_WorldWeather;

	private bool m_IsPaused;

	private bool m_IsPauseAudio;

	private int m_lockGlobalTimeScaleId;

	private bool m_PlayerNodeHidden;

	private List<GameObject> probeList;

	private List<StoryHideItemAreaConfig> m_HideAreas = new List<StoryHideItemAreaConfig>();

	private bool m_IsDestroy;

	private Action<StoryReturnParam> m_LoadCompletedCb;

	private Action<StoryReturnParam> m_BeginCb;

	private Action<StoryReturnParam> m_EndCb;

	public StoryReturnParam StoryReturnParam;

	private GameObject m_BPlusSectionNode;

	[NonSerialized]
	public GameObject m_BPlusTimeline;

	public string BPlusABPath;

	public string BPlusABName;

	public GameObject BPlusParent;

	public const string MainPlayerNameMale = "pre_1_15_199002";

	public const string MainPlayerNameFemale = "pre_1_06_199001";

	private AssetOperation m_BPlusHandle;

	private GameObject m_BPlusAsset;

	private List<StoryAvatar> m_BPlusAvatars;

	private bool m_BPlusIsLoadABInEditor;

	private List<CinemachineVirtualCamera> m_needEnableVirtualCameras = new List<CinemachineVirtualCamera>();

	private AssetOperation m_AudioTimelineAssetHandle;

	private Dictionary<string, List<Tuple<double, TimelineClip>>> m_AudioClipCaches;

	private Dictionary<string, List<StoryAudioSubtitleClipInfo>> m_SubtitleClips;

	[NonSerialized]
	public StoryResController ResStream = new StoryResController();

	private StoryResStreamConfigAsset m_ResCfg;

	private bool m_IsResLoaded;

	private bool m_isAudioBankReady = true;

	private int m_moviePending;

	private bool m_IsInitBodyDone;

	private bool m_IsLayoutReady;

	private bool m_IsBPlusStructureReady;

	private bool m_IsResBuilt;

	private bool m_IsInitFinished;

	private Action m_InitEndCb;

	public StoryFragment CurrentFragment
	{
		get
		{
			return m_CurrentFragment;
		}
		private set
		{
			if (!(m_CurrentFragment == value))
			{
				m_CurrentFragment = value;
				ResStream?.SetCurrentFragment(value);
			}
		}
	}

	public bool hasControlAudioTrack { get; private set; }

	public bool isPresetStory
	{
		get
		{
			return mark == "Preset";
		}
		set
		{
			mark = (value ? "Preset" : "");
		}
	}

	public bool isAutoGenerateStory
	{
		get
		{
			return mark == "AutoGenerate";
		}
		set
		{
			mark = (value ? "AutoGenerate" : "");
		}
	}

	public int playFragCount { get; private set; }

	public Transform playRootTransform { get; private set; }

	public float playSpeed { get; private set; } = 1f;

	public bool isMale { get; private set; }

	public bool isBlockAutoNext => m_AutoNextBlockReason != EStoryAutoNextBlockReason.None;

	public bool IsDestroyed => m_IsDestroy;

	public void Init(bool isMale, Action initEndCb = null)
	{
		this.isMale = isMale;
		m_InitEndCb = initEndCb;
		m_IsInitBodyDone = false;
		m_IsLayoutReady = false;
		m_IsBPlusStructureReady = false;
		m_IsInitFinished = false;
		m_moviePending = 0;
		m_isAudioBankReady = false;
		LoadResStream(m_ResCfg);
		PreloadAllAudioBanks(isMale);
		AzurWorld.StoryMgr.controller?.SetStoryState(EStoryState.InitSectionStart);
		Canvas canvas = transform.Find("[OtherAssets]/[UICanvas]")?.GetComponent<Canvas>();
		if (canvas != null)
		{
			canvas.enabled = false;
		}
		InitSectionPos();
		InitControlTrack();
		InitAudioTrack();
		storyReplacedObjs.Clear();
		storyActorFollowTargets = GetComponentsInChildren<StoryActorFollowTarget>(includeInactive: true);
		GetWorldWeather();
		if (layout != null)
		{
			layout.OnAllCharacterActorLoaded += OnLayoutAllCharacterLoaded;
			layout.Init();
		}
		if (StoryType == StoryType.TimelineStory)
		{
			InitBPlus(OnBPlusStructureReady);
		}
		else
		{
			SetSectionPlayRootTransform(transform);
			InitStoryReplaceParam();
			OnBPlusStructureReady();
		}
		if (fragments != null)
		{
			foreach (StoryFragment fragment in fragments)
			{
				fragment.Init(this, isMale);
			}
		}
		if (!IsAsyncLoad)
		{
			ReleaseAudioTimelineAsset();
		}
		if (Application.isPlaying)
		{
			RuntimeStoryPreBegin();
			PrewarmAllHeadMovies();
		}
		m_IsInitBodyDone = true;
		TryEnterResBuild();
	}

	private void InitSectionPos()
	{
		transform.position = RootPos;
	}

	public void RegisterLifecycle(IStoryLifecycle lifecycle)
	{
		m_Lifecycles.Add(lifecycle);
	}

	private void SetSectionPlayRootTransform(Transform transform)
	{
		if (!transform)
		{
			StoryLog.LogError("设置剧情播放位置失败！输入的位置节点为空");
			return;
		}
		playRootTransform = transform;
		StoryCallPlayParam storyCallPlayParam = AzurWorld.StoryMgr.controller?.playParam?.param;
		if (storyCallPlayParam != null && storyCallPlayParam.coordinateType == StoryCallPlayParam.EPlayCoordinateType.AtParamTransform && !isIgnoreCallParamTransformSet)
		{
			transform.position = storyCallPlayParam.playPosition;
			transform.rotation = storyCallPlayParam.playRotation;
		}
	}

	public RealWeatherController GetWorldWeather()
	{
		if (m_WorldWeather == null)
		{
			m_WorldWeather = RealWeather.getCurrentWeatherController();
		}
		return m_WorldWeather;
	}

	public void Play()
	{
		OnPlayBPlus();
		OnBeginCB();
		if (m_IsDestroy)
		{
			StoryLog.LogWarning("[StorySection.Play] " + name + " 在 OnBeginCB 中被销毁，中止播放");
			return;
		}
		PlayWithIndex(0);
		RefreshPlaySpeed();
	}

	private void Update()
	{
		StoryLodChangeQueue.Update();
		float deltaTime = Time.deltaTime;
		ResStream?.Update(deltaTime);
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
		foreach (StoryFragment fragment in fragments)
		{
			fragment.RemoveDirectorCallBack(OnFragmentStopCb);
			fragment.Stop();
		}
		foreach (CameraActor cameraActor in layout.cameraActors)
		{
			if (cameraActor.VirtualCamera != null)
			{
				cameraActor.VirtualCamera.enabled = false;
			}
		}
	}

	public void SetPlaySpeed(float speed, bool needSetAudio = true)
	{
		if (speed < 0f || speed >= 10f || Mathf.Approximately(speed, playSpeed))
		{
			return;
		}
		playSpeed = speed;
		CurrentFragment?.RefreshPlaySpeed();
		RefreshControlTrackSpeed();
		foreach (CharacterActor characterActor in layout.characterActors)
		{
			characterActor.control?.SetSpeed(speed);
			characterActor.BlinkEye?.SetBlinkSpeed(speed);
		}
		if (needSetAudio)
		{
			SetAudioSpeed(speed);
		}
		StoryManager.GetPageStory()?.SetPlaySpeed(speed);
	}

	public void SetAudioSpeed(float speed)
	{
		AudioManager.SetRTPCValue("RTPC_Narrative_PlaySpeed", speed, 0uL);
	}

	public void ApplyTimeScaleOverride(float speed)
	{
		if (speed < 0f || speed >= 10f || Mathf.Approximately(speed, playSpeed))
		{
			return;
		}
		playSpeed = speed;
		CurrentFragment?.RefreshPlaySpeed();
		RefreshControlTrackSpeed();
		foreach (CharacterActor characterActor in layout.characterActors)
		{
			characterActor.control?.SetSpeed(speed);
			characterActor.BlinkEye?.SetBlinkSpeed(speed);
		}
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
		int num = fragments.FindIndex((StoryFragment a) => a.id == fragmentID);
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
		if (m_IsDestroy)
		{
			StoryLog.LogWarning($"[StorySection.PlayWithIndex] {name} 已销毁，丢弃 index={index} isEnd={isEnd}");
			return;
		}
		if (isEnd)
		{
			AzurWorld.StoryMgr.controller.OnSectionEnd();
			return;
		}
		if (index < 0 || index >= fragments.Count)
		{
			StoryLog.LogError($"{name} 没有该索引片段:{index}");
			return;
		}
		ResStream?.PrewarmFragment(GetFragmentByIdx(index));
		EFragmentBgAudio eFragmentBgAudio = EFragmentBgAudio.None;
		StoryFragment.EStoryLodLv eStoryLodLv = StoryFragment.EStoryLodLv.Null;
		if (CurrentFragment != null)
		{
			eFragmentBgAudio = CurrentFragment.muteBg;
			eStoryLodLv = CurrentFragment.charaLodLv;
			CurrentFragment.RemoveDirectorCallBack(OnFragmentStopCb);
			CurrentFragment.Stop();
		}
		CurrentFragment = GetFragmentByIdx(index);
		if (eStoryLodLv != StoryFragment.EStoryLodLv.Unlock && CurrentFragment.charaLodLv == StoryFragment.EStoryLodLv.Unlock)
		{
			ResetCharacterActorsLod();
		}
		ApplyFragmentLodToAllCharacters();
		SetStory2DObj();
		if (!CurrentFragment.gameObject.activeSelf)
		{
			CurrentFragment.gameObject.SetActive(value: true);
		}
		CurrentFragment.SetDirectorCallBack(OnFragmentStopCb);
		CurrentFragment.Play();
		if (CurrentFragment != null && eFragmentBgAudio != CurrentFragment.muteBg)
		{
			bool muteBg = CurrentFragment.muteBg == EFragmentBgAudio.MuteBg;
			AzurWorld.StoryMgr.controller?.audioState?.SetMuteBg(muteBg);
		}
		playFragCount++;
	}

	private void RefreshPlaySpeed()
	{
		float currentStoryPlaySpeed = AzurWorld.StoryMgr.GetCurrentStoryPlaySpeed();
		if (!Mathf.Approximately(currentStoryPlaySpeed, 1f))
		{
			SetPlaySpeed(currentStoryPlaySpeed);
		}
	}

	private void ResetPlaySpeed()
	{
		SetPlaySpeed(1f);
	}

	private StoryFragment GetFragmentByIdx(int idx)
	{
		if (idx >= fragments.Count || idx < 0)
		{
			return null;
		}
		return fragments.get_Item(idx);
	}

	private StoryFragment GetFragmentByID(int id)
	{
		if (id != -1)
		{
			return fragments.SingleOrDefault((StoryFragment a) => a.id == id);
		}
		return null;
	}

	public bool IsLastFragment()
	{
		if (CurrentFragment == null)
		{
			return false;
		}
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
	}

	public void ReleaseStoryVolume()
	{
		VolumeProfileManager.RemoveAll(EPriorityType.Story);
	}

	private void SetStory2DObj()
	{
		if (CurrentFragment.movieObj != null)
		{
			if (CurrentFragment.movieBGType == StoryFragment.EMovieBGColor.EBlack)
			{
				CurrentFragment.movieObj.GetComponent<StoryMovieController>().bg.color = Color.black;
			}
			if (CurrentFragment.movieBGType == StoryFragment.EMovieBGColor.EWhite)
			{
				CurrentFragment.movieObj.GetComponent<StoryMovieController>().bg.color = Color.white;
			}
			StoryManager.StorySetMovieObjParent(CurrentFragment.movieObj.transform);
		}
	}

	private void RuntimeStoryPreBegin()
	{
		if (StoryType == StoryType.NormalStory || StoryType == StoryType.TimelineStory)
		{
			isCameraResetPos = true;
			if (EntityManager.ControllingEntity != null && isClearOther)
			{
				m_lockGlobalTimeScaleId = TimeScaleManager.SetGlobalTimeScaleForever(0f, TimeScalePriority.StoryPause, ECampTypeFilter.ALL, EEntityTypeFilter.Hero);
			}
			if (layout.PreloadPostionsList != null && layout.PreloadPostionsList.Count != 0)
			{
				StoryCommonAsset storyCommonAsset = AzurWorld.StoryMgr.controller?.dataConfig?.GetConfig<StoryCommonAsset>();
				int num = 0;
				if (storyCommonAsset != null)
				{
					num = (AppConfigManager.IsMobilePlatform ? storyCommonAsset.MobilePreloadRange : storyCommonAsset.PreloadRange);
				}
				if (num <= 0)
				{
					num = 1;
				}
				AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().ExtendLoadingRange(multiPositionsMode: true, num, layout.PreloadPostionsList);
			}
		}
		else
		{
			isCameraResetPos = false;
		}
		AzurWorld.StoryMgr.controller?.visibility?.SetSection(this);
		if (!isOpenPara)
		{
			UnityEngine.Rendering.Azur.Flare.AddForceClose(UnityEngine.Rendering.Azur.Flare.EForceCloseReason.Story);
		}
		CollectHideAreas();
		SetColliderProbe(enable: true);
		AudioManager.Play("Stop_Narrative_All", null, null, loadAsync: false);
	}

	public void RuntimeStoryEnd(bool forceDispose = false)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (m_lockGlobalTimeScaleId != 0)
		{
			TimeScaleManager.RemoveGlobalTimeScale(m_lockGlobalTimeScaleId);
			m_lockGlobalTimeScaleId = 0;
		}
		if (!isOpenPara)
		{
			UnityEngine.Rendering.Azur.Flare.RemoveForceClose(UnityEngine.Rendering.Azur.Flare.EForceCloseReason.Story);
		}
		ResetPlaySpeed();
		storyWeatherControllers.ResetWeatherControl();
		AzurWorld.StoryMgr.ClearPlayedFrag();
		if (controlDirector != null)
		{
			controlDirector.Stop();
		}
		if (CurrentFragment != null)
		{
			EndNum = CurrentFragment.EndingNum;
			if (CurrentFragment.optionalEndNum > 0)
			{
				EndNum = CurrentFragment.optionalEndNum;
			}
			CurrentFragment = null;
		}
		if (forceDispose)
		{
			RevertStoryVisibility(forceDispose: true);
			return;
		}
		if (StoryType == StoryType.NormalStory || StoryType == StoryType.TimelineStory)
		{
			StoryRuntimeHelper.SwitchMainControllerToIdle();
			if (layout.PreloadPostionsList != null && layout.PreloadPostionsList.Count != 0)
			{
				AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().ExtendLoadingRange(multiPositionsMode: false, 1);
			}
		}
		RevertStoryVisibility(forceDispose: false);
		ReleaseStoryVolume();
		SetStoryCharacters();
		ResetCharacterActorsLod();
		StoryRuntimeHelper.RevertReplaceWorldObj();
		SetInStoryActorPos();
		SetColliderProbe(enable: false);
		OnSectionEndStoryCharacterCallback();
		foreach (IStoryLifecycle lifecycle in m_Lifecycles)
		{
			lifecycle?.OnStoryEnd();
		}
		OnEndCB();
	}

	private void SetStoryCharacters()
	{
		foreach (StoryReturnCharacterInfo characterInfo in GetEndParam().CharacterInfos)
		{
			characterInfo.SetStoryCharacter();
		}
	}

	private void SetInStoryActorPos()
	{
		bool flag = false;
		StoryCallPlayParam storyCallPlayParam = AzurWorld.StoryMgr.controller?.playParam?.param;
		if (storyCallPlayParam != null && storyCallPlayParam.isMultipleSetHeroPosition)
		{
			flag = true;
		}
		foreach (StoryReturnCharacterInfo characterInfo in StoryReturnParam.CharacterInfos)
		{
			EEntityType type;
			if (characterInfo.CharacterType == StoryCharacterType.kMonster)
			{
				type = EEntityType.Monster;
			}
			else if (characterInfo.CharacterType == StoryCharacterType.kHero && !flag)
			{
				type = EEntityType.Hero;
			}
			else
			{
				if (characterInfo.CharacterType != StoryCharacterType.kPet)
				{
					continue;
				}
				type = EEntityType.Pet;
			}
			SupStoryActionManager.SetBattleAliveEntityPos(type, characterInfo);
			characterInfo.ClearStoryCharacter();
		}
	}

	private void SetColliderProbe(bool enable)
	{
		if (enable)
		{
			foreach (StoryReturnCharacterInfo characterInfo in StoryReturnParam.CharacterInfos)
			{
				if (probeList == null)
				{
					probeList = new List<GameObject>();
				}
				GameObject gameObject = new GameObject("Story Collider Probe");
				Transform transform = ((playRootTransform != null) ? playRootTransform : base.transform);
				gameObject.transform.SetParent(transform);
				gameObject.transform.position = transform.localToWorldMatrix.MultiplyPoint(characterInfo.Pos);
				gameObject.AddComponent<ColliderProbe>();
				probeList.Add(gameObject);
			}
			return;
		}
		if (probeList != null)
		{
			for (int i = 0; i < probeList.Count; i++)
			{
				UnityEngine.Object.Destroy(probeList.get_Item(i));
			}
			probeList.Clear();
			probeList = null;
		}
	}

	private void CollectHideAreas()
	{
		m_HideAreas.Clear();
		Transform transform = base.transform.Find("[OtherAssets]");
		if (!(transform == null))
		{
			Transform transform2 = transform.Find("[HideItemAreas]");
			if (!(transform2 == null))
			{
				StoryHideItemAreaConfig[] componentsInChildren = transform2.GetComponentsInChildren<StoryHideItemAreaConfig>();
				m_HideAreas.AddRange(componentsInChildren);
			}
		}
	}

	public bool IsInHideArea(Vector3 point)
	{
		foreach (StoryHideItemAreaConfig hideArea in m_HideAreas)
		{
			if (hideArea.IsInHideArea(point))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsFragmentLodOverridingTimeline()
	{
		StoryFragment storyFragment = AzurWorld.StoryMgr?.Section?.CurrentFragment;
		if (storyFragment == null || storyFragment.charaLodLv == StoryFragment.EStoryLodLv.Null)
		{
			return false;
		}
		return storyFragment.charaLodLv != StoryFragment.EStoryLodLv.Null;
	}

	private void ApplyFragmentLodToAllCharacters()
	{
		if (CurrentFragment == null)
		{
			return;
		}
		StoryFragment.EStoryLodLv charaLodLv = CurrentFragment.charaLodLv;
		if (charaLodLv == StoryFragment.EStoryLodLv.Null || charaLodLv == StoryFragment.EStoryLodLv.Unlock)
		{
			return;
		}
		foreach (CharacterActor characterActor in layout.characterActors)
		{
			if (!(characterActor == null) && characterActor.avatar != null && !(characterActor.avatar.biologyAvatar == null))
			{
				PartAsset.LodLv lodLv = StoryLod2PartAssetLod(charaLodLv);
				characterActor.ChangeBiologyAvatarLod(lodLv, lockLod: true);
			}
		}
	}

	private PartAsset.LodLv StoryLod2PartAssetLod(StoryFragment.EStoryLodLv storyLodLv)
	{
		return storyLodLv switch
		{
			StoryFragment.EStoryLodLv.Unlock => PartAsset.LodLv.None, 
			StoryFragment.EStoryLodLv.LockExtra => PartAsset.LodLv.extra, 
			StoryFragment.EStoryLodLv.LockLod0 => PartAsset.LodLv.lod0, 
			StoryFragment.EStoryLodLv.LockLod1 => PartAsset.LodLv.lod1, 
			StoryFragment.EStoryLodLv.LockLod2 => PartAsset.LodLv.lod2, 
			_ => PartAsset.LodLv.extra, 
		};
	}

	private void ResetCharacterActorsLod()
	{
		foreach (CharacterActor characterActor in layout.characterActors)
		{
			if (!(characterActor == null) && characterActor.avatar != null && !(characterActor.avatar.biologyAvatar == null))
			{
				_ = characterActor.avatar;
				PartAsset.LodLv characterDefaultLodLv = GetCharacterDefaultLodLv(characterActor);
				characterActor.ChangeBiologyAvatarLod(characterDefaultLodLv);
			}
		}
	}

	private static PartAsset.LodLv GetCharacterDefaultLodLv(CharacterActor characterActor)
	{
		if (characterActor != null && characterActor.avatarData.lodLevel != PartAsset.LodLv.None)
		{
			return characterActor.avatarData.lodLevel;
		}
		return PartAsset.LodLv.extra;
	}

	public StoryMovieController FindMovieController()
	{
		StoryMovieController[] componentsInChildren = GetComponentsInChildren<StoryMovieController>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null && componentsInChildren[i].movieCtrl != null)
			{
				return componentsInChildren[i];
			}
		}
		return null;
	}

	public void Destroy()
	{
		if (m_IsDestroy)
		{
			return;
		}
		m_IsDestroy = true;
		for (int i = 0; i < m_preloadBankHandleList.Count; i++)
		{
			AudioManager.PreUnloadBanks(m_preloadBankHandleList.get_Item(i));
		}
		m_preloadBankHandleList.Clear();
		StoryLodChangeQueue.Clear();
		if (fragments != null)
		{
			foreach (StoryFragment fragment in fragments)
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
		AzurWorld.StoryMgr?.controller?.visibility?.ClearHideSceneLevelNames();
		ReleaseStoryVolume();
		ReleaseBPlus();
		ReleaseAudioTimelineAsset(clearCaches: true);
		ResStream?.UnloadAll();
		m_Lifecycles.Clear();
		CurrentFragment = null;
		m_LoadCompletedCb = null;
		m_BeginCb = null;
		m_EndCb = null;
		m_WorldWeather = null;
		m_IsPaused = false;
		m_IsPauseAudio = false;
	}

	private void OnDestroy()
	{
		Destroy();
	}

	public StoryReturnParam GetLoadCompletedParam()
	{
		return StoryReturnParam;
	}

	public StoryReturnParam GetBeginParam()
	{
		return StoryReturnParam;
	}

	public StoryReturnParam GetEndParam()
	{
		StoryReturnParam.EndTag = EndNum;
		StoryReturnParam.CameraBlendTag = (isCameraBlend ? 1 : 0);
		StoryReturnParam.CameraBlendTimeMs = cameraBlendTimeMs;
		StoryReturnParam.CameraBlendCurve = cameraBlendCurve;
		StoryReturnParam.CameraResetTag = (isCameraResetPos ? 1 : 0);
		StoryReturnParam.SkipTag = (isSkip ? 1 : 0);
		return StoryReturnParam;
	}

	public void SetLoadCompletedCb(Action<StoryReturnParam> cb)
	{
		m_LoadCompletedCb = cb;
	}

	public void SetBeginCb(Action<StoryReturnParam> cb)
	{
		m_BeginCb = cb;
	}

	public void SetEndCb(Action<StoryReturnParam> cb)
	{
		m_EndCb = cb;
	}

	public void OnLoadCompletedCB()
	{
		StoryReturnParam loadCompletedParam = GetLoadCompletedParam();
		m_LoadCompletedCb?.Invoke(loadCompletedParam);
	}

	public void OnBeginCB()
	{
		StoryReturnParam beginParam = GetBeginParam();
		m_BeginCb?.Invoke(beginParam);
	}

	public void OnEndCB()
	{
		StoryReturnParam endParam = GetEndParam();
		m_EndCb?.Invoke(endParam);
	}

	public bool SkipToNextSkipBreak()
	{
		if (CurrentFragment == null)
		{
			return false;
		}
		if (StoryType == StoryType.TimelineStory)
		{
			if ((bool)CurrentFragment.timelineAsset && (bool)CurrentFragment.timelineAsset.markerTrack)
			{
				bool flag = false;
				double num = 0.0;
				double time = CurrentFragment.director.time;
				MarkerTrack markerTrack = CurrentFragment.timelineAsset.markerTrack;
				int markerCount = markerTrack.GetMarkerCount();
				for (int i = 0; i < markerCount; i++)
				{
					IMarker marker = markerTrack.GetMarker(i);
					if (marker is StoryCustomMarker { markerType: StoryCustomMarker.MarkerType.SkipBreak } && marker.time > time)
					{
						if (!flag)
						{
							flag = true;
							num = marker.time;
						}
						else if (marker.time < num)
						{
							num = marker.time;
						}
					}
				}
				if (flag)
				{
					CurrentFragment.director.time = num;
					return true;
				}
			}
		}
		else
		{
			bool flag2 = false;
			for (int j = 0; j < fragments.Count; j++)
			{
				if (!flag2)
				{
					if (fragments.get_Item(j) == CurrentFragment)
					{
						flag2 = true;
					}
				}
				else if (fragments.get_Item(j).config_IsSkipBreak)
				{
					PlayWithIndex(j);
					return true;
				}
			}
		}
		return false;
	}

	private void InitStoryReplaceParam()
	{
		for (int i = 0; i < storyReplaceParam.replaceItems.Count; i++)
		{
			StoryReplaceItem storyReplaceItem = storyReplaceParam.replaceItems.get_Item(i);
			if (!string.IsNullOrEmpty(storyReplaceItem.targetPath) && storyReplaceItem.target == null)
			{
				Transform transform = base.transform.Find(storyReplaceItem.targetPath);
				if (transform != null)
				{
					storyReplaceItem.target = transform;
				}
			}
		}
	}

	private void OnSectionEndStoryCharacterCallback()
	{
		foreach (CameraActor cameraActor in layout.cameraActors)
		{
			cameraActor?.OnSectionEnd();
		}
		foreach (CharacterActor characterActor in layout.characterActors)
		{
			characterActor?.OnSectionEnd();
		}
		foreach (EffectActor effectActor in layout.effectActors)
		{
			effectActor?.OnSectionEnd();
		}
		foreach (DummyActor dummyActor in layout.dummyActors)
		{
			dummyActor?.OnSectionEnd();
		}
	}

	public void SetBlockAutoNext(EStoryAutoNextBlockReason reason, bool isBlock)
	{
		if (isBlock)
		{
			m_AutoNextBlockReason |= reason;
			return;
		}
		m_AutoNextBlockReason ^= reason;
		if (AzurWorld.StoryMgr.IsAutoPlay() && IsWaitToNextFragment())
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
		if (CurrentFragment != null && CurrentFragment.IsReadyToAutoSkip())
		{
			return !isBlockAutoNext;
		}
		return false;
	}

	public void PauseOnReview(bool isPause, bool needPauseAudio = true)
	{
		if (m_IsPaused == isPause)
		{
			if ((isPause && !m_IsPauseAudio) & needPauseAudio)
			{
				AudioManager.Play("Global_Pause_Narrative");
				SetAudioSpeed(0f);
				m_IsPauseAudio = true;
			}
			return;
		}
		if (isPause)
		{
			if (needPauseAudio)
			{
				AudioManager.Play("Global_Pause_Narrative");
			}
			SetPlaySpeed(0f, needPauseAudio);
			StoryManager.GetPageStory()?.SetUIPause(isPause: true);
			CurrentFragment?.SetPause(isPause: true);
		}
		else
		{
			if (m_IsPauseAudio)
			{
				AudioManager.Play("Global_Resume_Narrative");
			}
			SetPlaySpeed(AzurWorld.StoryMgr.GetCurrentStoryPlaySpeed(), m_IsPauseAudio);
			StoryManager.GetPageStory()?.SetUIPause(isPause: false);
			CurrentFragment?.SetPause(isPause: false);
		}
		foreach (CharacterActor characterActor in layout.characterActors)
		{
			characterActor.BlinkEye?.SetPause(isPause);
		}
		m_IsPaused = isPause;
		m_IsPauseAudio = isPause & needPauseAudio;
	}

	private void OnApplicationPause(bool isPause)
	{
		if (!UIManager.IsPageShowed("pageStoryReview"))
		{
			PauseOnReview(isPause, needPauseAudio: false);
		}
	}

	public void PreloadBPlusPrefab(Action<StorySection, bool> callback)
	{
		string address = "Config/StoryTimelineConfig/" + BPlusABName + ".prefab";
		m_BPlusAsset = null;
		if (Define.projectType != EProjectType.Bundle)
		{
			return;
		}
		m_BPlusHandle = AssetManager.Instance.LoadAssetAsync<GameObject>(address, EAssetOperationModule.Story, (AssetOperation handle) =>
		{
			if (!handle.Success)
			{
				StoryLog.LogError("剧情加载失败, A类剧情Timeline加载失败");
				callback?.Invoke(this, arg2: false);
			}
			else
			{
				m_BPlusAsset = handle.GetAsset<GameObject>();
				callback?.Invoke(this, arg2: true);
			}
		}, LoadPriority.Extra);
	}

	public GroupTrack FindBPlusAudioGroupTrack(string groupName = "Audio Group")
	{
		if (m_BPlusAsset == null)
		{
			PreloadBPlusPrefab(null);
		}
		PlayableDirector playableDirector = m_BPlusAsset?.transform.Find("[sequence]")?.GetComponent<PlayableDirector>();
		if (playableDirector != null)
		{
			TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
			if (timelineAsset != null)
			{
				foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
				{
					if (rootTrack is GroupTrack groupTrack && groupTrack.name == groupName)
					{
						return groupTrack;
					}
				}
			}
		}
		return null;
	}

	private StoryFragment FindBPlusFrag()
	{
		if (fragments != null)
		{
			foreach (StoryFragment fragment in fragments)
			{
				if (!(fragment == null) && !(fragment.timelineAsset == null) && fragment.timelineAsset.outputTrackCount > 0)
				{
					return fragment;
				}
			}
		}
		return null;
	}

	private void InitBPlus(Action callback)
	{
		if (m_BPlusAsset == null)
		{
			PreloadBPlusPrefab(null);
		}
		if (m_BPlusAsset == null)
		{
			MJLog.LogError("A类Timeline的Prefab尚未加载", ELogModule.Story);
			return;
		}
		bool isRunEnd = false;
		bool allCharacterActorIsReady = false;
		BPlusParent = base.transform.Find("[Timeline]/timeline_1")?.gameObject;
		if (BPlusParent == null)
		{
			Transform transform = base.transform.Find("[Timeline]");
			if (transform == null)
			{
				transform = new GameObject("[Timeline]").transform;
				transform.SetParent(base.transform);
				transform.ResetLocalCoords();
			}
			BPlusParent = new GameObject("timeline_1");
			BPlusParent.transform.SetParent(transform, worldPositionStays: false);
			BPlusParent.transform.ResetLocalCoords();
		}
		if (m_BPlusTimeline == null)
		{
			m_BPlusTimeline = UnityEngine.Object.Instantiate(m_BPlusAsset, BPlusParent.transform, worldPositionStays: false);
		}
		m_BPlusSectionNode = m_BPlusTimeline.transform.Find("[sequence]").gameObject;
		m_BPlusTimeline.name = m_BPlusTimeline.name.Replace("(Clone)", "");
		SetSectionPlayRootTransform(m_BPlusTimeline.transform);
		StoryFragment storyFragment = FindBPlusFrag();
		if (storyFragment != null)
		{
			TrackAsset trackAsset = null;
			foreach (TrackAsset outputTrack in storyFragment.timelineAsset.GetOutputTracks())
			{
				if (outputTrack is ControlTrack)
				{
					trackAsset = outputTrack;
					break;
				}
			}
			TimelineClip timelineClip = null;
			using (IEnumerator<TimelineClip> enumerator2 = trackAsset.GetClips().GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					timelineClip = enumerator2.Current;
				}
			}
			ControlPlayableAsset controlPlayableAsset = timelineClip.asset as ControlPlayableAsset;
			if (controlPlayableAsset != null)
			{
				PropertyName exposedName = controlPlayableAsset.sourceGameObject.exposedName;
				storyFragment.director.SetReferenceValue(exposedName, m_BPlusSectionNode);
			}
			if (Application.isPlaying)
			{
				StoryRuntimeHelper.CloneTimelineAssetAndInitTracks(storyFragment.director, isMale);
				StoryRuntimeHelper.CloneAudioClipsToFragment(storyFragment, GetAudioTimelineClips(storyFragment.name), isMale, hasControlAudioTrack);
				double duration = storyFragment.director.playableAsset.duration;
				StoryRuntimeHelper.AdjustTimelineLength(storyFragment, controlDirector, duration);
				StoryRuntimeHelper.AddAudioSubtitleClip(storyFragment, GetAudioSubtitleClips(storyFragment.name));
				storyFragment.timelineAsset = storyFragment.director.playableAsset as TimelineAsset;
			}
		}
		InitStoryReplaceParam();
		StoryExporterData component = m_BPlusTimeline.GetComponent<StoryExporterData>();
		BiologyAvatar[] componentsInChildren = m_BPlusTimeline.GetComponentsInChildren<BiologyAvatar>(includeInactive: true);
		if (m_BPlusAvatars == null)
		{
			m_BPlusAvatars = new List<StoryAvatar>();
		}
		if (componentsInChildren.Length != 0)
		{
			BiologyAvatar[] array = componentsInChildren;
			foreach (BiologyAvatar biology in array)
			{
				StoryAvatar storyAvatar = new StoryAvatar();
				m_BPlusAvatars.Add(storyAvatar);
				storyAvatar.Init(biology, null);
				storyAvatar.CheckLoaded(CheckAllBiologyAvatarLoaded);
			}
		}
		else
		{
			allCharacterActorIsReady = true;
		}
		if (Application.isPlaying)
		{
			PlayableDirector[] componentsInChildren2 = m_BPlusSectionNode.GetComponentsInChildren<PlayableDirector>(includeInactive: true);
			component.colorAdjusts = ((component == null || !component.colorAdjustsIsSet) ? m_BPlusTimeline.GetComponentsInChildren<CharacterColorAdjust>(includeInactive: true) : component.colorAdjusts);
			component.effectMaterials = ((component == null || !component.effectMaterialsIsSet) ? m_BPlusTimeline.GetComponentsInChildren<EffectMaterialHelper>(includeInactive: true) : component.effectMaterials);
			component.immuneBuffs = ((component == null || !component.immuneBuffsIsSet) ? m_BPlusTimeline.GetComponentsInChildren<ImmuneBuffHelper>(includeInactive: true) : component.immuneBuffs);
			component.characterBiologyDataBlends = ((component == null || !component.assistBasesIsSet) ? m_BPlusTimeline.GetComponentsInChildren<CharacterBiologyDataBlend>(includeInactive: true) : component.characterBiologyDataBlends);
			component.virtualCameras = ((component == null || !component.virtualCamerasIsSet) ? m_BPlusTimeline.GetComponentsInChildren<CinemachineVirtualCamera>(includeInactive: true) : component.virtualCameras);
			m_needEnableVirtualCameras.Clear();
			CinemachineVirtualCamera[] virtualCameras = component.virtualCameras;
			foreach (CinemachineVirtualCamera cinemachineVirtualCamera in virtualCameras)
			{
				if (cinemachineVirtualCamera != null && cinemachineVirtualCamera.enabled)
				{
					m_needEnableVirtualCameras.Add(cinemachineVirtualCamera);
					cinemachineVirtualCamera.enabled = false;
				}
			}
			CinemachineBrain mainCinemachineBrain = StoryRuntimeHelper.GetMainCinemachineBrain();
			PlayableDirector[] array2 = componentsInChildren2;
			foreach (PlayableDirector playableDirector in array2)
			{
				TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
				if (timelineAsset == null)
				{
					continue;
				}
				foreach (TrackAsset outputTrack2 in timelineAsset.GetOutputTracks())
				{
					if (mainCinemachineBrain != null && outputTrack2 is CinemachineTrack)
					{
						playableDirector.SetGenericBinding(outputTrack2, mainCinemachineBrain);
					}
					StoryRuntimeHelper.AutoMuteMaleFemaleTrack(outputTrack2, isMale);
					if (outputTrack2 is AkTimelineEventTrack && !outputTrack2.muted)
					{
						outputTrack2.muted = true;
					}
				}
				StoryRuntimeHelper.AutoMutePlatformGroups(timelineAsset);
			}
		}
		isRunEnd = true;
		CheckInitIsReady();
		void CheckAllBiologyAvatarLoaded()
		{
			if (!allCharacterActorIsReady)
			{
				bool flag = true;
				if (m_BPlusAvatars != null)
				{
					foreach (StoryAvatar bPlusAvatar in m_BPlusAvatars)
					{
						if (bPlusAvatar.isLoading)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					allCharacterActorIsReady = true;
					CheckInitIsReady();
				}
			}
		}
		void CheckInitIsReady()
		{
			if (isRunEnd & allCharacterActorIsReady)
			{
				callback?.Invoke();
			}
		}
	}

	private void InitBPlusBindings()
	{
		if (!Application.isPlaying || m_BPlusSectionNode == null)
		{
			return;
		}
		StoryExporterData component = m_BPlusTimeline.GetComponent<StoryExporterData>();
		PlayableDirector[] componentsInChildren = m_BPlusSectionNode.GetComponentsInChildren<PlayableDirector>(includeInactive: true);
		var (gameObject, dynamicGO) = InitTimelineStoryCharacter();
		if (gameObject != null)
		{
			StoryRuntimeHelper.ProcessesAfterReplaceStoryActor(component, dynamicGO);
		}
		bool flag = storyReplaceParam != null && storyReplaceParam.replaceItems.Count > 0;
		PlayableDirector[] array = componentsInChildren;
		foreach (PlayableDirector playableDirector in array)
		{
			TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
			if (timelineAsset == null)
			{
				continue;
			}
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				UnityEngine.Object genericBinding = playableDirector.GetGenericBinding(outputTrack);
				bool flag2 = genericBinding != null && (genericBinding.name.Equals("pre_1_15_199002") || genericBinding.name.Equals("pre_1_06_199001"));
				if (genericBinding != null)
				{
					if ((gameObject != null) & flag2)
					{
						if (genericBinding is Animator)
						{
							playableDirector.SetGenericBinding(outputTrack, AzurWorld.StoryMgr.controller.mainPlayerGo?.GetComponentInChildren<Animator>());
							if (Application.isPlaying)
							{
								StoryRuntimeHelper.InitMainPlayerAnimationTrack(outputTrack, playableDirector, isMale);
							}
						}
						else if (genericBinding is GameObject)
						{
							playableDirector.SetGenericBinding(outputTrack, AzurWorld.StoryMgr.controller.mainPlayerGo);
						}
						else if (genericBinding is BiologyAvatar)
						{
							playableDirector.SetGenericBinding(outputTrack, AzurWorld.StoryMgr.controller.mainPlayerGo?.GetComponentInChildren<BiologyAvatar>());
						}
					}
					if (flag)
					{
						StoryRuntimeHelper.CheckReplaceParam(playableDirector, outputTrack, genericBinding);
					}
				}
				else
				{
					WarnBPlusTrackBindingMissing(outputTrack);
				}
				if (flag2 || !(outputTrack is StoryMouthAvatarTrack storyMouthAvatarTrack))
				{
					continue;
				}
				foreach (TimelineClip clip in storyMouthAvatarTrack.GetClips())
				{
					if (clip?.asset is StoryMouthAvatarClip clipAsset)
					{
						StoryRuntimeHelper.LoadAndApplyLocalizedMouthAvatarClip(clipAsset);
					}
				}
			}
		}
		foreach (StoryReplaceItem replaceItem in storyReplaceParam.replaceItems)
		{
			if (replaceItem.replaceType != StoryReplaceType.AliveEntity || replaceItem.entityFinder == null)
			{
				continue;
			}
			EntityHandle replaceTargetEntity = replaceItem.entityFinder.GetReplaceTargetEntity();
			if (replaceTargetEntity != null)
			{
				BiologyAvatar biologyAvatar = replaceTargetEntity.GetEntity<AliveEntity>().model.Get<BiologyAvatar>();
				if (!(biologyAvatar == null))
				{
					GameObject dynamicGO2 = biologyAvatar.gameObject;
					StoryRuntimeHelper.ProcessesAfterReplaceStoryActor(component, dynamicGO2);
				}
			}
		}
		InitMainPlayerAnimationTracks();
	}

	private void WarnBPlusTrackBindingMissing(TrackAsset track)
	{
		if (ResStream != null && !(track == null))
		{
			long num = ResStream.ResolveTrackTargetUid(track);
			if (num != 0L && ResStream.IsUnitMounted(num))
			{
				MJLog.LogError("[StoryProject][f{0}]:【剧情初始化】BPlus 轨道绑定未接回 track={1}", Time.frameCount, track.name, ELogModule.Story);
			}
		}
	}

	private void OnPlayBPlus()
	{
		if (Application.isPlaying)
		{
			foreach (CinemachineVirtualCamera needEnableVirtualCamera in m_needEnableVirtualCameras)
			{
				needEnableVirtualCamera.enabled = true;
			}
		}
		m_needEnableVirtualCameras.Clear();
	}

	private (GameObject, GameObject) InitTimelineStoryCharacter()
	{
		if (!Application.isPlaying)
		{
			return (null, null);
		}
		if (ResStream != null && ResStream.IsMainPlayerTakenOver())
		{
			return (null, null);
		}
		Transform transform = null;
		if (!AzurWorld.StoryMgr.IsMale)
		{
			transform = m_BPlusTimeline.transform.FindChildRecursive("pre_1_06_199001");
			if (transform == null)
			{
				transform = m_BPlusTimeline.transform.FindChildRecursive("pre_1_15_199002");
			}
		}
		else
		{
			transform = m_BPlusTimeline.transform.FindChildRecursive("pre_1_15_199002");
		}
		if (transform == null)
		{
			return (null, null);
		}
		AzurWorld.StoryMgr.controller.TryCreateMainPlayer();
		GameObject mainPlayerGo = AzurWorld.StoryMgr.controller.mainPlayerGo;
		if (mainPlayerGo == null)
		{
			return (null, null);
		}
		GameObject gameObject = transform.gameObject;
		mainPlayerGo.transform.SetParent(gameObject.transform.parent);
		mainPlayerGo.transform.SetSiblingIndex(gameObject.transform.GetSiblingIndex());
		mainPlayerGo.transform.SetPositionAndRotation(gameObject.transform.position, gameObject.transform.rotation);
		gameObject.SetActive(value: false);
		EffectMaterialHelper component = mainPlayerGo.transform.parent.GetComponent<EffectMaterialHelper>();
		if (component != null)
		{
			component.characterRoot = mainPlayerGo;
			component.Initialize();
		}
		return (gameObject, mainPlayerGo);
	}

	public void SetTimelineGo(GameObject go)
	{
		m_BPlusTimeline = go;
	}

	public void ReleaseBPlus()
	{
		if (Application.isPlaying)
		{
			if (m_BPlusTimeline != null)
			{
				UnityEngine.Object.Destroy(m_BPlusTimeline);
			}
			m_BPlusTimeline = null;
			if (m_BPlusHandle.IsValid)
			{
				m_BPlusHandle.Dispose();
				m_BPlusHandle = default;
			}
			m_BPlusAsset = null;
			m_BPlusSectionNode = null;
		}
		m_needEnableVirtualCameras.Clear();
		if (m_BPlusAvatars == null)
		{
			return;
		}
		foreach (StoryAvatar bPlusAvatar in m_BPlusAvatars)
		{
			bPlusAvatar?.Destroy();
		}
		m_BPlusAvatars.Clear();
		m_BPlusAvatars = null;
	}

	private void InitMainPlayerAnimationTracks()
	{
		if (!Application.isPlaying || m_BPlusSectionNode == null)
		{
			return;
		}
		PlayableDirector[] componentsInChildren = m_BPlusSectionNode.GetComponentsInChildren<PlayableDirector>(includeInactive: true);
		foreach (PlayableDirector playableDirector in componentsInChildren)
		{
			if (!(playableDirector.playableAsset is TimelineAsset timelineAsset))
			{
				continue;
			}
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				if (ResStream.IsMainPlayer(ResStream.ResolveTrackTargetUid(outputTrack)))
				{
					StoryRuntimeHelper.InitMainPlayerAnimationTrack(outputTrack, playableDirector, isMale);
				}
			}
		}
	}

	public int GetBPlusFragmentId()
	{
		StoryFragment storyFragment = FindBPlusFrag();
		if (!(storyFragment != null))
		{
			return -1;
		}
		return storyFragment.id;
	}

	private void InitControlTrack()
	{
		if (!Application.isPlaying || controlDirector == null || controlDirector.playableAsset == null)
		{
			return;
		}
		TimelineUtility.CloneAndReBindTimelineAsset(controlDirector, null, StoryRuntimeHelper.cachedNewObjs);
		TimelineAsset obj = controlDirector.playableAsset as TimelineAsset;
		CinemachineBrain mainCinemachineBrain = StoryRuntimeHelper.GetMainCinemachineBrain();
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
		List<TimelineClip> list3 = controlTrack.GetClips().ToList();
		list3.Sort((TimelineClip l, TimelineClip r) => l.start.CompareTo(r.start));
		StoryFragment controlLastFrag = null;
		foreach (TimelineClip item3 in list3)
		{
			if (item3 != null && !(item3.asset == null) && item3.asset is ControlPlayableAsset controlPlayableAsset)
			{
				StoryFragment storyFragment = controlPlayableAsset.sourceGameObject.Resolve(controlDirector)?.GetComponent<StoryFragment>();
				if (!(storyFragment == null))
				{
					storyFragment.SetControlLastFrag(controlLastFrag);
					StoryRuntimeHelper.SetFragControlTime(storyFragment, item3);
					controlLastFrag = storyFragment;
				}
			}
		}
	}

	private void InitAudioTrack()
	{
		if (m_AudioClipCaches != null)
		{
			return;
		}
		m_AudioClipCaches = new Dictionary<string, List<Tuple<double, TimelineClip>>>();
		m_SubtitleClips = new Dictionary<string, List<StoryAudioSubtitleClipInfo>>();
		if (!Application.isPlaying)
		{
			return;
		}
		if (StoryType == StoryType.TimelineStory)
		{
			GroupTrack groupTrack = FindBPlusAudioGroupTrack();
			GroupTrack groupTrack2 = FindBPlusAudioGroupTrack("Motion Group");
			if (groupTrack != null || groupTrack2 != null)
			{
				StoryFragment storyFragment = FindBPlusFrag();
				if (storyFragment != null)
				{
					List<TimelineClip> list = new List<TimelineClip>();
					List<TrackAsset> list2 = new List<TrackAsset>();
					if (groupTrack != null)
					{
						TimelineUtility.GetAllSubTracks(groupTrack, list2);
					}
					if (groupTrack2 != null)
					{
						TimelineUtility.GetAllSubTracks(groupTrack2, list2);
					}
					foreach (TrackAsset item in list2)
					{
						if (item is AkTimelineEventTrack)
						{
							list.AddRange(item.GetClips());
						}
					}
					string text = storyFragment.name;
					double num = 0.0;
					{
						foreach (TimelineClip item2 in list)
						{
							if (!m_AudioClipCaches.TryGetValue(text, out var value))
							{
								m_AudioClipCaches.Add(text, value = new List<Tuple<double, TimelineClip>>());
							}
							value.Add(new Tuple<double, TimelineClip>(num, item2));
							AddSubtitleClips(text, item2, num);
						}
						return;
					}
				}
			}
		}
		string arg = gameObject.name.Split("_")[^1];
		TimelineAsset asset = StoryRuntimeHelper.GetAsset<TimelineAsset>(string.Format("Assets/Program/Story/Timeline/{0}/pla_story_{0}_{1}.playable", arg, "fragment"), out m_AudioTimelineAssetHandle);
		if (asset != null)
		{
			ControlTrack controlTrack = null;
			GroupTrack groupTrack3 = null;
			foreach (TrackAsset rootTrack in asset.GetRootTracks())
			{
				if (rootTrack is ControlTrack controlTrack2)
				{
					controlTrack = controlTrack2;
				}
				else if (rootTrack is GroupTrack groupTrack4 && rootTrack.name == "Audio Group")
				{
					groupTrack3 = groupTrack4;
				}
				if (controlTrack != null && groupTrack3 != null)
				{
					break;
				}
			}
			hasControlAudioTrack = groupTrack3 != null;
			if (controlTrack != null && groupTrack3 != null)
			{
				List<TimelineClip> list3 = new List<TimelineClip>();
				List<TrackAsset> list4 = new List<TrackAsset>();
				TimelineUtility.GetAllSubTracks(groupTrack3, list4);
				foreach (TrackAsset item3 in list4)
				{
					if (item3 is AkTimelineEventTrack)
					{
						list3.AddRange(item3.GetClips());
					}
				}
				foreach (TimelineClip clip in controlTrack.GetClips())
				{
					string displayName = clip.displayName;
					double start = clip.start;
					double end = clip.end;
					for (int i = 0; i < list3.Count; i++)
					{
						TimelineClip timelineClip = list3.get_Item(i);
						if ((TimelineUtility.GTE(timelineClip.start, start) || start - timelineClip.start < 0.01) && TimelineUtility.LTE(timelineClip.start, end) && end - timelineClip.start > 0.01)
						{
							_ = timelineClip.end - end;
							_ = 0.1;
							if (!m_AudioClipCaches.TryGetValue(displayName, out var value2))
							{
								m_AudioClipCaches.Add(displayName, value2 = new List<Tuple<double, TimelineClip>>());
							}
							value2.Add(new Tuple<double, TimelineClip>(start, timelineClip));
							AddSubtitleClips(displayName, timelineClip, start);
							list3.RemoveAt(i);
							i--;
						}
					}
				}
			}
		}
		if (m_AudioClipCaches.Count == 0)
		{
			ReleaseAudioTimelineAsset();
		}
	}

	private void ReleaseAudioTimelineAsset(bool clearCaches = false)
	{
		if (m_AudioTimelineAssetHandle.IsValid)
		{
			m_AudioTimelineAssetHandle.Dispose();
			m_AudioTimelineAssetHandle = default;
		}
		if (!clearCaches)
		{
			return;
		}
		if (m_AudioClipCaches != null)
		{
			foreach (KeyValuePair<string, List<Tuple<double, TimelineClip>>> audioClipCache in m_AudioClipCaches)
			{
				audioClipCache.Value.Clear();
			}
			m_AudioClipCaches.Clear();
			m_AudioClipCaches = null;
		}
		if (m_SubtitleClips == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<StoryAudioSubtitleClipInfo>> subtitleClip in m_SubtitleClips)
		{
			subtitleClip.Value.Clear();
		}
		m_SubtitleClips.Clear();
		m_SubtitleClips = null;
	}

	public List<Tuple<double, TimelineClip>> GetAudioTimelineClips(string fragName)
	{
		if (m_AudioClipCaches.TryGetValue(fragName, out var value))
		{
			return value;
		}
		return null;
	}

	private void RefreshControlTrackSpeed()
	{
		if (controlDirector == null)
		{
			return;
		}
		PlayableGraph playableGraph = controlDirector.playableGraph;
		if (playableGraph.IsValid())
		{
			playableGraph.GetRootPlayable(0).SetSpeed(playSpeed);
		}
		foreach (CameraActor cameraActor in layout.cameraActors)
		{
			StoryControlAnimation component = cameraActor.GetComponent<StoryControlAnimation>();
			if (component != null)
			{
				component.SetSpeed(playSpeed);
			}
		}
	}

	private void CheckControlDirectorFragEnd(float deltaTime)
	{
		if (!Application.isPlaying || controlDirector == null || controlDirector.state != PlayState.Playing)
		{
			return;
		}
		double time = controlDirector.time;
		StoryFragment storyFragment = null;
		for (int i = 0; i < fragments.Count; i++)
		{
			if (fragments.get_Item(i).HasTimeline && time >= fragments.get_Item(i).controlStartTime && time <= fragments.get_Item(i).controlEndTime)
			{
				storyFragment = fragments.get_Item(i);
				break;
			}
		}
		if (!(storyFragment == null) && time < storyFragment.controlEndTime && time + (double)(deltaTime * playSpeed) > storyFragment.controlEndTime)
		{
			controlDirector.time = storyFragment.controlEndTime;
			if (storyFragment.director.state == PlayState.Playing)
			{
				storyFragment.director.Stop();
			}
			else
			{
				storyFragment.OnDirectorStopCallback(storyFragment.director);
			}
		}
	}

	private void AddSubtitleClips(string fragName, TimelineClip audioClip, double start)
	{
		if (audioClip == null || audioClip.asset == null)
		{
			return;
		}
		string text = "";
		if (audioClip.asset is AkTimelineEventPlayable akTimelineEventPlayable)
		{
			text = akTimelineEventPlayable.akEvent.eventName;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (text.StartsWith("Play_"))
		{
			text = text.Substring("Play_".Length);
		}
		if (StoryRuntimeHelper.GetAsset<TextAsset>($"Config/StoryAudioEventMarkerConfig/txt_{text}.json", out var assetOperation) == null)
		{
			assetOperation.Dispose();
			return;
		}
		try
		{
			Dictionary<string, List<StoryAudioEventMarkerConfig>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, List<StoryAudioEventMarkerConfig>>>(assetOperation.GetAsset<TextAsset>().text);
			if (dictionary == null)
			{
				return;
			}
			string key = I18NManager.CurAudioLanguage.ToString().ToLower();
			if (!dictionary.TryGetValue(key, out var value) && !dictionary.TryGetValue("chs", out value) && dictionary.Count > 0)
			{
				using Dictionary<string, List<StoryAudioEventMarkerConfig>>.Enumerator enumerator = dictionary.GetEnumerator();
				if (enumerator.MoveNext())
				{
					value = enumerator.Current.Value;
				}
			}
			if (value == null)
			{
				return;
			}
			string text2 = "";
			double num = 0.0;
			for (int i = 0; i < value.Count; i++)
			{
				string label = value.get_Item(i).label;
				if (string.IsNullOrEmpty(label))
				{
					continue;
				}
				if (label != "end")
				{
					text2 = label;
					num = value.get_Item(i).time;
				}
				else
				{
					if (string.IsNullOrEmpty(text2))
					{
						continue;
					}
					int idByVoiceEventId = TDStoryTextTable.GetIdByVoiceEventId(text2);
					if (idByVoiceEventId > 0)
					{
						double duration = value.get_Item(i).time - num;
						if (!m_SubtitleClips.TryGetValue(fragName, out var value2))
						{
							m_SubtitleClips.Add(fragName, value2 = new List<StoryAudioSubtitleClipInfo>());
						}
						value2.Add(new StoryAudioSubtitleClipInfo(idByVoiceEventId, audioClip.start - start + num, duration));
					}
				}
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("StoryAudioEventMarkerConfig 解析失败 {0}", ex.ToString(), ELogModule.Story);
		}
		finally
		{
			assetOperation.Dispose();
			assetOperation = default;
		}
	}

	public List<StoryAudioSubtitleClipInfo> GetAudioSubtitleClips(string fragName)
	{
		if (m_SubtitleClips.TryGetValue(fragName, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetResStreamConfig(StoryResStreamConfigAsset cfg)
	{
		m_ResCfg = cfg;
	}

	private void LoadResStream(StoryResStreamConfigAsset cfg)
	{
		m_IsResLoaded = false;
		m_IsResBuilt = false;
		ResStream.Init(cfg, controller, this);
		ResStream.LoadBaseStructure(OnResLoaded);
	}

	private void OnResLoaded()
	{
		m_IsResLoaded = true;
		TryEnterResBuild();
	}

	private void PreloadAllAudioBanks(bool isMale)
	{
		if (!Application.isPlaying)
		{
			m_isAudioBankReady = true;
			return;
		}
		StoryCommonAsset storyCommonAsset = controller?.dataConfig?.GetConfig<StoryCommonAsset>();
		string[] array = ((storyCommonAsset != null) ? storyCommonAsset.AudioEventNames : null);
		if (array == null || array.Length == 0)
		{
			m_isAudioBankReady = true;
			return;
		}
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		for (int i = 0; i < array.Length; i++)
		{
			string realHeroPath = StoryRuntimeHelper.GetRealHeroPath(array[i], isMale, out var _);
			if (!string.IsNullOrEmpty(realHeroPath))
			{
				list.Add(realHeroPath);
			}
		}
		m_preloadBankHandleList.Add(AudioManager.PreLoadBanksByEventNameAsync(list, OnAudioBanksPreloaded));
		AzurCollectionPool<List<string>, string>.Release(list);
	}

	private void OnAudioBanksPreloaded(PreloadBankHandle handle, bool isAllSuccess)
	{
		if (!m_IsDestroy)
		{
			m_isAudioBankReady = true;
			TryEnterResBuild();
		}
	}

	private void PrewarmAllHeadMovies()
	{
		if (fragments == null)
		{
			return;
		}
		for (int i = 0; i < fragments.Count; i++)
		{
			if (StoryRuntimeHelper.PrewarmHeadMovie(fragments.get_Item(i).GetDirector, OnPrewarmed))
			{
				m_moviePending++;
			}
		}
	}

	private void OnPrewarmed()
	{
		m_moviePending--;
		TryFinishInit();
	}

	private void OnLayoutAllCharacterLoaded()
	{
		m_IsLayoutReady = true;
		TryEnterResBuild();
	}

	private void OnBPlusStructureReady()
	{
		m_IsBPlusStructureReady = true;
		TryEnterResBuild();
	}

	private void TryEnterResBuild()
	{
		if (!m_IsDestroy && !m_IsResBuilt && m_IsInitBodyDone && m_IsLayoutReady && m_IsBPlusStructureReady && m_IsResLoaded && m_isAudioBankReady)
		{
			Transform contentRoot = ((m_BPlusTimeline != null) ? m_BPlusTimeline.transform : null);
			ResStream.BuildAndStart(transform, contentRoot, OnResBuilt);
		}
	}

	private void OnResBuilt()
	{
		InitBPlusBindings();
		if (fragments != null)
		{
			foreach (StoryFragment fragment in fragments)
			{
				fragment.InitFragmentBindings(isMale);
			}
		}
		m_IsResBuilt = true;
		TryFinishInit();
	}

	private void TryFinishInit()
	{
		if (!m_IsInitFinished && m_IsResBuilt && m_moviePending == 0)
		{
			m_IsInitFinished = true;
			ApplyStoryVisibility();
			AzurWorld.StoryMgr.controller?.SetStoryState(EStoryState.InitSectionEnd);
			m_InitEndCb?.Invoke();
		}
	}

	private void ApplyStoryVisibility()
	{
		EffectManager.ClearAllFreeingEffects();
		StoryVisibilityDelegate storyVisibilityDelegate = AzurWorld.StoryMgr.controller?.visibility;
		storyVisibilityDelegate?.SetStoryVisibility(isShow: false);
		storyVisibilityDelegate?.SetNodeVisible("[Node-Player]", isShow: false);
		storyVisibilityDelegate?.SetNodeVisible("[World-PlayerPetNode]", isShow: false);
		storyVisibilityDelegate?.RefreshReplacedObjsVisible();
	}

	private void RevertStoryVisibility(bool forceDispose)
	{
		StoryVisibilityDelegate storyVisibilityDelegate = AzurWorld.StoryMgr.controller?.visibility;
		storyVisibilityDelegate?.SetNodeVisible("[Node-Player]", isShow: true);
		storyVisibilityDelegate?.SetNodeVisible("[World-PlayerPetNode]", isShow: true);
		if (!forceDispose)
		{
			storyVisibilityDelegate?.SetStoryVisibility(isShow: true);
		}
	}
}
