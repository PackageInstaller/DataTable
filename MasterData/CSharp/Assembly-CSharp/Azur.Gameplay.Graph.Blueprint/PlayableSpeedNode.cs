using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.WorldPlayable;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("专用 坐骑挑战 主模块", 0)]
[Category("世界/玩法")]
[Description("坐骑挑战主流程")]
public class PlayableSpeedNode : WorldUpdatableFlowNode
{
	private enum ETransferType
	{
		Local,
		NetworkRequest
	}

	[Name("场上剩余光点数量", 0)]
	public BBParameter<int> remainAmount;

	[Name("目标收集数量", 0)]
	public BBParameter<int> targetAmount;

	[Name("当前收集数量", 0)]
	public BBParameter<int> currentAmount;

	[Name("挑战限制时间", 0)]
	public BBParameter<int> duration;

	[Name("开场动画timeline", 0)]
	public BBParameter<int> timelineId;

	[Name("创建每组光点数量", 0)]
	public BBParameter<int> countPerGroup;

	[Name("游戏是否已结束", 0)]
	public BBParameter<bool> gameGG;

	[Name("计时结束标记", 0)]
	public BBParameter<bool> endFlag;

	[Name("解除玩法开启限制（仅任务或副本内使用）", 0)]
	public BBParameter<bool> noStartLimit;

	[Name("指定坐骑类型", 0)]
	public BBParameter<EMountType> specifiedMountType;

	[Name("指定使用坐骑id", 0)]
	public BBParameter<int> specifiedMountId;

	[Name("无视坐骑饱腹度", 0)]
	public BBParameter<bool> ignoreSatiety;

	[Name("不播放开场镜头", 0)]
	public BBParameter<bool> noStartTimeLine;

	[Name("完成时自动解除坐骑", 0)]
	public BBParameter<bool> autoLeaveMountOnFinish;

	[Name("失败时自动传送到起点", 0)]
	public BBParameter<bool> transportOnFailOrRestart;

	[Name("胜利时自动传送到终点", 0)]
	public BBParameter<bool> transportOnWin;

	[Name("开始时【不】自动传送", 0)]
	public BBParameter<bool> dontTransportOnStart;

	[Name("进行时不能下坐骑", 0)]
	public BBParameter<bool> notAllowLeaveMount;

	[Name("起始点WorldBirthPos id", 0)]
	public BBParameter<int> startWorldBirthPosId;

	[Name("结束点WorldBirthPos id", 0)]
	public BBParameter<int> endWorldBirthPosId;

	[Name("传送过渡UI类型", 0)]
	public ETranslateLoadingType loadingUIType = ETranslateLoadingType.UIBlack;

	[Name("结束前剧情id", 0)]
	public BBParameter<int> endStoryId;

	private ValueInput<string> m_CheckStartFailedHintKey;

	private ValueInput<int> m_TriggeredPointIndex;

	private FlowOutput m_OnStartLimitCheckSucceed;

	private FlowOutput m_OnStartLimitCheckFailed;

	private FlowOutput m_OnCountDown;

	private FlowOutput m_OnGameRealStart;

	private FlowOutput m_OnAfterTriggerCircle;

	private FlowOutput m_OnGameWin;

	private FlowOutput m_OnGameFailed;

	private PlayableUnit m_PlayableUnit;

	private List<PlayableObject> m_ExistPoints = new List<PlayableObject>();

	private List<PlayableObject> m_AllAccelerateObjs = new List<PlayableObject>();

	private PlayableObject m_AirWall;

	private bool m_EndFlag;

	private bool m_GameGG;

	private bool m_HasAnimRun;

	private bool m_HasSetLoadingRange;

	private bool m_HasHideWorldObjs;

	private bool m_HasForbidInput;

	private bool m_HasIgnoredSatiety;

	private bool m_HasForbidLeaveMount;

	private bool m_HasRiddenLocalMount;

	private bool m_HasForbidMountRoulette;

	private bool m_HasPausedPriorityQueue;

	private int m_CurrentSpawnIndex = 1;

	private int m_MaxSpawnIndex;

	private bool m_IsGameStart;

	private bool m_FirstPointIconShown;

	private List<int> m_TimerIds = new List<int>();

	private const string TAG_COLLECTABLE_POINT = "point";

