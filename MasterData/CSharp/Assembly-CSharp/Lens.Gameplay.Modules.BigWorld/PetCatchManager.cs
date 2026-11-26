using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Manager.Reward;
using Protocal.Cs;
using Protocal.ProtoID;
using ProximaWebSocketSharp;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchManager : BasePlay<EPetCatchEvent>
{
	public enum ECatchRejectReason
	{
		None,
		Summon,
		FierceOrStory,
		LevelOverLimit,
		HpAboveThreshold,
		SkillUncatchable,
		MythicalBeastCountLimit
	}

	public enum EStarshineCatchRejectReason
	{
		None,
		Color,
		Colorful
	}

	private PetCatchInstance m_instance;

	private List<int> m_PetcatchTimelineCacheList = new List<int>();

	private EventListHandler<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType> m_OnPetCatchEventHandler = new EventListHandler<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType>();

	public readonly Dictionary<ulong, SCPetHandbookReportRewardSync> m_PetHandBookInfoDic = new Dictionary<ulong, SCPetHandbookReportRewardSync>();

	private readonly Dictionary<EPetCatchInputInterceptType, string> InputInterceptLogInfo = new Dictionary<EPetCatchInputInterceptType, string>
	{
		{
			EPetCatchInputInterceptType.Input_Catch_System,
			"奇波捕获[拦截]: G快捷键被拦截 - Lua侧系统拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_Forbid,
			"奇波捕获[拦截]: G快捷键被拦截 - 蓝图功能禁用拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_SkillInput,
			"奇波捕获[拦截]: G快捷键被拦截 - 技能判断拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_NotHeroEntity,
			"奇波捕获[拦截]: G快捷键被拦截 - 没有主控角色拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_HeroEntityDead,
			"奇波捕获[拦截]: G快捷键被拦截 - 当前主控角色死亡过程中拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_IsInSwitch,
			"奇波捕获[拦截]: G快捷键被拦截 - 当前主控角色切换过程中拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_IsSwimming,
			"奇波捕获[拦截]: G快捷键被拦截 - 当前主控角色游泳状态中拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_HasMountData,
			"奇波捕获[拦截]: G快捷键被拦截 - 当前主控角色乘骑中拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_HasCameraEffectCount,
			"奇波捕获[拦截]: G快捷键被拦截 - 全局屏幕特效播放中拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_NotOnAnyGround,
			"奇波捕获[拦截]: G快捷键被拦截 - 没在地形上进行拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_CurCatchStateCatching,
			"奇波捕获[拦截]: 鼠标左键快捷键被拦截 - 处于捕捉流程中"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_InPetCatchNotSwitchHero,
			"奇波捕获[拦截]: 切人拦截 - 已经处于奇波捕获状态，禁止切人"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_InPetCatchInIsDorm,
			"奇波捕获[拦截]: G快捷键被拦截 - 当前主控角色在宿舍中拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_InMouseLock,
			"奇波捕获[拦截]: G快捷键被拦截 - 当前已唤出鼠标"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_InMultiPlayerCity,
			"奇波捕获[拦截]: G快捷键被拦截 - 多人主城下星结拦截"
		},
		{
			EPetCatchInputInterceptType.Input_Catch_PetPuzzleDoing,
			"奇波捕获[拦截]: G快捷键被拦截 - 解谜技能进行中拦截"
		}
	};

	public static bool UseRealTimePetCatch = false;

	private RealTimePetCatchInstance m_realTimeInstance;

	private IRealTimePetCatchPerformance m_RealTimeInstancePerformance;

	private readonly Dictionary<ulong, RealTimePendingCatchInfo> m_realTimePendingCatchDict = new Dictionary<ulong, RealTimePendingCatchInfo>();

	private readonly HashSet<ulong> m_realTimePendingPlayOverSet = new HashSet<ulong>();

	private bool m_IsPlayOverReconnectListenerRegistered;

	private readonly Dictionary<int, ulong> m_realTimeEntityToPetGuidDict = new Dictionary<int, ulong>();

	private Dictionary<int, float> m_MonsterSuccessRateCache = new Dictionary<int, float>();

	private readonly Dictionary<(ulong, uint), uint> m_serverCatchProbabilityDict = new Dictionary<(ulong, uint), uint>();

	private Action<int, EPetCatchPerformanceEventType> m_screenGuideEventHandler;

	private readonly Dictionary<int, bool> m_performSuccessCache = new Dictionary<int, bool>();

	private readonly Dictionary<int, ulong> m_performEndTarIdCache = new Dictionary<int, ulong>();

	private readonly List<IRealTimeCatchLifecycleListener> m_realTimeCatchLifecycleListeners = new List<IRealTimeCatchLifecycleListener>();

	private readonly HashSet<EntityHandle> m_performingTargets = new HashSet<EntityHandle>();

	private readonly HashSet<int> m_frozenMonsters = new HashSet<int>();

	private const int PerformInvincibleElementId = 600080;

	private const uint LowestBallId = 1000001u;

	private static readonly HashSet<int> s_petCatchInterruptMutexIds = new HashSet<int> { 10001, 10002, 10003, 10007 };

	private const int PetCatchSystemId = 502;

	private readonly Dictionary<ulong, CatchCacheData> m_catchCacheDict = new Dictionary<ulong, CatchCacheData>();

	private const int CatchForceCurrencyId = 22;

	private static int m_increaseParam;

	private static int m_petCatchReduceParam;

	public string EnterPetCatchSound = "Play_SFX_System_QiboCatching_Intro";

	public string LaunchCatchCardSound = "Play_SFX_System_QiboCatching_Card_Launch";

	public string CloverAppearSound = "Play_SFX_System_QiboCatching_Flower_Open";

	public string CloverFillSuccessSound = "Play_SFX_System_QiboCatching_Flower_Filled_Succeeded";

	public string CloverFillFailSound = "Play_SFX_System_QiboCatching_Flower_Filled_Break";

	public string CloverFillFullSound = "Play_SFX_System_QiboCatching_Flower_Full";

	public string FinishCatchDropSound = "Play_SFX_System_QiboCatching_Completed";

	public string FinishCatchFailSound = "Play_SFX_System_QiboCatching_Failed";

	public string SwitchCardSound = "Play_SFX_System_QiboCatching_Card_Switch";

	public string SwitchPageSound = "Play_SFX_System_QiboCatching_Card_NextPage";

	public string HasAimTargetSound = "Play_SFX_System_QiboCatching_Card_Locking";

	public bool IsRealTimePetCatchActive
	{
		get
		{
			if (m_realTimeInstance != null)
			{
				return m_realTimeInstance.IsActive;
			}
			return false;
		}
	}

	public uint RealTimeBallId { get; set; }

	public int RealTimeBallType { get; set; }

	private PetCatchInstance GetPetCatchInstance()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return null;
		}
		if (controllingEntity.GetEntity<HeroEntity>()?.data == null)
		{
			return null;
		}
		InitShowParam();
		if (m_instance == null)
		{
			m_instance = new PetCatchInstance();
			m_instance.ReadLocalSave();
		}
		return m_instance;
	}

	public void RegisterPetCatchEventHandler(Action<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType> action)
	{
		m_OnPetCatchEventHandler.Add(action);
	}

	public void RemovePetCatchEventHandler(Action<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType> action)
	{
		m_OnPetCatchEventHandler.Remove(action);
	}

	public void TriggerPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		m_OnPetCatchEventHandler.Invoke(entity, catchEventType, catchtTimelineEvent);
		if (catchEventType == EPetCatchEventType.Catch_SelectBallChange)
		{
			Dispatch(EPetCatchEvent.CatchBallChange);
		}
	}

	public void ClearPetCatchEventHandler()
	{
		m_OnPetCatchEventHandler.Clear();
	}

	public void ExitSinglePetCatch(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.ExitPetCatch();
	}

	[BlackList]
	public void SingleReceivePetCatch(bool success, float randRate, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SingleReceivePetCatch(success, randRate);
	}

	public void SingleSendPetCatch(OnNetMsgCallback callback = null, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SingleSendPetCatch(callback);
	}

	[BlackList]
	public void PlayEnterMultipleCatchTimeline(EntityHandle controllingEntity)
	{
		GetPetCatchInstance()?.PlayEnterMultipleCatchTimeline();
	}

	[BlackList]
	public void ExitMultiplePetCatch(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.ExitMultiplePetCatch();
	}

	[BlackList]
	public void ExitMultiplePetCatchStep(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.ExitMultiplePetCatchStep();
	}

	[BlackList]
	public void MultipleReceivePetCatch(bool success, float randRate, long playerId, uint boolType, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.MultipleReceivePetCatch(success, randRate, playerId, boolType);
	}

	[BlackList]
	public void MultipleSendPetCatch(OnNetMsgCallback callback = null, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.MultipleSendPetCatch(callback);
	}

	[BlackList]
	public void SetAllNpcHeroCatchSucc(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SetAllNpcHeroCatchSucc();
	}

	[BlackList]
	public void TriggerCatchStepDownTimeExit()
	{
		GetPetCatchInstance()?.TriggerCatchStepDownTimeExit();
	}

	[BlackList]
	public void TriggerHeroCatchChange(EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent = EPetCatchTimelineEventType.None, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.TriggerHeroCatchChange(catchEventType, catchtTimelineEvent);
	}

	[BlackList]
	public PetCatchResultInfo GetPetCatchResultInfo(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetPetCatchResultInfo();
	}

	[BlackList]
	public void CheckPetCatchCameraSelectOnce(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.CheckSelectOnce();
	}

	[BlackList]
	public void CheckAndLoadCatchTimeline(bool isSimple, Action onTimelineLoadOver, EntityHandle heroEntityHandle)
	{
		BattleConfigData data = BattleConfigManager.Data;
		string text = (isSimple ? data.catchTimelinePathSimple : data.catchTimelinePath);
		int hashCode = text.GetHashCode();
		TimelineManager.StoreOne(heroEntityHandle, new TimelineStoreData
		{
			index = hashCode,
			count = 1,
			path = text,
			priority = EStreamLoadPriority.PriorityLow
		}, onTimelineLoadOver);
		if (!m_PetcatchTimelineCacheList.Contains(hashCode))
		{
			m_PetcatchTimelineCacheList.Add(hashCode);
		}
	}

	[BlackList]
	public void ClearPetCatchTimelineAsset(EntityHandle heroEntityHandle)
	{
		foreach (int petcatchTimelineCache in m_PetcatchTimelineCacheList)
		{
			TimelineManager.UnmarkReference(petcatchTimelineCache, heroEntityHandle.entity.data.entityId);
		}
		m_PetcatchTimelineCacheList.Clear();
	}

	public void ExecutePetCatchResultCallBack(EntityHandle controllingEntity)
	{
		GetPetCatchInstance()?.ExecutePetCatchResultCallBack();
	}

	[BlackList]
	public void ResetPetcatchData()
	{
		GetPetCatchInstance()?.OnReset();
	}

	[BlackList]
	public void TrySinglePetCatch()
	{
		GetPetCatchInstance()?.TriggerSinglePetCatchTimePause();
	}

	[BlackList]
	public void TryNestCoopPetCatch()
	{
		GetPetCatchInstance()?.TryEntryNestCoopPetCatch();
	}

	[BlackList]
	public void NotifyEnterCatch(List<CatchPetInfo> pets, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.NotifyEnterCatchState(pets);
	}

	[BlackList]
	public void NotifyEnterMsgReceive(List<CatchPetInfo> pets, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.NotifyEnterMsgReceive(pets);
	}

	[BlackList]
	public void ReceivePetInfoFromServer(List<CatchPetInfo> pets, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.ReceivePetInfoFromServer(pets);
	}

	[BlackList]
	public void TriggerInputPetCatch(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.NotifyLuaSendPetCatch();
	}

	[BlackList]
	public void PressPetCatch(int key = 0, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.PressPetCatch(key);
	}

	[BlackList]
	public int GetCatchBallType(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.CatchBallType ?? 0;
	}

	[BlackList]
	public void SetCurCatchPetGuid(ulong catchPetGuid, EntityHandle controllingEntity = null)
	{
		PetCatchInstance petCatchInstance = GetPetCatchInstance();
		if (petCatchInstance != null)
		{
			petCatchInstance.CurCatchPetGuid = catchPetGuid;
		}
	}

	public ulong GetCurCatchPetGuid(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.CurCatchPetGuid ?? 0;
	}

	public static int GetBallTypeByItemId(uint itemId)
	{
		(TDPetCatchitem, bool) petCatchItemByItemId = GetPetCatchItemByItemId(itemId);
		if (petCatchItemByItemId.Item2)
		{
			if (!(petCatchItemByItemId.Item1 != null) || petCatchItemByItemId.Item1.type <= 0)
			{
				return 0;
			}
			return petCatchItemByItemId.Item1.type;
		}
		return 0;
	}

	public static (TDPetCatchitem data, bool hasComonItem) GetPetCatchItemByItemId(uint itemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId);
		int key = 0;
		bool item = false;
		if (data != null)
		{
			key = data.subId;
			item = true;
		}
		return (data: TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(key), hasComonItem: item);
	}

	[BlackList]
	public bool IsFirstGetPetByEntityId(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
		if (entity2 == null || entity2.data == null || entity2.data.config == null)
		{
			return false;
		}
		int basePetId = entity2.data.config.GetBasePetId();
		if (basePetId <= 0)
		{
			return false;
		}
		return WorldAdapter.IsFirstGetPetByPetId(basePetId);
	}

	[BlackList]
	public bool CheckCurCatchPetGuidIsValid(EntityHandle controllingEntity = null)
	{
		PetCatchInstance petCatchInstance = GetPetCatchInstance();
		if (petCatchInstance == null)
		{
			return false;
		}
		return petCatchInstance.CurCatchPetGuid != 0;
	}

	public void SetBattleCatchBall(int ballType, uint ballId, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SetBattleCatchBall(ballType, ballId);
	}

	[BlackList]
	public void SetFractalPetCatch(bool value, EntityHandle controllingEntity = null)
	{
		if (UseRealTimePetCatch)
		{
			GetRealTimePetCatchInstance()?.SetFractalPetCatch(value);
		}
		else
		{
			GetPetCatchInstance()?.SetFractalPetCatch(value);
		}
	}

	[BlackList]
	public bool IsFrameTaskPetCatchSnapShotDone(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.IsFrameTaskPetCatchSnapShotDone() ?? false;
	}

	[BlackList]
	public bool IsPlayerInPetCatchState(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.IsPlayerInPetCatchState() ?? false;
	}

	public bool CheckInCatchPerform(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.CheckInCatchPerform() ?? false;
	}

	public bool CheckStartCatchInputValid(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.CheckStartCatchInputValid() ?? false;
	}

	public void CloseCatchResultUI(EntityHandle controllingEntity = null)
	{
		if (UseRealTimePetCatch)
		{
			m_RealTimeInstancePerformance?.OnCloseCatchResultUI();
		}
		GetPetCatchInstance()?.CloseCatchResultUI();
	}

	public bool IsSinglePetCatch(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.IsSinglePetCatch() ?? false;
	}

	public bool IsInPetCatchState(EntityHandle controllingEntity = null)
	{
		PetCatchInstance petCatchInstance = GetPetCatchInstance();
		if (petCatchInstance == null)
		{
			return false;
		}
		return petCatchInstance.GetPetCatchOperType() != EPetCatchOperType.None;
	}

	public bool IsNestCoopPetCatch(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.IsNestCoopPetCatch() ?? false;
	}

	public bool CheckMultipleMainHeroCatchSucc(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.CheckMultipleMainHeroCatchSucc() ?? false;
	}

	public void RefreshReconnect()
	{
		GetPetCatchInstance()?.RefreshReconnect();
	}

	[BlackList]
	public void SetPetcatchMoveInputMode(EPetcatchMoveInputMode mode)
	{
		GetPetCatchInstance()?.SetPetcatchMoveInputMode(mode);
	}

	protected override void OnCreate()
	{
		UseRealTimePetCatch = TDGameTable.QueryBool(ConstType.PET_CATCH_REAL_TIME_ENABLE);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
	}

	protected override void OnDispose()
	{
		if (m_instance != null)
		{
			m_instance.OnReset();
			m_instance = null;
		}
		OnDisposeRealTime();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
		ClearPetCatchEventHandler();
		m_PetHandBookInfoDic.Clear();
	}

	internal void OnPetHandbook(SCPetHandbookReportRewardSync item)
	{
		if (item != null)
		{
			m_PetHandBookInfoDic.TryAdd(item.petGuid, item);
			_ = $"PetCatchManager OnPetHand petId:{item.petId},petGuid:{item.petGuid},reportRewardTimes:{item.reportRewardTimes}";
		}
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		ExitSinglePetCatch();
		PetCatchInstance petCatchInstance = GetPetCatchInstance();
		if (petCatchInstance != null)
		{
			petCatchInstance.CurCatchPetGuid = 0uL;
			OnFlowOverRealTime();
		}
	}

	[BlackList]
	public void PrintInputInterceptLogInfo(EPetCatchInputInterceptType type)
	{
		if (type != EPetCatchInputInterceptType.None)
		{
			InputInterceptLogInfo.TryGetValue(type, out var value);
			if (!value.IsNullOrEmpty())
			{
				MJLog.LogImportant(value, ELogModule.PetCatch);
			}
		}
	}

	public void OnSelectMonsterStart(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.OnSelectMonsterStart();
	}

	public void OnSelectMonsterEnd(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.OnSelectMonsterEnd();
	}

	public List<EntityHandle> GetCanCatchMonsterList(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetCanCatchMonsterList();
	}

	public List<EntityHandle> GetSelectMonsterList(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetSelectMonsterList();
	}

	public int GetCanCatchMonstersCount(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetCanCatchMonsterList().Count ?? 0;
	}

	public int GetCatchCurSelectIndex(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetCatchCurSelectIndex() ?? (-1);
	}

	public void ClearCanCatchMonster(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.ClearCanCatchMonster();
	}

	public int GetCatchMonsterIndex(EntityHandle monsterEntity, EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetCatchMonsterIndex(monsterEntity) ?? (-1);
	}

	public bool SelectMonsterIsRage(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.SelectMonsterIsRage() ?? false;
	}

	public bool LevelCanMatch(EntityHandle monsterHandle, EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.LevelCanMatch(monsterHandle) ?? false;
	}

	public MonsterData.ECatchType GetSelectedMonsterCatchableType(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetSelectedMonsterCatchableType() ?? MonsterData.ECatchType.None;
	}

	public bool IsInScreen(EntityHandle monsterEntity, EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.IsInScreen(monsterEntity) ?? false;
	}

	public void SwitchMonsterHud(bool show, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SwitchMonsterHud(show);
	}

	public void LeftSelect(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.LeftSelect();
	}

	public void RightSelect(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.RightSelect();
	}

	public int GetLeftIndex(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetLeftIndex() ?? (-1);
	}

	public int GetRightIndex(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetRightIndex() ?? (-1);
	}

	public void SelectMonster(EntityHandle monsterEntity, bool cameraLock = true, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SelectMonster(monsterEntity, cameraLock);
	}

	public void SelectMonsterIdx(int index, bool cameraLock = true, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SelectMonsterIdx(index, cameraLock);
	}

	public void SetPetCatchSelectNull(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SetPetCatchSelectNull();
	}

	public void AddCanCatchMonster(EntityHandle monsterEntity, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.AddCanCatchMonster(monsterEntity);
	}

	public void RemoveCanCatchMonster(EntityHandle monsterEntity, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.RemoveCanCatchMonster(monsterEntity);
	}

	public bool CanMonsterBeCatch(EntityHandle monster, EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.CanMonsterBeCatch(monster) ?? false;
	}

	public void SortLeftAndRight(EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SortLeftAndRight();
	}

	public List<EntityHandle> GetLeftMonsterList(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetLeftMonsterList();
	}

	public List<EntityHandle> GetRightMonsterList(EntityHandle controllingEntity = null)
	{
		return GetPetCatchInstance()?.GetRightMonsterList();
	}

	public void SetMonsterBreakCatch(EntityHandle monsterEntity, EntityHandle controllingEntity = null)
	{
		GetPetCatchInstance()?.SetMonsterBreakCatch(monsterEntity);
	}

	public bool HasMythicalBeastPetCatchCount(MonsterData.ECatchType catchType)
	{
		if (catchType != MonsterData.ECatchType.God)
		{
			return true;
		}
		int t = 2001;
		return LuaShitManager.GetTable("L_ItemTplManager").DoFunc<int, int, int>("getItemNum", 10, t) > 0;
	}

	public static bool IsCurrentScenePetCatchAllowed()
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (data.featureBlockList == null)
		{
			return true;
		}
		for (int i = 0; i < data.featureBlockList.Count; i++)
		{
			if (data.featureBlockList.get_Item(i) == 502)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsPetCatchInterruptPlayableId(int playableId)
	{
		PlayableUnit playableUnit = AzurWorld.PlayableUnitMgr?.GetUnit(playableId);
		if (playableUnit == null)
		{
			return false;
		}
		return s_petCatchInterruptMutexIds.Contains(playableUnit.playableTypeConfig.functionMutexId);
	}

	public static bool IsRunningPetCatchInterruptPlayable()
	{
		PlayableUnitManager playableUnitMgr = AzurWorld.PlayableUnitMgr;
		if (playableUnitMgr == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, PlayableUnit> runningPlayableUnit in playableUnitMgr.RunningPlayableUnits)
		{
			if (runningPlayableUnit.Value != null && s_petCatchInterruptMutexIds.Contains(runningPlayableUnit.Value.playableTypeConfig.functionMutexId))
			{
				return true;
			}
		}
		return false;
	}

	public void CacheMonsterSuccessRate(int monsterEntityId, float successRate)
	{
		m_MonsterSuccessRateCache.set_Item(monsterEntityId, successRate);
	}

	public float GetCachedMonsterSuccessRate(int monsterEntityId)
	{
		if (!m_MonsterSuccessRateCache.TryGetValue(monsterEntityId, out var value))
		{
			return 0f;
		}
		return value;
	}

	public static bool TryGetFixedCatchSuccessRate(int ballType, out float successRate)
	{
		successRate = 0f;
		if (ballType <= 0)
		{
			return false;
		}
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(ballType);
		if (petCatchitem == null || !petCatchitem.isFixed)
		{
			return false;
		}
		successRate = (float)Mathf.Clamp(petCatchitem.fixedValue, 0, 10000) / 100f;
		return true;
	}

	public void RemoveCachedMonsterSuccessRate(int monsterEntityId)
	{
		m_MonsterSuccessRateCache.Remove(monsterEntityId);
	}

	public void RegisterRealTimeCatchLifecycleListener(IRealTimeCatchLifecycleListener listener)
	{
		if (listener != null && !m_realTimeCatchLifecycleListeners.Contains(listener))
		{
			m_realTimeCatchLifecycleListeners.Add(listener);
		}
	}

	public void UnregisterRealTimeCatchLifecycleListener(IRealTimeCatchLifecycleListener listener)
	{
		m_realTimeCatchLifecycleListeners.Remove(listener);
	}

	private void NotifyCatchHit(int entityId, ulong targetUuid)
	{
		for (int i = 0; i < m_realTimeCatchLifecycleListeners.Count; i++)
		{
			m_realTimeCatchLifecycleListeners.get_Item(i).OnCatchHit(entityId, targetUuid);
		}
	}

	private void NotifyCatchResult(int entityId, bool success)
	{
		for (int i = 0; i < m_realTimeCatchLifecycleListeners.Count; i++)
		{
			m_realTimeCatchLifecycleListeners.get_Item(i).OnCatchResult(entityId, success);
		}
	}

	private void NotifyCatchNetworkError(int entityId)
	{
		for (int i = 0; i < m_realTimeCatchLifecycleListeners.Count; i++)
		{
			m_realTimeCatchLifecycleListeners.get_Item(i).OnCatchNetworkError(entityId);
		}
	}

	private void NotifyPerformEnd(int entityId)
	{
		for (int i = 0; i < m_realTimeCatchLifecycleListeners.Count; i++)
		{
			m_realTimeCatchLifecycleListeners.get_Item(i).OnPerformEnd(entityId);
		}
	}

	private void NotifyRealTimeDispose()
	{
		for (int i = 0; i < m_realTimeCatchLifecycleListeners.Count; i++)
		{
			m_realTimeCatchLifecycleListeners.get_Item(i).OnRealTimeDispose();
		}
	}

	private void NotifyRealTimeFlowOver()
	{
		for (int i = 0; i < m_realTimeCatchLifecycleListeners.Count; i++)
		{
			m_realTimeCatchLifecycleListeners.get_Item(i).OnRealTimeFlowOver();
		}
	}

	private void RegisterPerformanceEventHandler(Action<int, EPetCatchPerformanceEventType> handler)
	{
		m_screenGuideEventHandler = (Action<int, EPetCatchPerformanceEventType>)Delegate.Combine(m_screenGuideEventHandler, handler);
	}

	private void RemovePerformanceEventHandler(Action<int, EPetCatchPerformanceEventType> handler)
	{
		m_screenGuideEventHandler = (Action<int, EPetCatchPerformanceEventType>)Delegate.Remove(m_screenGuideEventHandler, handler);
	}

	public void TriggerPerformanceEvent(int entityId, EPetCatchPerformanceEventType eventType)
	{
		m_screenGuideEventHandler?.Invoke(entityId, eventType);
	}

	[BlackList]
	public void NotifyCardChanged(int ballType)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return;
		}
		using RealTimeCatchCardChangedArgs realTimeCatchCardChangedArgs = ClassManager.Get<RealTimeCatchCardChangedArgs>();
		realTimeCatchCardChangedArgs.ballType = ballType;
		realTimeCatchCardChangedArgs.catchBallId = GetCurrentCatchBallId();
		controllingEntity.entity.Transmit(ETransmitType.RealTimeCatchCardChanged, realTimeCatchCardChangedArgs);
	}

	[BlackList]
	public EBulletHitResult OnBulletHitMonster(EntityHandle target, int ballType, uint catchKey)
	{
		EEntityAliveState? eEntityAliveState = target.GetEntity<MonsterEntity>()?.data?.aliveState;
		bool flag;
		if (eEntityAliveState.HasValue)
		{
			EEntityAliveState valueOrDefault = eEntityAliveState.GetValueOrDefault();
			if ((uint)(valueOrDefault - 2) <= 1u)
			{
				flag = true;
				goto IL_0058;
			}
		}
		flag = false;
		goto IL_0058;
		IL_0058:
		if (flag)
		{
			return EBulletHitResult.Ignore;
		}
		bool isBounce = false;
		bool isIgnore = false;
		target.GetElementCatchResult(ref isBounce, ref isIgnore);
		if (isIgnore)
		{
			return EBulletHitResult.Ignore;
		}
		if (isBounce)
		{
			return EBulletHitResult.Bounce;
		}
		if (IsTargetPerforming(target))
		{
			return EBulletHitResult.Ignore;
		}
		MonsterData monsterData = target.GetEntity<MonsterEntity>()?.data;
		if (monsterData == null)
		{
			return EBulletHitResult.Ignore;
		}
		ECatchRejectReason eCatchRejectReason = CheckCatchRejectReason(monsterData);
		if (eCatchRejectReason == ECatchRejectReason.Summon)
		{
			return EBulletHitResult.Bounce;
		}
		EnemyGroupUnit belongGroup = monsterData.BelongGroup;
		if (belongGroup != null && belongGroup.CurrentEnemyState == EWorldEnemyState.World)
		{
			int battleRadius = belongGroup.Config.battleRadius;
			if (battleRadius > 0)
			{
				AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
				float num = Mathf.Max(1f, (float)battleRadius - 10f);
				if (aliveEntity == null || !(Vector3.Distance(aliveEntity.data.transform.position, belongGroup.GroupCenter) <= num))
				{
					return EBulletHitResult.Ignore;
				}
			}
			WorldHelper.RequestEnterBattle(belongGroup.FightSetInfo, AzurWorld.playerMgr.myPlayerData.FightSetInfo);
		}
		if (eCatchRejectReason != ECatchRejectReason.None)
		{
			return EBulletHitResult.Bounce;
		}
		if (CheckStarshineCatchRejectReason(monsterData, ballType) != EStarshineCatchRejectReason.None)
		{
			return EBulletHitResult.Bounce;
		}
		if (!SendRealTimeCatchPet(target, ballType, catchKey))
		{
			return EBulletHitResult.Bounce;
		}
		MonsterEntity entity = target.GetEntity<MonsterEntity>();
		if (entity != null)
		{
			entity.PauseAI();
			entity.StopMove();
			entity.data.characterControlProperty.EnableMovement(enable: false);
			if (m_frozenMonsters.Add(monsterData.entityId))
			{
				entity.data.controlProperty.SetCanMove(canMove: false);
			}
			if (entity.worldData?.navMeshAgent != null)
			{
				entity.worldData.navMeshAgent.enabled = false;
			}
			if (entity.model is ICollider collider)
			{
				collider.ActiveAllCollider(isActive: false);
			}
			entity.GetSystem<HudSystem>()?.SetVisible(isShow: false, WorldHudDefine.EHudHideReason.PetCatch);
			FloatingBarManager.SetFloatingBarVisible(monsterData.entityId, visible: false);
			AliveElementSystem.InjectElement(600080, 0, monsterData.entityId, monsterData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
				source_id = 17L,
				opTime = (ulong)TimeUtility.NowMillisecond
			}, null, 0, null, 0, 0uL);
		}
		MarkPerforming(target);
		float successRate = CalcMonsterCatchSuccessRate(monsterData, ballType);
		CacheMonsterSuccessRate(monsterData.entityId, successRate);
		m_realTimePendingCatchDict.set_Item(monsterData.UUID, new RealTimePendingCatchInfo
		{
			m_entityId = monsterData.entityId,
			m_ballType = ballType
		});
		NotifyCatchHit(monsterData.entityId, monsterData.UUID);
		m_RealTimeInstancePerformance?.TriggerLocalHit(target, ballType);
		return EBulletHitResult.Accept;
	}

	public static ECatchRejectReason CheckCatchRejectReason(MonsterData monsterData)
	{
		if (monsterData == null)
		{
			return ECatchRejectReason.None;
		}
		if (monsterData.CatchType == MonsterData.ECatchType.FierceMonster || monsterData.CatchType == MonsterData.ECatchType.StoryEnemy)
		{
			return ECatchRejectReason.FierceOrStory;
		}
		if (monsterData.summonProperty.IsSummon())
		{
			return ECatchRejectReason.Summon;
		}
		if (monsterData.CatchType == MonsterData.ECatchType.God && !AzurWorld.PetCatchManagerMgr.HasMythicalBeastPetCatchCount(monsterData.CatchType))
		{
			return ECatchRejectReason.MythicalBeastCountLimit;
		}
		if (IsMonsterLevelOverLimit(monsterData))
		{
			return ECatchRejectReason.LevelOverLimit;
		}
		if (monsterData.config.catchHp > 0 && Mathf.Clamp01(monsterData.GetTotalHp() / monsterData.GetTotalMaxHp()) * 10000f > (float)monsterData.config.catchHp)
		{
			return ECatchRejectReason.HpAboveThreshold;
		}
		if (monsterData.catchProperty != null && !monsterData.catchProperty.skillCatchCatch)
		{
			return ECatchRejectReason.SkillUncatchable;
		}
		return ECatchRejectReason.None;
	}

	public static bool ShouldShowCatchRejectHud(ECatchRejectReason reason)
	{
		return false;
	}

	public static EStarshineCatchRejectReason CheckStarshineCatchRejectReason(MonsterData monsterData, int ballType)
	{
		if (monsterData == null || ballType != 10)
		{
			return EStarshineCatchRejectReason.None;
		}
		switch (monsterData.SpecialTypeParam)
		{
		case EMonsterSpecialType.Color:
		case EMonsterSpecialType.FlashAndColor:
			return EStarshineCatchRejectReason.Color;
		case EMonsterSpecialType.Colorful:
		case EMonsterSpecialType.FlashAndColorful:
			return EStarshineCatchRejectReason.Colorful;
		default:
			return EStarshineCatchRejectReason.None;
		}
	}

	public static bool TryGetAimedRejectReason(MonsterData monsterData, out ECatchRejectReason reason)
	{
		reason = ECatchRejectReason.None;
		if (monsterData == null)
		{
			return false;
		}
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null || !realTimePetCatchInstance.IsActive)
		{
			return false;
		}
		EntityHandle aimedMonster = realTimePetCatchInstance.AimedMonster;
		if (aimedMonster == null || !aimedMonster.IsValid())
		{
			return false;
		}
		MonsterData monsterData2 = aimedMonster.GetEntity<MonsterEntity>()?.data;
		if (monsterData2 == null || monsterData2.entityId != monsterData.entityId)
		{
			return false;
		}
		reason = CheckCatchRejectReason(monsterData);
		return ShouldShowCatchRejectHud(reason);
	}

	public static bool IsMonsterLevelOverLimit(MonsterData monsterData)
	{
		if (monsterData == null)
		{
			return false;
		}
		int num = (int)AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(22);
		int num2 = monsterData.level - num;
		EMonsterType enemyType = (EMonsterType)monsterData.config.enemyType;
		int num3 = 16;
		TDGame data = TDGameTable.GetData("STARLINK_POWER_KIBO_DELTA_LEVEL");
		if (data != null)
		{
			IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(data);
			num3 = ((readOnlyList == null || readOnlyList.Count < 3) ? (enemyType switch
			{
				EMonsterType.Normal => 16, 
				EMonsterType.Elite => 11, 
				EMonsterType.BOSS => 9, 
				_ => 16, 
			}) : (enemyType switch
			{
				EMonsterType.Normal => readOnlyList.get_Item(0), 
				EMonsterType.Elite => readOnlyList.get_Item(1), 
				EMonsterType.BOSS => readOnlyList.get_Item(2), 
				_ => readOnlyList.get_Item(0), 
			}));
		}
		else
		{
			num3 = enemyType switch
			{
				EMonsterType.Normal => 16, 
				EMonsterType.Elite => 11, 
				EMonsterType.BOSS => 9, 
				_ => 16, 
			};
		}
		if (num2 >= num3)
		{
			return true;
		}
		return false;
	}

	[BlackList]
	public void SendBackCatchCard(int ballType, uint catchKey)
	{
		CSCatchPetCard cSCatchPetCard = ProtoFactory.Get<CSCatchPetCard>();
		cSCatchPetCard.catchKey = catchKey;
		cSCatchPetCard.itemId = GetItemIdByBallType(ballType);
		cSCatchPetCard.isCreate = false;
		NetManager.SendMessage(CSProtoIDType.CSProtoCatchPetCard, cSCatchPetCard, (int err, object rsp) =>
		{
			SCCatchPetCard sCCatchPetCard = rsp as SCCatchPetCard;
			if (err == 0 && sCCatchPetCard != null)
			{
				ShowCatchCardRefundFlyMsg(sCCatchPetCard.itemId);
			}
		});
	}

	[BlackList]
	public void ShowCatchCardRefundFlyMsg(uint itemId)
	{
		if (itemId != 0)
		{
			RewardShowBundle rewardShowBundle = new RewardShowBundle();
			rewardShowBundle.rewardShowType = 1;
			rewardShowBundle.rewardShowTypeSpecified = true;
			rewardShowBundle.ignoreQueueCheck = false;
			rewardShowBundle.ConstructOne(0uL, (int)itemId, 1, 3);
			AzurWorld.RewardManager?.ShowReward(rewardShowBundle, isOne: false, null);
		}
	}

	[BlackList]
	public void SendCreateCatchBullet(int ballType, ulong clientParam)
	{
		CSCatchPetCard cSCatchPetCard = ProtoFactory.Get<CSCatchPetCard>();
		cSCatchPetCard.clientParam = clientParam;
		cSCatchPetCard.itemId = GetItemIdByBallType(ballType);
		cSCatchPetCard.isCreate = true;
		NetManager.SendMessage(CSProtoIDType.CSProtoCatchPetCard, cSCatchPetCard, (int err, object rsp) =>
		{
			SCCatchPetCard sCCatchPetCard = rsp as SCCatchPetCard;
			if (err != 0 || sCCatchPetCard == null)
			{
				EntityManager.OnServerCatchCreate(clientParam, 0u, isSurcess: false);
			}
			else
			{
				EntityManager.OnServerCatchCreate(sCCatchPetCard.clientParam, sCCatchPetCard.catchKey, isSurcess: true);
			}
		});
	}

	private bool SendRealTimeCatchPet(EntityHandle target, int ballType, uint catchKey)
	{
		if (target == null || !target.IsValid())
		{
			return false;
		}
		MonsterEntity entity = target.GetEntity<MonsterEntity>();
		if (entity == null)
		{
			return false;
		}
		MonsterData data = entity.data;
		if (data == null)
		{
			return false;
		}
		if (catchKey == 0)
		{
			return false;
		}
		uint itemIdByBallType = GetItemIdByBallType(ballType);
		if (itemIdByBallType == 0)
		{
			return false;
		}
		if (Macro.IsBattleSimulator)
		{
			OnRealTimeCatchResult(data.UUID, success: true, 100f, 0uL);
			data.BelongUnit?.RemoveEnemy();
			EntityManager.RemoveEntityWithEntityId(data.entityId);
			return true;
		}
		EntityPosition entityPosition = ProtoFactory.Get<EntityPosition>();
		entityPosition.x = data.transform.position.x;
		entityPosition.y = data.transform.position.y;
		entityPosition.z = data.transform.position.z;
		CSCatchPet cSCatchPet = ProtoFactory.Get<CSCatchPet>();
		cSCatchPet.tarId = data.UUID;
		cSCatchPet.itemId = itemIdByBallType;
		cSCatchPet.dayWeather = (uint)GameTime.GetServerPeriod();
		cSCatchPet.position = entityPosition;
		cSCatchPet.catchKey = catchKey;
		(EntityManager.ControllingEntity?.entity as AliveEntity)?.moveNetwork?.MarkDirty();
		ServiceProxy.Instance.Get<StateUpdateService>().OnUpdate(0f);
		ulong catchUUID = data.UUID;
		NetManager.SendMessage(CSProtoIDType.CSProtoCatchPet, cSCatchPet, (int err, object obj) =>
		{
			if (err != 0)
			{
				OnRealTimeCatchNetworkError(catchUUID);
			}
		});
		return true;
	}

	private float CalcMonsterCatchSuccessRate(MonsterData monsterData, int ballType)
	{
		if (TryGetFixedCatchSuccessRate(ballType, out var successRate))
		{
			return successRate;
		}
		if (monsterData != null && TryGetServerCatchProbability(monsterData.UUID, ballType, out var ratePercent))
		{
			return ratePercent;
		}
		if (ballType == 0)
		{
			return 0f;
		}
		if (monsterData?.catchProperty == null)
		{
			return 0f;
		}
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(ballType);
		if (petCatchitem == null)
		{
			return 0f;
		}
		int foodItemBuffFortuneVal = GetFoodItemBuffFortuneVal();
		return PetCatchUtility.GetCatchSucessPer(petCatchitem, monsterData.catchProperty.catchModulus, monsterData.catchProperty.catchRadianModulus, monsterData, foodItemBuffFortuneVal);
	}

	public uint GetItemIdByBallType(int ballType)
	{
		if (ballType <= 0)
		{
			return 0u;
		}
		foreach (KeyValuePair<int, TDCommonItem> item in TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance())
		{
			if (item.Value.type == 410 && item.Value.subId == ballType)
			{
				return (uint)item.Key;
			}
		}
		return 0u;
	}

	private int GetFoodItemBuffFortuneVal()
	{
		return StarLinkMealUtility.GetFoodItemBuffFortuneVal("STAR_LINK_UI_QUICK_USE_MEAL_LUCKY");
	}

	public void SendCatchPetProbability(int ballType, ulong targetUuid)
	{
		if (ballType <= 0 || targetUuid == 0L)
		{
			return;
		}
		uint itemIdByBallType = GetItemIdByBallType(ballType);
		if (itemIdByBallType != 0)
		{
			CSCatchPetProbability cSCatchPetProbability = ProtoFactory.Get<CSCatchPetProbability>();
			cSCatchPetProbability.cardId = itemIdByBallType;
			cSCatchPetProbability.objId = targetUuid;
			string diagnostics = null;
			try
			{
				MonsterData monsterData = EntityManager.GetAliveEntityByUUID(targetUuid)?.GetEntity<MonsterEntity>()?.data;
				diagnostics = ((monsterData?.catchProperty != null) ? PetCatchUtility.GetCatchRateDiagnosticInfo(TDPetCatchitemTable.GetPetCatchitem(ballType), monsterData.catchProperty.catchModulus, monsterData.catchProperty.catchRadianModulus, monsterData, GetFoodItemBuffFortuneVal()) : "target_or_catch_property_missing");
			}
			catch (Exception)
			{
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoKiboCatchProbability, cSCatchPetProbability, (int err, object rsp) =>
			{
				SCCatchPetProbability result = rsp as SCCatchPetProbability;
				OnCatchPetProbabilityResponse(err, result, diagnostics);
			});
		}
	}

	private void OnCatchPetProbabilityResponse(int err, SCCatchPetProbability result, string diagnostics)
	{
		if (err != 0 || result == null)
		{
			return;
		}
		uint cardId = result.cardId;
		if (cardId != 0)
		{
			int ballTypeByItemId = GetBallTypeByItemId(cardId);
			uint num = (uint)Mathf.Clamp(result.probability, 0f, 10000f);
			if (ballTypeByItemId != 0 && result.objId != 0L)
			{
				m_serverCatchProbabilityDict.set_Item((result.objId, cardId), num);
				m_realTimeInstance?.OnServerCatchProbabilityUpdated(result.objId, ballTypeByItemId, num);
			}
		}
	}

	public bool TryGetServerCatchProbability(ulong targetUuid, int ballType, out float ratePercent)
	{
		ratePercent = 0f;
		if (ballType <= 0)
		{
			return false;
		}
		if (m_serverCatchProbabilityDict.TryGetValue((targetUuid, GetItemIdByBallType(ballType)), out var value))
		{
			ratePercent = (float)value / 100f;
			return true;
		}
		return false;
	}

	public uint GetCurrentCatchBallId()
	{
		uint num = 0u;
		if (UseRealTimePetCatch)
		{
			if (RealTimeBallId == 0 && AzurWorld.playerMgr != null)
			{
				long num2 = AzurWorld.playerMgr.myPlayerId;
				string key = $"{num2}_LastUsedRealTimePetCatchBallId";
				RealTimeBallId = (uint)PlayerPrefsUtility.GetInt(key, 0, forceNoEncrypt: true);
			}
			num = RealTimeBallId;
		}
		else if (m_instance != null)
		{
			num = m_instance.CatchBallId;
		}
		else if (AzurWorld.playerMgr != null)
		{
			long num3 = AzurWorld.playerMgr.myPlayerId;
			num = (uint)PlayerPrefsUtility.GetInt($"{num3}_LastUsedPetCatchBallId", 0, forceNoEncrypt: true);
		}
		if (num == 0)
		{
			num = GetDefaultBallIdInBag();
		}
		return num;
	}

	private uint GetDefaultBallIdInBag()
	{
		uint num = 0u;
		int num2 = int.MaxValue;
		Dictionary<int, BagManager.BagItemData> dictionary = AzurWorld.BagMgr?.itemDic;
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, BagManager.BagItemData> item in dictionary)
			{
				if (item.Value == null || item.Value.itemNum <= 0)
				{
					continue;
				}
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(item.Key);
				if (!(data == null) && data.type == 410)
				{
					TDPetCatchitem data2 = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId);
					if (!(data2 == null) && data2.rarityOrder < num2)
					{
						num2 = data2.rarityOrder;
						num = (uint)item.Key;
					}
				}
			}
		}
		if (num == 0)
		{
			return 1000001u;
		}
		return num;
	}

	public RealTimePetCatchInstance GetRealTimePetCatchInstance()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return null;
		}
		if (controllingEntity.entity.data.entityType != EEntityType.Hero && controllingEntity.entity.data.entityType != EEntityType.Mount)
		{
			return null;
		}
		if (m_realTimeInstance == null)
		{
			m_realTimeInstance = new RealTimePetCatchInstance();
		}
		if (m_RealTimeInstancePerformance == null)
		{
			m_RealTimeInstancePerformance = new RealTimePetCatchPerformance();
			RegisterPerformanceEventHandler(OnPerformanceEvent);
		}
		return m_realTimeInstance;
	}

	[BlackList]
	public void TryRealTimePetCatch()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			string arg;
			if (controllingEntity == null)
			{
				arg = "null";
			}
			else
			{
				arg = (controllingEntity.IsValid() ? "valid" : "invalid");
			}
			MJLog.LogImportant("RealTimePetCatch[TryEnter]: 获取实时瞄准实例失败 controlling={0} type={1}", arg, controllingEntity?.entity?.data?.entityType.ToString() ?? "none", ELogModule.PetCatch);
		}
		else if (realTimePetCatchInstance.IsActive)
		{
			MJLog.LogImportant("RealTimePetCatch[TryEnter]: 实例激活中，执行退出", ELogModule.PetCatch);
			realTimePetCatchInstance.Exit();
		}
		else
		{
			(EntityManager.ControllingEntity?.entity as AliveEntity)?.moveNetwork?.MarkDirty();
			ServiceProxy.Instance.Get<StateUpdateService>().OnUpdate(0f);
			realTimePetCatchInstance.Enter(EntityManager.ControllingEntity);
		}
	}

	[BlackList]
	public bool IsTargetPerforming(EntityHandle target)
	{
		if (target != null)
		{
			return m_performingTargets.Contains(target);
		}
		return false;
	}

	[BlackList]
	public void MarkPerforming(EntityHandle target)
	{
		if (target != null)
		{
			m_performingTargets.Add(target);
		}
	}

	[BlackList]
	public void UnmarkPerforming(EntityHandle target)
	{
		if (target != null)
		{
			m_performingTargets.Remove(target);
		}
	}

	[BlackList]
	public void UnmarkPerformingByEntityId(int entityId)
	{
		if (entityId == -1)
		{
			m_performingTargets.Clear();
			return;
		}
		EntityHandle entityHandle = null;
		foreach (EntityHandle performingTarget in m_performingTargets)
		{
			if (performingTarget != null && performingTarget.GetEntity<AliveEntity>()?.data?.entityId == entityId)
			{
				entityHandle = performingTarget;
				break;
			}
		}
		if (entityHandle != null)
		{
			UnmarkPerforming(entityHandle);
		}
	}

	[BlackList]
	public void OnRealTimeCatchResult(ulong tarId, bool success, float randRate, ulong petGuid = 0uL)
	{
		if (!m_realTimePendingCatchDict.TryGetValue(tarId, out var value))
		{
			return;
		}
		m_realTimePendingCatchDict.Remove(tarId);
		int entityId = value.m_entityId;
		int ballType = value.m_ballType;
		StoreManager.GetStore<PetStore>()?.IncrementCatchTimes(entityId, ballType);
		m_performSuccessCache.set_Item(entityId, success);
		if (success)
		{
			m_performEndTarIdCache.set_Item(entityId, tarId);
			NotifyCatchResult(entityId, success: true);
			MonsterEntity monsterEntity = EntityManager.GetEntity(entityId)?.GetEntity<MonsterEntity>();
			if (monsterEntity != null)
			{
				StoreManager.GetStore<MapStore>().RemoveBattleExploreTraceForCaughtMonster(monsterEntity);
			}
			if (monsterEntity != null && GetPetCatchAnnoy(monsterEntity.data.level, monsterEntity.data.monsterType))
			{
				AzurWorld.guideMgr.TryTriggerGuideByParams(1009, 1);
			}
			if (petGuid != 0)
			{
				m_realTimeEntityToPetGuidDict.set_Item(entityId, petGuid);
			}
			MonsterData monsterData = EntityManager.GetEntity(entityId)?.GetEntity<MonsterEntity>()?.data;
			bool forceNotify = monsterData != null && monsterData.SpecialTypeParam != EMonsterSpecialType.Normal;
			m_RealTimeInstancePerformance?.TriggerServerSuccess(entityId, ballType, forceNotify);
			AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoicePetCatch, EntityManager.ControllingHeroEntity);
		}
		else
		{
			m_catchCacheDict.Remove(tarId);
			m_RealTimeInstancePerformance?.TriggerServerFail(entityId);
		}
		RequestCatchPetInfoFromServer(tarId);
	}

	private void RequestCatchPetInfoFromServer(ulong monsterUUID)
	{
		if (monsterUUID != 0L)
		{
			CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
			cSGetCatchPetInfo.tarIds = new ulong[1] { monsterUUID };
			cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
			cSGetCatchPetInfo.reason = 1u;
			cSGetCatchPetInfo.petLenId = 0u;
			NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
		}
	}

	[BlackList]
	public bool TryGetPetGuidByEntityId(int entityId, out ulong guid)
	{
		return m_realTimeEntityToPetGuidDict.TryGetValue(entityId, out guid);
	}

	[BlackList]
	public void OnRealTimeCatchNetworkError(ulong tarId)
	{
		if (m_realTimePendingCatchDict.TryGetValue(tarId, out var value))
		{
			m_realTimePendingCatchDict.Remove(tarId);
			int entityId = value.m_entityId;
			m_catchCacheDict.Remove(tarId);
			NotifyCatchNetworkError(entityId);
			RestoreMonsterAfterPerformFail(entityId);
			UnmarkPerformingByEntityId(entityId);
			m_RealTimeInstancePerformance?.TriggerServerFail(entityId);
		}
	}

	private void OnPerformanceEvent(int entityId, EPetCatchPerformanceEventType eventType)
	{
		switch (eventType)
		{
		case EPetCatchPerformanceEventType.PerformEnd:
			if (entityId == -1)
			{
				m_performSuccessCache.Clear();
				m_performEndTarIdCache.Clear();
				UnmarkPerformingByEntityId(-1);
				NotifyPerformEnd(-1);
				RemovePerformanceEventHandler(OnPerformanceEvent);
				m_RealTimeInstancePerformance = null;
			}
			else
			{
				NotifyPerformEnd(entityId);
				if (m_performSuccessCache.Remove(entityId, out var value2))
				{
					OnRealTimePerformEnd(entityId, !value2);
				}
			}
			break;
		case EPetCatchPerformanceEventType.PerformSuccessNotify:
		case EPetCatchPerformanceEventType.PerformFailNotify:
		{
			if (m_performSuccessCache.Remove(entityId, out var value))
			{
				OnRealTimePerformEnd(entityId, !value);
			}
			break;
		}
		}
	}

	[BlackList]
	public void OnRealTimePerformEnd(int entityId, bool isFail)
	{
		RemoveCachedMonsterSuccessRate(entityId);
		UnmarkPerformingByEntityId(entityId);
		if (isFail)
		{
			RestoreMonsterAfterPerformFail(entityId);
			return;
		}
		if (!m_performEndTarIdCache.Remove(entityId, out var value))
		{
			value = (EntityManager.GetEntity(entityId)?.GetEntity<MonsterEntity>()?.data?.UUID).GetValueOrDefault();
		}
		if (value != 0L)
		{
			SendRealTimeCatchPlayOver(value);
		}
	}

	private void RestoreMonsterAfterPerformFail(int entityId)
	{
		MonsterEntity monsterEntity = EntityManager.GetEntity(entityId)?.GetEntity<MonsterEntity>();
		bool flag = m_frozenMonsters.Remove(entityId);
		if (monsterEntity != null)
		{
			if (monsterEntity.worldData?.navMeshAgent != null)
			{
				monsterEntity.worldData.navMeshAgent.enabled = true;
			}
			monsterEntity.ResumeAI();
			monsterEntity.data.characterControlProperty.EnableMovement(enable: true);
			if (flag)
			{
				monsterEntity.data.controlProperty.SetCanMove(canMove: true);
			}
			if (monsterEntity.model is ICollider collider)
			{
				collider.ActiveAllCollider(isActive: true);
			}
			monsterEntity.GetSystem<HudSystem>()?.SetVisible(isShow: true, WorldHudDefine.EHudHideReason.PetCatch);
			FloatingBarManager.SetFloatingBarVisible(entityId, visible: true);
			AliveElementSystem.FreeElementByConfigID(600080, entityId);
		}
	}

	private void RestoreAllPerformingTargets()
	{
		if (m_performingTargets.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (EntityHandle performingTarget in m_performingTargets)
		{
			if (performingTarget == null || !performingTarget.IsValid())
			{
				continue;
			}
			MonsterEntity entity = performingTarget.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				if (entity.worldData?.navMeshAgent != null)
				{
					entity.worldData.navMeshAgent.enabled = true;
				}
				entity.ResumeAI();
				entity.data.characterControlProperty.EnableMovement(enable: true);
				if (entity.model is ICollider collider)
				{
					collider.ActiveAllCollider(isActive: true);
				}
				entity.GetSystem<HudSystem>()?.SetVisible(isShow: true, WorldHudDefine.EHudHideReason.PetCatch);
				int num2 = entity.data?.entityId ?? 0;
				if (m_frozenMonsters.Remove(num2))
				{
					entity.data.controlProperty.SetCanMove(canMove: true);
				}
				FloatingBarManager.SetFloatingBarVisible(num2, visible: true);
				AliveElementSystem.FreeElementByConfigID(600080, num2);
				num++;
			}
		}
	}

	private void OnDisposeRealTime()
	{
		if (m_realTimeInstance != null)
		{
			m_realTimeInstance.OnReset();
			m_realTimeInstance = null;
		}
		if (m_RealTimeInstancePerformance != null)
		{
			RemovePerformanceEventHandler(OnPerformanceEvent);
			m_RealTimeInstancePerformance.Exit();
			m_RealTimeInstancePerformance = null;
			RestoreAllPerformingTargets();
		}
		m_realTimePendingCatchDict.Clear();
		m_realTimeEntityToPetGuidDict.Clear();
		m_catchCacheDict.Clear();
		m_MonsterSuccessRateCache.Clear();
		m_performSuccessCache.Clear();
		m_performEndTarIdCache.Clear();
		m_performingTargets.Clear();
		m_frozenMonsters.Clear();
		NotifyRealTimeDispose();
	}

	private void OnFlowOverRealTime()
	{
		m_realTimeInstance?.Exit();
		m_realTimeInstance = null;
		m_RealTimeInstancePerformance?.Exit();
		m_RealTimeInstancePerformance = null;
		RestoreAllPerformingTargets();
		m_realTimePendingCatchDict.Clear();
		m_realTimeEntityToPetGuidDict.Clear();
		m_catchCacheDict.Clear();
		m_MonsterSuccessRateCache.Clear();
		m_performSuccessCache.Clear();
		m_performEndTarIdCache.Clear();
		m_performingTargets.Clear();
		m_frozenMonsters.Clear();
		NotifyRealTimeFlowOver();
	}

	[BlackList]
	public void SendRealTimeCatchPlayOver(ulong tarId)
	{
		if (Macro.IsBattleSimulator)
		{
			OnRealTimeCatchPlayOver(tarId);
		}
		else if (IsWaitingReconnect())
		{
			CacheRealTimeCatchPlayOver(tarId);
		}
		else
		{
			SendRealTimeCatchPlayOverRequest(tarId);
		}
	}

	private static bool IsWaitingReconnect()
	{
		EGameConnectStatus gameConnectStatus = NetManager.GameConnectStatus;
		if (gameConnectStatus != EGameConnectStatus.StartReconnect && gameConnectStatus != EGameConnectStatus.StartSimpleReconnect && gameConnectStatus != EGameConnectStatus.StartFullReconnect)
		{
			return gameConnectStatus == EGameConnectStatus.Reconnecting;
		}
		return true;
	}

	private void CacheRealTimeCatchPlayOver(ulong tarId)
	{
		m_realTimePendingPlayOverSet.Add(tarId);
		if (!m_IsPlayOverReconnectListenerRegistered)
		{
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnPlayOverReconnected);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnPlayOverReconnected);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.ReconnectFailure, OnPlayOverReconnectFailure);
			m_IsPlayOverReconnectListenerRegistered = true;
		}
	}

	private void OnPlayOverReconnected(EGameConnectStatus id, VarList args)
	{
		UnregisterPlayOverReconnectListener();
		List<ulong> list = new List<ulong>(m_realTimePendingPlayOverSet);
		m_realTimePendingPlayOverSet.Clear();
		foreach (ulong item in list)
		{
			if (id == EGameConnectStatus.FullReconnected)
			{
				CompleteRealTimeCatchPlayOver(item);
			}
			else
			{
				SendRealTimeCatchPlayOverRequest(item);
			}
		}
	}

	private void OnPlayOverReconnectFailure(EGameConnectStatus id, VarList args)
	{
		m_realTimePendingPlayOverSet.Clear();
		UnregisterPlayOverReconnectListener();
	}

	private void UnregisterPlayOverReconnectListener()
	{
		if (m_IsPlayOverReconnectListenerRegistered)
		{
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnPlayOverReconnected);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnPlayOverReconnected);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.ReconnectFailure, OnPlayOverReconnectFailure);
			m_IsPlayOverReconnectListenerRegistered = false;
		}
	}

	private void SendRealTimeCatchPlayOverRequest(ulong tarId)
	{
		CSCatchPetPlayOver cSCatchPetPlayOver = ProtoFactory.Get<CSCatchPetPlayOver>();
		cSCatchPetPlayOver.tarId = tarId;
		cSCatchPetPlayOver.dayWeather = (uint)GameTime.GetServerPeriod();
		NetManager.SendMessage(CSProtoIDType.CSProtoCatchPetPlayOver, cSCatchPetPlayOver);
	}

	public void SetCatchCache(ulong uuid, int catchItemId, uint catchKey, Quaternion catchRotation, Vector3 catchPosition, Vector3 catchDirection, EntityHandle catcher)
	{
		m_catchCacheDict.set_Item(uuid, new CatchCacheData
		{
			m_catchItemId = catchItemId,
			m_catchKey = catchKey,
			m_catchRotation = catchRotation,
			m_catchPosition = catchPosition,
			m_catchDirection = catchDirection,
			m_catcher = catcher
		});
	}

	[BlackList]
	public void OnRealTimeCatchPlayOver(ulong tarId)
	{
		CompleteRealTimeCatchPlayOver(tarId);
	}

	private void CompleteRealTimeCatchPlayOver(ulong tarId)
	{
		if (m_catchCacheDict.TryGetValue(tarId, out var value) && value.m_catcher.IsValid())
		{
			EntityManager.CreateCatchBackBullet(value.m_catchItemId, value.m_catchKey, value.m_catchRotation, value.m_catchPosition, value.m_catchDirection, value.m_catcher, hasSendCatch: true);
			m_catchCacheDict.Remove(tarId);
		}
		GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.FinishCatchDropSound);
		AzurWorld.actWaitMgr.DispatchEvent(EActWait.OnPetCatchEnd, VarList.Get() < value: true);
	}

	public void RefreshPerformanceConfig()
	{
		if (m_RealTimeInstancePerformance is RealTimePetCatchPerformance realTimePetCatchPerformance)
		{
			realTimePetCatchPerformance.RefreshPerformanceConfig();
		}
	}

	private void InitShowParam()
	{
		m_increaseParam = TDGameTable.GetData("PETCATCH_INCREASE_PARAM").intVal;
		m_petCatchReduceParam = TDGameTable.GetData("PETCATCH_REDUCE_PARAM").intVal;
	}

	public float GetPetCatchLevelSuppress(int monsterLevel, EMonsterType monsterType)
	{
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(22);
		int petCatchReduceParam = m_petCatchReduceParam;
		int increaseParam = m_increaseParam;
		float num = TDGameTable.GetData("PETCATCH_MAX_LEVEL_INFLUENCE_RANGE").intVal;
		float num2 = 1f;
		int levelDecreaseParam = PetCatchUtility.GetLevelDecreaseParam(monsterType, (int)(monsterLevel - currencyNum));
		if (currencyNum < monsterLevel)
		{
			return (float)levelDecreaseParam / 10000f;
		}
		return Math.Min((float)(currencyNum + petCatchReduceParam) / (float)(monsterLevel + increaseParam), num / 10000f);
	}

	public bool GetPetCatchLevelIsSuppressed(int monsterLevel, EMonsterType monsterType)
	{
		return GetPetCatchLevelSuppress(monsterLevel, monsterType) < 1f;
	}

	public bool GetPetCatchAnnoy(int monsterLevel, EMonsterType monsterType)
	{
		long? num = AzurWorld.playerMgr?.myPlayerData.GetCurrencyNum(22);
		if (monsterLevel == 0 || num >= monsterLevel)
		{
			return false;
		}
		TDPetLevelDecay? petLevelDecayByLvDif = TDPetLevelDecay.GetPetLevelDecayByLvDif((int)(monsterLevel - num).Value);
		if (!petLevelDecayByLvDif.HasValue)
		{
			return false;
		}
		return monsterType switch
		{
			EMonsterType.Elite => petLevelDecayByLvDif.Value.eliteAttriDown != 0, 
			EMonsterType.BOSS => petLevelDecayByLvDif.Value.bossAttriDown != 0, 
			_ => petLevelDecayByLvDif.Value.normalAttriDown != 0, 
		};
	}

	public void CatchPetShowReward(SCCatchPet petCatch)
	{
		if (petCatch.rewards == null)
		{
			return;
		}
		List<Protocal.Cs.CommonItem> rewards = petCatch.rewards.rewards;
		if (rewards == null || rewards.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < rewards.Count; i++)
		{
			Protocal.Cs.CommonItem commonItem = rewards.get_Item(i);
			if (commonItem != null && commonItem.itemnum != 0 && commonItem.itemtype == 3)
			{
				_ = $"抓到了奇波，提示奖励!{commonItem.itemid},{commonItem.itemnum},{commonItem.itemtype},{commonItem.deadtime},{commonItem.moreItemnum},{commonItem.src}" + "延迟调用弹窗";
				CellRewardParamOptions rewardParam = CellRewardParamOptions.GetRewardParam((int)commonItem.itemid, (int)commonItem.itemtype, (int)commonItem.itemnum);
				AzurWorld.FlymsgManager.Enqueue("rewardMsg_flyMsg", rewardParam);
			}
		}
	}
}
