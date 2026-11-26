using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Perf;
using Lens.Framework;
using Lens.Framework.Animancer;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using Protocal.Cs;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Story;

public class StoryController : IClass
{
	private float m_TimeIsChangedTo;

	private List<StoryProcess> m_ProcessList = new List<StoryProcess>();

	private List<StoryProcess> m_ProcessCompleteList = new List<StoryProcess>();

	private AvatarController m_MainPlayerAvatarController;

	private AssetOperation m_MainPlayerAssetOperation;

	private StorySection m_Section;

	private bool m_IsEndStory;

	private bool m_IsSkipStory;

	private int m_UIClickCount;

	private int m_EndNum;

	private StoryReturnParam m_EndParam;

	private bool m_StoppedEarlyForEndMask;

	private EStoryUIState m_HideStoryUI;

	private AssetOperation m_DataConfigAssetHandle;

	private const string SimpleAOAddress = "Program/Battle/Scene/Volume/pre_simpleAO.prefab";

	private static readonly Vector3 MaleSimpleAOScale = new Vector3(0.65589434f, 1.7874088f, 0.538746f);

	private static readonly Vector3 FemaleSimpleAOScale = new Vector3(0.725175f, 1.7077761f, 0.6338913f);

	private static double EarlyDiffTime = 0.1;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public StoryPlayParam playParam { get; private set; }

	public int storyId => playParam.storyId;

	public int storyTypeInt => (int)storyType;

	public StoryType storyType { get; private set; }

	public EStoryState storyState { get; private set; }

	public GameObject mainPlayerGo { get; private set; }

	public StoryAvatar mainPlayerAvatar { get; private set; }

	public string pageName { get; private set; } = "";

	public StorySection section => m_Section;

	public float sectionPlayTime { get; private set; }

	public bool isForceDispose { get; private set; }

	public EStoryStopReason stopReason { get; private set; }

	public StoryAudioState audioState { get; private set; }

	public EStoryUIState hideStoryUI => m_HideStoryUI;

	public StoryDataConfigAsset dataConfig { get; private set; }

	public StoryVisibilityDelegate visibility { get; private set; }

	public void OnReset()
	{
		StoryLodChangeQueue.Clear();
		if (playParam != null)
		{
			if (playParam.storyId != 0)
			{
				ClassManager.Free(playParam);
			}
			playParam = null;
		}
		storyType = StoryType.NormalStory;
		storyState = EStoryState.None;
		m_TimeIsChangedTo = 0f;
		foreach (StoryProcess process in m_ProcessList)
		{
			ClassManager.Free(process);
		}
		m_ProcessList.Clear();
		m_ProcessCompleteList.Clear();
		DestroyMainPlayer();
		pageName = "";
		m_Section = null;
		m_IsEndStory = false;
		m_IsSkipStory = false;
		m_UIClickCount = 0;
		m_EndNum = 0;
		m_EndParam = null;
		sectionPlayTime = 0f;
		isForceDispose = false;
		m_StoppedEarlyForEndMask = false;
		m_HideStoryUI = EStoryUIState.AllShow;
		dataConfig = null;
		if (m_DataConfigAssetHandle.IsValid)
		{
			m_DataConfigAssetHandle.Dispose();
		}
		stopReason = EStoryStopReason.Normal;
		if (audioState != null)
		{
			ClassManager.Free(audioState);
			audioState = null;
		}
		if (visibility != null)
		{
			ClassManager.Free(visibility);
			visibility = null;
		}
	}

	public void SetPlayParam(StoryPlayParam playParam)
	{
		this.playParam = playParam;
		if (playParam.storyCfg != null)
		{
			storyType = (StoryType)playParam.storyCfg.storyType;
			m_HideStoryUI = (EStoryUIState)playParam.storyCfg.hideStoryUI;
		}
	}

	public bool SetStoryState(EStoryState state)
	{
		if (state == storyState)
		{
			StoryLog.LogWarning($"OnStoryStateChanged: {state}重复设置");
			return false;
		}
		storyState = state;
		OnStoryStateChanged(storyState);
		return true;
	}