	private const string TAG_ACCELERATE_CIRCLE = "acc";

	private const string TAG_CHEST = "chest";

	private const string TAG_START_POS = "start";

	private const string TAG_END_POS = "end";

	private const string TAG_AIR_WALL = "wall";

	private static readonly HashSet<EAOICheckType> m_DisableCheckTypes = new HashSet<EAOICheckType>
	{
		EAOICheckType.ImportantNpc,
		EAOICheckType.OtherNpc,
		EAOICheckType.ImportantMonster,
		EAOICheckType.RandomEvt,
		EAOICheckType.FlyMonster,
		EAOICheckType.PlayableMonster,
		EAOICheckType.OtherMonster
	};

	private const float TIME_COUNTDOWN_DELAY = 4f;

	private const float DISTANCE_TRANSFER_EDGE = 32f;

	protected override void RegisterPorts()
	{
		AddFlowInput("检查能否开始挑战", OnEntranceInteract);
		AddFlowInput("开始", OnGameStart);
		AddFlowInput("收集光点时", OnTriggerCircle);
		AddFlowInput("超时失败", OnTimeLimitExceed);
		AddFlowInput("重新开始", OnGameRestart);
		m_OnStartLimitCheckSucceed = AddFlowOutput("可以开始挑战");
		m_OnStartLimitCheckFailed = AddFlowOutput("无法开始挑战");
		m_OnCountDown = AddFlowOutput("开始倒计时");
		m_OnGameRealStart = AddFlowOutput("玩法真正开始时");
		m_OnAfterTriggerCircle = AddFlowOutput("收集光点后");
		m_OnGameWin = AddFlowOutput("玩法胜利时");
		m_OnGameFailed = AddFlowOutput("玩法失败时");
		m_TriggeredPointIndex = AddValueInput<int>("触发的光点index");
		m_CheckStartFailedHintKey = AddValueInput<string>("无法开始挑战时飘字Key");
	}

	protected override void OnStart()
	{
		if (m_PlayableUnit == null)
		{
			m_PlayableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		}
		if (m_PlayableUnit == null)
		{
			MJLog.LogError("[PlayableSpeed] 找不到玩法unit，初始化失败", ELogModule.Playable);
			return;
		}
		gameGG.value = false;
		if (noStartLimit.value && (specifiedMountId == null || specifiedMountId.value <= 0))
		{
			MJLog.LogError("[PlayableSpeed] {0} 配置错误: 解除限制条件必须配置指定坐骑!", m_PlayableUnit.id, ELogModule.Playable);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
		if (m_IsGameStart)
		{
			OnGameEnd();
		}
		else
		{
			StopStartTimeline();
		}
		if (m_HasSetLoadingRange)
		{
			ResetLoadingRange();
		}
		if (m_HasHideWorldObjs)
		{
			SetWorldObjectVisible(visible: true);
		}
		if (m_HasForbidInput)
		{
			ForbidInput(isForbid: false);
		}
		ResumePriorityQueue();
		if (m_HasIgnoredSatiety)
		{
			SetIgnoreSatiety(ignore: false);
		}
		if (m_HasForbidLeaveMount)
		{
			InputManager.UnhookKey(EInputKeyType.EMainCallMount, LogMountEventHooked);
			m_HasForbidLeaveMount = false;
		}
		if (m_HasForbidMountRoulette)
		{
			SetNotAllowMountRoulette(forbid: false);
		}
		if (m_HasRiddenLocalMount)
		{
			AzurWorld.mountMgr.LeaveLocalMount(null, isForce: true);
			m_HasRiddenLocalMount = false;
		}
		InputManager.UnhookKey(EInputKeyType.EMainCallMount, LogMountEventHooked);
		Dispose();
	}

	private void SetFormationPetVisible(bool visible)
	{
		Dictionary<int, FormationHero> dictionary = AzurWorld.playerMgr?.myPlayerData?.formationHeroes;
		if (dictionary == null)
		{
			return;
		}
		foreach (FormationHero value in dictionary.Values)
		{
			if (value.petEntityId != 0)
			{
				AzurWorld.visbleMgr.SetEntityVisible(visible, value.petEntityId, EEntityHideSource.PlayableBusinessLogic);
			}
		}
	}

	private void Dispose()
	{
		m_EndFlag = false;
		m_GameGG = false;
		m_HasAnimRun = false;
		m_HasSetLoadingRange = false;
		m_HasHideWorldObjs = false;
		m_HasForbidInput = false;
		m_HasIgnoredSatiety = false;
		m_HasForbidLeaveMount = false;
		m_HasRiddenLocalMount = false;
		m_HasForbidMountRoulette = false;
		m_CurrentSpawnIndex = 1;
		m_IsGameStart = false;
		m_FirstPointIconShown = false;
		ClearRunCallbacks();
		m_ExistPoints.Clear();
	}

	private void ClearRunCallbacks()
	{
		for (int i = 0; i < m_TimerIds.Count; i++)
		{
			AzurWorld.Instance.worldTimer.Stop(m_TimerIds.get_Item(i));
		}
		m_TimerIds.Clear();
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnEndStoryStop);
		if (m_AirWall != null)
		{
			m_AirWall.OnEntityCreated -= OnAirWallCreated;
		}
		for (int j = 0; j < m_ExistPoints.Count; j++)
		{
			m_ExistPoints.get_Item(j).OnEntityCreated -= OnFirstCollectPointCreated;
		}
	}

	private void OnEntranceInteract(Flow f)
	{
		bool flag = noStartLimit.value;
		if (!AzurWorld.playerMgr.myPlayerUnit.GetComponent<MountComponent>().CheckCanMount() || AzurWorld.playerMgr.myPlayerData.CheckMyPlayerIsMountCD())
		{
			flag = false;
		}
		else if (!noStartLimit.value)
		{
			flag = !AzurWorld.mountMgr.GetIsRouletteEmpty();
		}
		if (flag)
		{
			m_OnStartLimitCheckSucceed.Call(f);
			return;
		}
		WorldAdapter.ShowFlyMsg(m_CheckStartFailedHintKey.value, isWordsKey: true);
		m_OnStartLimitCheckFailed.Call(f);
	}

	private void OnGameStart(Flow f)
	{
		if (m_IsGameStart)
		{
			return;
		}
		ClearRunCallbacks();
		m_EndFlag = false;
		m_GameGG = false;
		gameGG.value = false;
		endFlag.value = false;
		currentAmount.value = 0;
		remainAmount.value = 0;
		m_CurrentSpawnIndex = 1;
		m_FirstPointIconShown = false;
		m_IsGameStart = true;
		if (specifiedMountId.value > 0)
		{
			SetFormationPetVisible(visible: false);
		}
		m_ExistPoints.Clear();
		m_AllAccelerateObjs.Clear();
		m_ExistPoints = m_PlayableUnit.FindPlayableObjects("point");
		m_AllAccelerateObjs = m_PlayableUnit.FindPlayableObjects("acc");
		targetAmount.value = m_ExistPoints.Count;
		m_MaxSpawnIndex = 0;
		foreach (PlayableObject existPoint in m_ExistPoints)
		{
			if (existPoint.id > m_MaxSpawnIndex)
			{
				m_MaxSpawnIndex = existPoint.id;
			}
		}
		for (int i = 0; i < m_ExistPoints.Count; i++)
		{
			m_ExistPoints.get_Item(i).ResetForReplay();
		}
		for (int j = 0; j < m_AllAccelerateObjs.Count; j++)
		{
			m_AllAccelerateObjs.get_Item(j).ResetForReplay();
		}
		m_PlayableUnit.PreloadAll();
		ExtendLoadingRange();
		ForbidInput(isForbid: true);
		SetWorldObjectVisible(visible: false);
		if (!dontTransportOnStart.value)
		{
			TransportPlayer("start", ETransferType.Local, ETranslateLoadingType.NearNoBlack);
		}
		CreateNextGroup();
		CreateAllAccelerateObjects();
		m_AirWall = m_PlayableUnit.FindFirstPlayableObjectWithTag("wall");
		if (m_AirWall != null)
		{
			m_AirWall.CreateEntity();
			m_AirWall.OnEntityCreated -= OnAirWallCreated;
			m_AirWall.OnEntityCreated += OnAirWallCreated;
		}
		if (!noStartTimeLine.value)
		{
			PlayStartTimeline();
		}
		else
		{
			OnStartAnimEnd();
		}
	}