	private void OnStoryStateChanged(EStoryState state)
	{
		AzurWorld.StoryMgr.DoStoryStateChanged(state);
		switch (state)
		{
		case EStoryState.CallPlayStory:
			EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayStory);
			InputManager.SetUIActionEnabled(v: false);
			WeatherControllerBehaviour.ChangeTimeCallBack = (Action<float>)Delegate.Combine(WeatherControllerBehaviour.ChangeTimeCallBack, new Action<float>(OnWeatherChangeTimeCallBack));
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
			pageName = "dialogWindow_NewStory";
			audioState = ClassManager.Get<StoryAudioState>();
			dataConfig = StoryRuntimeHelper.GetAsset<StoryDataConfigAsset>($"Config/StoryDataConfig/ast_storyDataConfig_{storyId}.asset", out m_DataConfigAssetHandle);
			if (visibility != null)
			{
				ClassManager.Free(visibility);
			}
			visibility = ClassManager.Get<StoryVisibilityDelegate>();
			visibility.Init();
			if (!StoryManager.IsEditingMode && Application.isPlaying)
			{
				AddStoryProcess<StoryTempUnitProcess>();
			}
			break;
		case EStoryState.LoadPrefabStart:
			SetStoryTimeActive(active: true);
			break;
		case EStoryState.PlaySectionStart:
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayStory);
			InputManager.SetUIActionEnabled(v: true);
			break;
		case EStoryState.PlaySectionEnd:
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayStory);
			InputManager.SetUIActionEnabled(v: false);
			break;
		case EStoryState.EndProcessStart:
		{
			WeatherControllerBehaviour.ChangeTimeCallBack = (Action<float>)Delegate.Remove(WeatherControllerBehaviour.ChangeTimeCallBack, new Action<float>(OnWeatherChangeTimeCallBack));
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
			StoryHandoffGuard.TryCaptureBeforeSourceDestroy(playParam, storyId);
			m_Section?.Stop();
			m_Section?.RuntimeStoryEnd(isForceDispose);
			StoryStore store = StoreManager.GetStore<StoryStore>();
			CSSetStory cSSetStory = ProtoFactory.Get<CSSetStory>();
			cSSetStory.storyId = (uint)storyId;
			cSSetStory.storyType = (uint)storyTypeInt;
			cSSetStory.tag = (uint)((m_Section != null) ? m_Section.EndNum : m_EndNum);
			cSSetStory.isSkip = m_IsSkipStory;
			cSSetStory.param = (uint)m_UIClickCount;
			store.ReqSetStoryId(cSSetStory);
			SetStoryTimeActive(active: false);
			GetStoryProcess<StoryTempUnitProcess>()?.DestroyTempUnits();
			DoDestroySection();
			GetStoryProcess<StoryEndMaskProcess>()?.NotifyDestroyComplete();
			break;
		}
		case EStoryState.StoryRealEnd:
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayStory);
			InputManager.SetUIActionEnabled(v: true);
			EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
			break;
		default:
			_ = 19;
			break;
		}
	}

	private void SetStoryTimeActive(bool active)
	{
		try
		{
			if (active)
			{
				if (playParam.storyCfg != null && playParam.storyCfg.unlockTime == 0)
				{
					GameTime.ActiveStoryTimeAgent();
				}
			}
			else if (playParam.storyCfg != null && playParam.storyCfg.unlockTime == 0)
			{
				GameTime.InactiveStoryTimeAgent();
			}
			else if (m_TimeIsChangedTo != 0f)
			{
				GameTime.SetVirTimeWithMinute(m_TimeIsChangedTo);
			}
		}
		catch
		{
			MJLog.LogError("[StoryProject]:控制/恢复天气时间失败", ELogModule.Story);
		}
	}

	public void Play()
	{
		SetStoryState(EStoryState.CallPlayStory);
		playParam.NotifyStoryStart(started: true);
		EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.StoryStart, VarList.Get() < playParam.storyCfg.id);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStoryStart);
		AddStoryProcess<StoryEnvProcess>();
		if (SetStoryState(EStoryState.PrepareProcessStart))
		{
			AddStoryProcess<StorySwitchMountProcess>();
		}
	}

	public bool Stop(EStoryStopReason reason = EStoryStopReason.Normal)
	{
		if (m_Section == null)
		{
			if (reason != EStoryStopReason.Normal)
			{
				stopReason = reason;
			}
			return false;
		}
		stopReason = reason;
		if (SetStoryState(EStoryState.PlaySectionEnd))
		{
			DoEndStory();
			return true;
		}
		return false;
	}

	public void ForceDispose()
	{
		isForceDispose = true;
		Stop(EStoryStopReason.Force);
	}

	public void OnSectionEnd()
	{
		if (!(m_Section == null) && !m_IsEndStory && SetStoryState(EStoryState.PlaySectionEnd))
		{
			DoEndStory();
		}
	}

	public void ForceCloseEndMask()
	{
		GetStoryProcess<StoryEndMaskProcess>()?.FadeOutContinuous();
	}

	public void OnUpdate(float deltaTime)
	{
		if (storyState == EStoryState.PlaySectionStart)
		{
			sectionPlayTime += deltaTime;
		}
		m_ProcessCompleteList.Clear();
		bool flag = false;
		int count = m_ProcessList.Count;
		for (int i = 0; i < count; i++)
		{
			StoryProcess storyProcess = m_ProcessList.get_Item(i);
			storyProcess.Update(deltaTime);
			if (storyProcess.isComplete)
			{
				m_ProcessCompleteList.Add(storyProcess);
			}
			if (storyProcess.hasError)
			{
				flag = true;
				m_ProcessCompleteList.Add(storyProcess);
			}
		}
		foreach (StoryProcess processComplete in m_ProcessCompleteList)
		{
			m_ProcessList.Remove(processComplete);
			ClassManager.Free(processComplete);
		}
		m_ProcessCompleteList.Clear();
		if (flag && !m_IsEndStory)
		{
			if (m_Section != null)
			{
				Stop();
			}
			else
			{
				DoEndStory();
			}
		}
		TryStopEarlyForEndMask();
	}

	public bool IsAllProcessComplete()
	{
		foreach (StoryProcess process in m_ProcessList)
		{
			if (process.waitComplete && !process.isComplete)
			{
				return false;
			}
		}
		return true;
	}

	private T GetStoryProcess<T>() where T : StoryProcess
	{
		foreach (StoryProcess process in m_ProcessList)
		{
			if (process is T result)
			{
				return result;
			}
		}
		return null;
	}

	public T AddStoryProcess<T>(VarList args = null, bool autoStart = true) where T : StoryProcess
	{
		foreach (StoryProcess process in m_ProcessList)
		{
			if (process is T result)
			{
				return result;
			}
		}
		T val = ClassManager.Get<T>();
		m_ProcessList.Add(val);
		val.Initialize(this, OnStoryProcessStateChanged);
		if (autoStart)
		{
			val.Start(args);
		}
		return val;
	}

	private void OnStoryProcessStateChanged(StoryProcess process, EStoryProcessState state)
	{
		if (process is StorySwitchMountProcess)
		{
			switch (state)
			{
			case EStoryProcessState.Ready:
				if (SetStoryState(EStoryState.StoryStartMask))
				{
					AddStoryProcess<StoryStartMaskProcess>();
				}
				break;
			case EStoryProcessState.Complete:
				if (SetStoryState(EStoryState.StoryRealEnd))
				{
					DoStoryRealEnd();
				}
				break;
			}
		}
		else if (process is StoryStartMaskProcess)
		{
			if (state == EStoryProcessState.Ready && SetStoryState(EStoryState.LoadPrefabStart))
			{
				AddStoryProcess<StoryLoadPrefabProcess>();
			}
		}
		else if (process is StoryLoadPrefabProcess)
		{
			if (state != EStoryProcessState.Ready || m_IsEndStory)
			{
				return;
			}
			if (stopReason != EStoryStopReason.Normal)
			{
				GetStoryProcess<StoryStartMaskProcess>()?.FadeOut();
				Stop(stopReason);
			}
			else if (m_HideStoryUI == EStoryUIState.AllShow || m_HideStoryUI == EStoryUIState.AllShowExceptUI)
			{
				if (SetStoryState(EStoryState.OpenStoryUI))
				{
					AddStoryProcess<StoryOpenUIProcess>();
				}
			}
			else if (m_HideStoryUI == EStoryUIState.AllHide && SetStoryState(EStoryState.InitNoUIEnv))
			{
				AddStoryProcess<StoryNoUIEnvProcess>();
			}
		}
		else if (process is StoryOpenUIProcess)
		{
			if (state == EStoryProcessState.Ready && SetStoryState(EStoryState.StoryCameraSwitch))
			{
				AddStoryProcess<StorySwitchCameraProcess>();
			}
		}
		else if (process is StoryNoUIEnvProcess)
		{
			if (state == EStoryProcessState.Ready && SetStoryState(EStoryState.StoryCameraSwitch))
			{
				AddStoryProcess<StorySwitchCameraProcess>();
			}
		}
		else if (process is StorySwitchCameraProcess)
		{
			switch (state)
			{
			case EStoryProcessState.Ready:
				if (SetStoryState(EStoryState.PlaySectionStart))
				{
					PlaySection();
					StoryHandoffGuard.CompleteForTarget(storyId);
					GetStoryProcess<StoryStartMaskProcess>()?.FadeOut();
				}
				break;
			case EStoryProcessState.Complete:
				SetStoryState(EStoryState.EndProcessStart);
				if (SetStoryState(EStoryState.RecoverProcessStart))
				{
					AddStoryProcess<StorySwitchMountProcess>().Revert();
				}
				break;
			}
		}
		else
		{
			if (!(process is StoryEndMaskProcess) || state != EStoryProcessState.Ready)
			{
				return;
			}
			AudioManager.Play("Stop_Narrative_All", null, null, loadAsync: false);
			if (m_HideStoryUI == EStoryUIState.AllShow || m_HideStoryUI == EStoryUIState.AllShowExceptUI)
			{
				if (SetStoryState(EStoryState.CloseStoryUI))
				{
					GetStoryProcess<StoryOpenUIProcess>()?.CloseUI();
				}
			}
			else if (m_HideStoryUI == EStoryUIState.AllHide && SetStoryState(EStoryState.CleanupNoUIEnv))
			{
				GetStoryProcess<StoryNoUIEnvProcess>()?.Cleanup();
			}
			if (SetStoryState(EStoryState.StoryCameraRevert))
			{
				AddStoryProcess<StorySwitchCameraProcess>(null, autoStart: false).Revert();
			}
		}
	}

	private void OnWeatherChangeTimeCallBack(float time)
	{
		m_TimeIsChangedTo = time * 1440f / 2400f;
	}

	private void OnSceneLoadStart(EWorldEvent id, VarList args)
	{
	}

	public void TryCreateMainPlayer()
	{
		if (mainPlayerGo != null || !Application.isPlaying || AzurWorld.playerMgr == null)
		{
			return;
		}
		GameObject gameObject = DefaultHeroUtility.CreateDefaultPlayerModel(out m_MainPlayerAvatarController, out m_MainPlayerAssetOperation);
		if (gameObject != null)
		{
			SetMainPlayer(gameObject);
			if (AzurWorld.StoryMgr != null)
			{
				mainPlayerGo.transform.SetParent(AzurWorld.StoryMgr.StoryRoot.transform);
			}
		}
	}

	public void SetMainPlayer(GameObject playGo)
	{
		if (!StoryManager.IsEditingMode && playGo != null)
		{
			PlayableAnimator componentInChildren = playGo.GetComponentInChildren<PlayableAnimator>(includeInactive: true);
			if (componentInChildren != null)
			{
				UnityEngine.Object.Destroy(componentInChildren);
			}
			GameObject gameObject = playGo.transform.GetChild(0).gameObject;
			playGo.transform.DetachChildren();
			gameObject.AddComponent<AnimancerComponent>().Animator = gameObject.GetComponentInChildren<Animator>(includeInactive: true);
			AvatarBehaviour component = playGo.GetComponent<AvatarBehaviour>();
			AvatarBehaviour componentOrAdd = gameObject.GetComponentOrAdd<AvatarBehaviour>();
			EnumSetter<bool, ShadowBevAgent.ELayer> register = component.shadowBev.register;
			if (register.isValid)
			{
				componentOrAdd.shadowBev.EnableShadow(register.value, register.layer);
			}
			UnityEngine.Object.Destroy(playGo);
			playGo = gameObject;
		}
		mainPlayerGo = playGo;
		if (!(mainPlayerGo != null))
		{
			return;
		}
		BiologyAvatar componentInChildren2 = mainPlayerGo.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren2 != null)
		{
			mainPlayerAvatar = new StoryAvatar();
			mainPlayerAvatar.Init(componentInChildren2, null);
			mainPlayerAvatar.CheckLoaded(OnMainPlayerAvatarLoaded);
			componentInChildren2.magicaClothActive = false;
			componentInChildren2.SetUpdateWhenOffscreen(val: true, EUpdateWhenOffscreenLayer.Timeline);
			if (!AppConfigManager.IsEditor && AppConfigManager.IsPcPlatform)
			{
				componentInChildren2.lod.lockLod = true;
				componentInChildren2.SetTheoryShadowLodLv(0);
				componentInChildren2.UsePreviewLevel();
			}
			else
			{
				componentInChildren2.lod.lockLod = false;
			}
		}
		RootMotionController componentInChildren3 = mainPlayerGo.GetComponentInChildren<RootMotionController>();
		if (componentInChildren3 != null)
		{
			componentInChildren3.GetComponent<Animator>().applyRootMotion = false;
			UnityEngine.Object.Destroy(componentInChildren3);
		}
		IK[] componentsInChildren = mainPlayerGo.GetComponentsInChildren<IK>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].enabled)
			{
				componentsInChildren[i].enabled = false;
			}
		}
	}

	public void SetDataAnalysisContent(bool isSkip, int clickCount)
	{
		m_IsSkipStory = isSkip;
		m_UIClickCount = clickCount;
	}

	public void SetSection(StorySection section)
	{
		m_Section = section;
		if (section != null)
		{
			section.controller = this;
		}
		GetStoryProcess<StoryEnvProcess>()?.OnSectionLoaded();
	}

	private void PlaySection()
	{
		m_Section?.Play();
		sectionPlayTime = 0f;
	}

	private void DestroyMainPlayer()
	{
		if (m_MainPlayerAvatarController != null)
		{
			m_MainPlayerAvatarController.Clear();
			m_MainPlayerAvatarController = null;
		}
		if (mainPlayerGo != null)
		{
			UnityEngine.Object.Destroy(mainPlayerGo);
			mainPlayerGo = null;
		}
		m_MainPlayerAssetOperation.Dispose();
		m_MainPlayerAssetOperation = default;
		if (mainPlayerAvatar != null)
		{
			mainPlayerAvatar.Destroy();
			mainPlayerAvatar = null;
		}
	}

	private void DoDestroySection()
	{
		if (!(m_Section == null))
		{
			m_EndNum = m_Section.EndNum;
			m_EndParam = m_Section.GetEndParam();
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.StoryEnd, VarList.Get() < playParam.storyCfg.id);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStoryEnd);
			GetStoryProcess<StoryEnvProcess>()?.Revert();
			m_Section.Destroy();
			DestroyMainPlayer();
			UnityEngine.Object.Destroy(m_Section.gameObject);
			GetStoryProcess<StoryLoadPrefabProcess>()?.ReleaseHandle();
			audioState?.Dispose();
			StoryAnimManager.instance?.DisposeAllAnims();
			Story2DAnimManager.instance?.DisposeAllAnims();
			StoryRuntimeHelper.Dispose();
			StoryRuntimeHelper.DisposeLocalizedMouthShapeClips();
			bool flag = playParam.isContinuous || (playParam.storyCfg != null && playParam.storyCfg.endCover > 0);
			if ((RuntimePerf.memoryLevel < MemoryLevel.High) | flag)
			{
				SmartGC.Instance.GCClearTiming(EGCClearTiming.StoryEnd);
			}
			m_Section = null;
		}
	}

	private void DoEndStory()
	{
		if (!m_IsEndStory)
		{
			m_IsEndStory = true;
			if (SetStoryState(EStoryState.StoryEndMask))
			{
				AddStoryProcess<StoryEndMaskProcess>();
			}
		}
	}

	private void DoStoryRealEnd()
	{
		StoryTimeScaleManager.ClearInvalidatedForSection(m_Section);
		StoryRealEndCallbackParam arg = null;
		int num = playParam.storyId;
		Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = playParam.storyRealEndCallback;
		playParam.storyRealEndCallback = null;
		if (storyRealEndCallback != null)
		{
			arg = new StoryRealEndCallbackParam
			{
				stopTag = m_EndNum,
				endParam = m_EndParam
			};
		}
		EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.StoryRealEnd, VarList.Get() < num);
		AzurWorld.StoryMgr?.OnStoryRealEnd(this);
		if (storyRealEndCallback != null && stopReason == EStoryStopReason.Normal)
		{
			storyRealEndCallback(arg1: true, arg);
		}
	}

	private void OnMainPlayerAvatarLoaded()
	{
		CreateMainPlayerSimpleAO();
		SetMotionRenderElements(mainPlayerGo);
	}

	private static void SetMotionRenderElements(GameObject obj)
	{
		if (!(obj == null))
		{
			MotionRenderElement[] componentsInChildren = obj.GetComponentsInChildren<MotionRenderElement>(includeInactive: true);
			foreach (MotionRenderElement obj2 in componentsInChildren)
			{
				obj2.gameObject.SetActive(value: true);
				obj2.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
				obj2.useRaycastFading = 0;
				obj2.raycastEnd = 1f;
				obj2.extraIntensity = 1f;
				obj2.borderThickness = 0f;
				obj2.borderRange = 1f;
			}
		}
	}

	private void CreateMainPlayerSimpleAO()
	{
		if (mainPlayerGo == null || !Application.isPlaying || PrefabManager.Instance == null || mainPlayerGo.GetComponentInChildren<SimpleAO>(includeInactive: true) != null)
		{
			return;
		}
		GameObject gameObject = PrefabManager.Instance.Instantiate("Program/Battle/Scene/Volume/pre_simpleAO.prefab", EAssetOperationModule.Story, mainPlayerGo.transform);
		if (gameObject == null)
		{
			MJLog.LogError("[StoryProject]:主角SimpleAO加载失败 pre_simpleAO.prefab", ELogModule.Story);
			return;
		}
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		Transform transform = mainPlayerGo.transform.Find("Global/Hips");
		if (transform != null)
		{
			StoryActorFollowTarget componentOrAdd = gameObject.GetComponentOrAdd<StoryActorFollowTarget>();
			componentOrAdd.TargetTran = transform;
			componentOrAdd.positionFollow = true;
			componentOrAdd.rotationFollow = false;
			componentOrAdd.updateMode = UpdateMethod.LateUpdate;
			componentOrAdd.positionOffset = new Vector3(0f, (0f - transform.localPosition.y) * 0.85f, 0f);
		}
		else
		{
			MJLog.LogError("[StoryProject]:主角缺少 Global/Hips 节点, SimpleAO未挂跟随", ELogModule.Story);
		}
		gameObject.transform.localScale = (AzurWorld.StoryMgr.IsMale ? MaleSimpleAOScale : FemaleSimpleAOScale);
	}

	private void TryStopEarlyForEndMask()
	{
		if (m_StoppedEarlyForEndMask || isForceDispose || m_Section == null || !m_Section.IsLastFragment())
		{
			return;
		}
		StoryFragment currentFragment = m_Section.CurrentFragment;
		if (currentFragment == null || !currentFragment.config_IsAutoSkipNext)
		{
			return;
		}
		float num = ((playParam.storyCfg != null) ? ((float)playParam.storyCfg.endCover) : 0f);
		if (playParam.isContinuous && num <= 0f)
		{
			num = 1000f;
		}
		if (!(num <= 0f))
		{
			double num2 = (double)(num / 1000f / 2f) + EarlyDiffTime;
			float num3 = ((m_Section.playSpeed > 0f) ? m_Section.playSpeed : 1f);
			if (!(currentFragment.GetRemainingTimelineSec() > num2 * (double)num3))
			{
				m_StoppedEarlyForEndMask = true;
				Stop();
			}
		}
	}
}