	private void OnStartAnimEnd()
	{
		if (!m_IsGameStart)
		{
			return;
		}
		int item = AzurWorld.Instance.worldTimer.Once(OnResetLoadingRange, 1f);
		m_TimerIds.Add(item);
		if (noStartLimit.value)
		{
			Macro.IsTemporarilyUnlockFly = true;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		}
		if (specifiedMountId.value > 0)
		{
			RideSpecifiedMount();
			SetNotAllowMountRoulette(forbid: true);
		}
		else
		{
			ulong equipMountId = AzurWorld.mountMgr.GetEquipMountId();
			AzurWorld.mountMgr.ReqRideMount(equipMountId);
		}
		BBParameter<bool> bBParameter = ignoreSatiety;
		if (bBParameter != null && bBParameter.value)
		{
			SetIgnoreSatiety(ignore: true);
		}
		if (specifiedMountId.value <= 0)
		{
			BBParameter<bool> bBParameter2 = notAllowLeaveMount;
			if (bBParameter2 == null || !bBParameter2.value)
			{
				goto IL_00e9;
			}
		}
		InputManager.HookKey(EInputKeyType.EMainCallMount, LogMountEventHooked);
		m_HasForbidLeaveMount = true;
		goto IL_00e9;
		IL_00e9:
		m_OnCountDown.Call(Flow.New);
		if (m_IsGameStart)
		{
			item = AzurWorld.Instance.worldTimer.Once(OnGameRealStart, 4f);
			m_TimerIds.Add(item);
		}
	}

	private void PlayStartTimeline()
	{
		UIManager.PausePriorityQueue();
		m_HasPausedPriorityQueue = true;
		CameraManager.SetUIVisibleByCameraCulling(b: false);
		m_HasAnimRun = true;
		if (!AzurWorld.WorldCameraMgr.PlayConfigCameraAnim(timelineId.value, 0f, 0f, OnStartTimelineEnd))
		{
			OnStartTimelineEnd();
		}
	}

	private void OnStartTimelineEnd()
	{
		if (m_HasAnimRun)
		{
			m_HasAnimRun = false;
			CameraManager.SetUIVisibleByCameraCulling(b: true);
			OnStartAnimEnd();
		}
	}

	private void StopStartTimeline()
	{
		if (m_HasAnimRun)
		{
			m_HasAnimRun = false;
			AzurWorld.WorldCameraMgr.StopCameraAnim(0f, WorldCameraConst.EBlendStyle.EaseInOut);
			CameraManager.SetUIVisibleByCameraCulling(b: true);
		}
	}

	private void ResumePriorityQueue()
	{
		if (m_HasPausedPriorityQueue)
		{
			m_HasPausedPriorityQueue = false;
			UIManager.ResumePriorityQueue();
		}
	}

	private void OnResetLoadingRange(float dt)
	{
		if (m_IsGameStart)
		{
			ResetLoadingRange();
		}
	}

	private void OnGameRealStart(float dt)
	{
		if (m_IsGameStart)
		{
			ForbidInput(isForbid: false);
			ShowAirWall(isActive: true);
			m_OnGameRealStart.Call(Flow.New);
			ResumePriorityQueue();
		}
	}

	private void OnTriggerCircle(Flow f)
	{
		if (!m_IsGameStart)
		{
			return;
		}
		PlayableObject playableObject = m_PlayableUnit.FindPlayableObject(m_TriggeredPointIndex.value);
		if (playableObject == null || !m_ExistPoints.Remove(playableObject))
		{
			return;
		}
		remainAmount.value--;
		currentAmount.value++;
		ShowScreenIcon(active: true, (m_ExistPoints.Count <= 0) ? null : m_ExistPoints.get_Item(0)?.entityHandle);
		m_OnAfterTriggerCircle.Call(f);
		if (CheckIfFinish())
		{
			if (endStoryId != null && endStoryId.value > 0)
			{
				AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Stop, OnEndStoryStop);
				InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(endStoryId.value);
			}
			else
			{
				OnGameWin();
			}
		}
		else if (remainAmount.value == 0)
		{
			CreateNextGroup();
		}
	}

	private bool CheckIfFinish()
	{
		if (m_EndFlag)
		{
			return false;
		}
		return currentAmount.value >= targetAmount.value;
	}

	private void OnGameWin()
	{
		m_GameGG = true;
		gameGG.value = true;
		m_EndFlag = true;
		OnGameEnd();
		CheckLeaveMountAndTransport(isWin: true);
		m_OnGameWin.Call(Flow.New);
	}

	private void OnTimeLimitExceed(Flow f)
	{
		OnGameEnd();
		m_OnGameFailed.Call(f);
	}

	private void OnGameRestart(Flow f)
	{
		OnGameEnd();
		CheckLeaveMountAndTransport(isWin: false);
	}

	private void OnGameEnd()
	{
		m_IsGameStart = false;
		ClearRunCallbacks();
		StopStartTimeline();
		ResetLoadingRange();
		if (m_HasForbidInput)
		{
			ForbidInput(isForbid: false);
		}
		ShowAirWall(isActive: false);
		m_AirWall?.DestroyInstance();
		SetWorldObjectVisible(visible: true);
		if (specifiedMountId.value > 0)
		{
			SetFormationPetVisible(visible: true);
		}
		if (noStartLimit.value)
		{
			Macro.IsTemporarilyUnlockFly = false;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		}
		if (m_HasForbidLeaveMount)
		{
			InputManager.UnhookKey(EInputKeyType.EMainCallMount, LogMountEventHooked);
			m_HasForbidLeaveMount = false;
		}
		ResumePriorityQueue();
	}

	private void CreateNextGroup()
	{
		int num = 0;
		while (m_CurrentSpawnIndex <= m_MaxSpawnIndex && num < countPerGroup.value)
		{
			PlayableObject playableObject = m_PlayableUnit.FindPlayableObject(m_CurrentSpawnIndex++);
			if (playableObject != null && string.Equals(playableObject.tag, "point"))
			{
				if (!m_FirstPointIconShown && num == 0)
				{
					m_FirstPointIconShown = true;
					playableObject.OnEntityCreated -= OnFirstCollectPointCreated;
					playableObject.OnEntityCreated += OnFirstCollectPointCreated;
				}
				playableObject.CreateEntity();
				remainAmount.value++;
				num++;
			}
		}
	}

	private void CreateAllAccelerateObjects()
	{
		for (int i = 0; i < m_AllAccelerateObjs.Count; i++)
		{
			m_AllAccelerateObjs.get_Item(i).CreateEntity();
		}
	}

	private void OnFirstCollectPointCreated(PlayableObject obj)
	{
		obj.OnEntityCreated -= OnFirstCollectPointCreated;
		ShowScreenIcon(active: true, obj.entityHandle);
	}

	private void ShowScreenIcon(bool active, EntityHandle entity)
	{
		if (active)
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(entity, ScreenUIDefine.EHideType.Time, duration.value);
		}
		else
		{
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entity.entity.data.entityId);
		}
	}

	private void SetIgnoreSatiety(bool ignore)
	{
		m_HasIgnoredSatiety |= ignore;
		Macro.IgnoreMountSatiety = ignore;
	}

	private void SetNotAllowMountRoulette(bool forbid)
	{
		m_HasForbidMountRoulette |= forbid;
		Macro.NotAllowMountRoulette = forbid;
		Macro.NotAllowMount = forbid;
	}

	private void ForbidInput(bool isForbid)
	{
		m_HasForbidInput |= isForbid;
		InputManager.ForbidInput(isForbid, InputManager.EForbidInputReason.QQSpeedGameStart);
	}

	private void ExtendLoadingRange()
	{
		List<Vector3> list = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		Vector3 item = EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.transform.position;
		list.Add(item);
		Singleton<BrgManager>.Get().ExtendLoadingRange(multiPositionsMode: false, 1, list);
		m_HasSetLoadingRange = true;
		list.Clear();
		AzurCollectionPool<List<Vector3>, Vector3>.Release(list);
	}

	private void ResetLoadingRange()
	{
		if (m_HasSetLoadingRange)
		{
			Singleton<BrgManager>.Get().ExtendLoadingRange(multiPositionsMode: false, 1);
			m_HasSetLoadingRange = false;
		}
	}

	private void SetWorldObjectVisible(bool visible)
	{
		m_HasHideWorldObjs |= !visible;
		foreach (EAOICheckType disableCheckType in m_DisableCheckTypes)
		{
			AzurWorld.AOI.SetCheckTypeDisable(!visible, disableCheckType, EAOIDisableType.ExceptIgnore, EAOIDisableReason.WorldPlayable);
		}
	}

	private void TransportPlayer(string targetObjectTag, ETransferType transferType = ETransferType.NetworkRequest, ETranslateLoadingType loadingType = ETranslateLoadingType.UIBlack)
	{
		int num = 0;
		if (targetObjectTag == "start")
		{
			num = startWorldBirthPosId?.value ?? 0;
		}
		else if (targetObjectTag == "end")
		{
			num = endWorldBirthPosId?.value ?? 0;
		}
		if (transferType == ETransferType.NetworkRequest && num != 0)
		{
			AzurWorld.proxyCenter.RequestTransfer(AzurWorld.proxyCenter.curWorldId, num, loadingType, isStuck: false, isKeepPlayable: true);
		}
		else
		{
			if (transferType != ETransferType.Local && num != 0)
			{
				return;
			}
			PlayableObject playableObject = m_PlayableUnit.FindFirstPlayableObjectWithTag(targetObjectTag);
			if (playableObject != null && EntityManager.ControllingEntity.entity is AliveEntity aliveEntity)
			{
				Vector3 worldPosition = playableObject.GetWorldPosition();
				float y = playableObject.Cfg.bornRot.eulerAngles.y;
				if (Vector3.Distance(aliveEntity.LogicPosition, worldPosition) > 32f)
				{
					AzurWorld.positionMgr.ClientTransferStartFlow(worldPosition, new Vector3(0f, y, 0f), loadingType);
					return;
				}
				aliveEntity.SafeSetPosition(playableObject.GetWorldPosition(), forceMovement: false, forceToGround: true);
				aliveEntity.SetRotation(playableObject.Cfg.bornRot);
			}
		}
	}

	private void CheckLeaveMountAndTransport(bool isWin)
	{
		if (autoLeaveMountOnFinish.value)
		{
			if (specifiedMountId == null || specifiedMountId.value == 0)
			{
				AzurWorld.mountMgr.ReqLeaveMount(isForce: true, (int errCode, object msgData) =>
				{
					OnLeaveMountSuccess(isWin);
				});
			}
			else if (specifiedMountId.value != 0)
			{
				bool isForce = !CheckCanLeaveLocalMountNormally();
				AzurWorld.mountMgr.LeaveLocalMount(() =>
				{
					OnLeaveMountSuccess(isWin);
				}, isForce);
			}
		}
		else
		{
			OnLeaveMountSuccess(isWin);
		}
		InputManager.UnhookKey(EInputKeyType.EMainCallMount, LogMountEventHooked);
		SetNotAllowMountRoulette(forbid: false);
	}

	private bool CheckCanLeaveLocalMountNormally()
	{
		AliveEntity aliveEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity()?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			return aliveEntity.state.GetCurrentStateType() == EFsmStateType.Ride;
		}
		return false;
	}

	private void OnLeaveMountSuccess(bool isWin)
	{
		if (transportOnFailOrRestart.value && !isWin)
		{
			TransportPlayer("start", ETransferType.NetworkRequest, loadingUIType);
		}
		if (isWin && transportOnWin.value)
		{
			TransportPlayer("end", ETransferType.NetworkRequest, loadingUIType);
		}
	}

	private void RideSpecifiedMount()
	{
		int value = specifiedMountId.value;
		CreateFakeMount(value);
	}

	private void CreateFakeMount(int configId)
	{
		AzurWorld.mountMgr.RideLocalMount(configId);
		m_HasRiddenLocalMount = true;
	}

	private void OnAirWallCreated(PlayableObject obj)
	{
		ShowAirWall(isActive: false);
	}

	private void ShowAirWall(bool isActive)
	{
		if (m_AirWall?.entityHandle?.entity != null)
		{
			AzurWorld.visbleMgr.SetEntityVisible(isActive, m_AirWall.entityHandle.entity.data.entityId, EEntityHideSource.Common);
		}
	}

	private void LogMountEventHooked(bool isPress)
	{
	}

	private void OnEndStoryStop(EFreedomDialogEvent id, VarList args)
	{
		if (args.GetInt(0) == endStoryId.value)
		{
			AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnEndStoryStop);
			OnGameWin();
		}
	}
}
