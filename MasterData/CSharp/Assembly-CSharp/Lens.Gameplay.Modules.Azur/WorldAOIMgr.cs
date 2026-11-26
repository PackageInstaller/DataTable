using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Azur;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using NativeTrees;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class WorldAOIMgr : BasePlay
{
	[Flags]
	public enum EAOILoadState
	{
		NotStart = 0,
		AOIItemDataReady = 1,
		PlayerPosReady = 2,
		PrepareDone = AOIItemDataReady | PlayerPosReady
	}

	private class AOIItemFactory
	{
		private static int sID = 0;

		public static Dictionary<EAOILogicType, Type> objectClass = new Dictionary<EAOILogicType, Type>
		{
			{
				EAOILogicType.Npc,
				typeof(AOIItemNPC)
			},
			{
				EAOILogicType.SimplifiedNpc,
				typeof(AOIItem_SimplifiedNPC)
			},
			{
				EAOILogicType.Item,
				typeof(AOIItemEntityItem)
			},
			{
				EAOILogicType.GameObject,
				typeof(AOIItemGoItem)
			},
			{
				EAOILogicType.Enemy,
				typeof(AOIItemEnemy)
			},
			{
				EAOILogicType.STP,
				typeof(AOIItemSTP)
			},
			{
				EAOILogicType.EMP,
				typeof(AOIItemEMP)
			},
			{
				EAOILogicType.EEP,
				typeof(AOIItemEEP)
			},
			{
				EAOILogicType.PlayableUnit,
				typeof(AOIItemPlayable)
			},
			{
				EAOILogicType.PlayableObject,
				typeof(AOIItem_PlayableObject)
			},
			{
				EAOILogicType.RangeCheck,
				typeof(AOIItemRangeCheck)
			},
			{
				EAOILogicType.OtherPlayer,
				typeof(AOIItemOtherPlayer)
			}
		};

		public static AOIItemBase CreateAOIItem(EAOILogicType type)
		{
			if (objectClass.TryGetValue(type, out var value))
			{
				AOIItemBase obj = ClassManager.Get(value) as AOIItemBase;
				obj.InitSID(NewSID(), type);
				return obj;
			}
			return null;
		}

		public static void ReleaseAOIItem(AOIItemBase item)
		{
			if (item != null)
			{
				ClassManager.Free(item);
			}
		}

		public static int NewSID()
		{
			return ++sID;
		}

		public static void ResetSID()
		{
			sID = 0;
		}
	}

	private NewAOIQuadTree m_AOIQuadTree = new NewAOIQuadTree();

	private int m_MapId;

	private WorldAOIObjLoader m_AoiLoader = new WorldAOIObjLoader();

	private IAOIPosProbeInterface m_ProbePosGetter;

	private Vector3? m_ProbePos;

	private EAOILoadState m_AoiLoadState;

	private int m_SubmitLoadNum;

	private int m_LoadedNum;

	private int m_LoadedTimes = 4;

	private float m_CurTime;

	private float m_AOIUpdateTime;

	private float m_UpdateInterval = 0.5f;

	private readonly List<int> m_TempRemovePosChangeKeys = new List<int>();

	private const float C_DELETE_QUEUE_FLUSH_INTERVAL = 0.3f;

	private HashSet<ulong> m_PendingDeleteWorldObjs = new HashSet<ulong>();

	private Dictionary<ulong, INeedSvrConfirmCreate> m_PendingCreateWorldObjs = new Dictionary<ulong, INeedSvrConfirmCreate>();

	private readonly HashSet<Dictionary<ulong, INeedSvrConfirmCreate>> m_InFlightCreateWorldObjs = new HashSet<Dictionary<ulong, INeedSvrConfirmCreate>>();

	private float m_PendingDeleteFlushTimer;

	private WorldAOIEntityContainer m_EntityContainer = new WorldAOIEntityContainer();

	private bool m_IsInLoading;

	private ParamReader m_ParamReader = new ParamReader();

	private ParamReader m_ParamReader2 = new ParamReader();

	private Dictionary<int, List<int>> m_WorldMapWhiteDict = new Dictionary<int, List<int>>();

	private List<int> m_WorldMapWhiteList = new List<int>();

	private float m_LoadDist = 10f;

	private HashSet<EAOIPauseReason> m_PauseReasonSet = new HashSet<EAOIPauseReason>();

	private AOIItemCreateCondMgr m_CondMgr = new AOIItemCreateCondMgr();

	private readonly AOICameraViewSnapshot m_CameraViewSnapshot = new AOICameraViewSnapshot();

	private bool m_RegisterPlayerMgr;

	private EventListHandler<EFsmStateType, EFsmStateType> m_MainCtrlFsmStateChange;

	private bool m_IsFlying;

	private double m_ChangeAOITimeSecond;

	private bool m_IsFlyAOIParam;

	private AOIDistCtrl m_AOIDistCtrl = new AOIDistCtrl();

	private IAOIRangeGetter m_CurRangeGetter = new DefAOIRangeGetter();

	private IAOIRangeGetter m_OverrideRangeGetter;

	private DefAOIRangeGetter m_DefRangeGetter = new DefAOIRangeGetter();

	private DefAOIRangeGetter m_FlyRangeGetter = new DefAOIRangeGetter();

	private AzurShell m_Shell;

	private static float s_AOIRangeScale = 1f;

	private readonly HashSet<EWorldObjectType> m_BattleBlockExemptTypes = new HashSet<EWorldObjectType>();

	public static Func<AOIItemBase, bool> BattleBlockKeepHandler;

	private static HashSet<int> s_UnblockSpawnerIds;

	private static HashSet<int> s_UnblockSpawnerTypes;

	private HashSet<int> m_InBattleSIDList = new HashSet<int>();

	private ConcurrentDictionary<int, AOIItemBase> m_AlwaysDict = new ConcurrentDictionary<int, AOIItemBase>();

	private ConcurrentDictionary<int, AOIItemBase> m_RangeCheckDict = new ConcurrentDictionary<int, AOIItemBase>();

	private ConcurrentDictionary<int, AOIWorldMapCreateData> m_BriefItemDataDict = new ConcurrentDictionary<int, AOIWorldMapCreateData>();

	private ConcurrentQueue<AOIWorldMapCreateData> m_BriefItemCreateQueue = new ConcurrentQueue<AOIWorldMapCreateData>();

	private List<IAOIItem> m_TempItemList = new List<IAOIItem>();

	private ConcurrentDictionary<int, IAOIPosChangeItem> m_PosChangeItemDict = new ConcurrentDictionary<int, IAOIPosChangeItem>();

	private ConcurrentDictionary<int, AOIItemBase> m_NeedRefreshPosItemDict = new ConcurrentDictionary<int, AOIItemBase>();

	private List<AOIItemBase> m_TempRemoveList = new List<AOIItemBase>();

	private const float C_CALC_AOI_INTERVAL = 0.3f;

	private Thread _workerThread;

	private CancellationTokenSource _cts;

	public static float AOIRangeScale
	{
		get
		{
			return s_AOIRangeScale;
		}
		set
		{
			s_AOIRangeScale = value;
		}
	}

	public IAOIRangeGetter RangeGetter
	{
		get
		{
			return m_CurRangeGetter;
		}
		set
		{
			if (value == null)
			{
				m_OverrideRangeGetter = null;
			}
			else if (value != m_DefRangeGetter && value != m_FlyRangeGetter)
			{
				m_OverrideRangeGetter = value;
			}
			else
			{
				m_OverrideRangeGetter = null;
			}
			RefreshCurGetter();
		}
	}

	public DefAOIRangeGetter DefRangeGetter
	{
		get
		{
			if (m_CurRangeGetter == m_FlyRangeGetter)
			{
				return m_FlyRangeGetter;
			}
			return m_DefRangeGetter;
		}
		set
		{
			if (m_CurRangeGetter == m_FlyRangeGetter)
			{
				m_FlyRangeGetter = value;
			}
			else
			{
				m_DefRangeGetter = value;
			}
		}
	}

	public AOIItemCreateCondMgr CondMgr => m_CondMgr;

	public bool IsClearingScene { get; private set; }

	public bool IsServerItemSyncEnabled
	{
		get
		{
			if (!(m_Shell == null))
			{
				return m_Shell.config.entryType == EEntryType.Game;
			}
			return true;
		}
	}

	private void RefreshCurGetter()
	{
		if (m_OverrideRangeGetter != null)
		{
			m_CurRangeGetter = m_OverrideRangeGetter;
		}
		else if (m_IsFlyAOIParam)
		{
			m_CurRangeGetter = m_FlyRangeGetter;
		}
		else
		{
			m_CurRangeGetter = m_DefRangeGetter;
		}
		if (m_CurRangeGetter != null)
		{
			m_CurRangeGetter.RefreshParam();
		}
	}

	public void Pause(bool pause, EAOIPauseReason reason)
	{
		if (pause)
		{
			m_PauseReasonSet.Add(reason);
		}
		else
		{
			m_PauseReasonSet.Remove(reason);
		}
	}

	public bool IsAOIPause()
	{
		return m_PauseReasonSet.Count > 0;
	}

	public string GetPauseReason()
	{
		EAOIPauseReason eAOIPauseReason = EAOIPauseReason.None;
		foreach (EAOIPauseReason item in m_PauseReasonSet)
		{
			eAOIPauseReason |= item;
		}
		return eAOIPauseReason.ToString();
	}

	public IReadOnlyDictionary<int, AOIItemBase> GetCreateItemDict()
	{
		return m_AoiLoader.GetCreatedItemDict();
	}

	public void SetAOIDataReady()
	{
		m_AoiLoadState |= EAOILoadState.AOIItemDataReady;
	}

	public void SetDefaultVisibleRange(int range)
	{
		DefAOIRangeGetter defRangeGetter = DefRangeGetter;
		defRangeGetter.SetVisibleRange(range);
		ApplyParam(defRangeGetter);
	}

	public void SetDefVisibleHeight(int height)
	{
		DefAOIRangeGetter defRangeGetter = DefRangeGetter;
		defRangeGetter.SetVisibleHeight(height);
		ApplyParam(defRangeGetter);
	}

	public void SetDefaultVisibleParam(AOIQualityAgent agent)
	{
		AOIQualityData visibleParam = new AOIQualityData(agent);
		m_DefRangeGetter.SetVisibleParam(visibleParam);
		m_FlyRangeGetter.SetVisibleParam(visibleParam);
		m_AOIDistCtrl.ApplyByQuality(m_DefRangeGetter);
		ApplyParam(m_DefRangeGetter);
		WorldAOIDebugPanel.UseDebugParam(WorldAOIDebugPanel.OpenSwitch);
	}

	public void SetDefSpecialRange(int range)
	{
		DefAOIRangeGetter defRangeGetter = DefRangeGetter;
		defRangeGetter.SetSpecialRange(range);
		ApplyParam(defRangeGetter);
	}

	public void SetSingleQualityData(EAOICheckType checkType, SingleQualityData qualityData)
	{
		DefAOIRangeGetter defRangeGetter = DefRangeGetter;
		defRangeGetter.SetSingleQualityData(checkType, qualityData);
		ApplyParam(defRangeGetter);
	}

	private void ApplyParam(IAOIRangeGetter rangeGetter)
	{
		WorldAOIDebugPanel.RefreshParamShow();
		if (rangeGetter == m_CurRangeGetter)
		{
			m_CondMgr.ApplyParam(rangeGetter.GetQualityData());
		}
	}

	public void OnSceneEnter(int mapId, Vector3 borthPos)
	{
		m_MapId = mapId;
		m_WorldMapWhiteList = null;
		if (m_WorldMapWhiteDict.TryGetValue(mapId, out var value))
		{
			m_WorldMapWhiteList = value;
		}
		m_AOIQuadTree.Init(borthPos, 2560f, 5, this);
	}

	public void OnSceneLeave()
	{
		m_ProbePos = null;
		m_AoiLoadState = EAOILoadState.NotStart;
		m_SubmitLoadNum = 0;
		m_LoadedNum = 0;
		IsClearingScene = true;
		try
		{
			ClearAllAOIItem();
		}
		finally
		{
			IsClearingScene = false;
		}
	}

	private void ClearAllAOIItem()
	{
		m_TempRemoveList.Clear();
		foreach (KeyValuePair<int, AOIItemBase> item in m_AlwaysDict)
		{
			m_TempRemoveList.Add(item.Value);
		}
		foreach (KeyValuePair<int, AOIItemBase> item2 in m_RangeCheckDict)
		{
			m_TempRemoveList.Add(item2.Value);
		}
		foreach (KeyValuePair<int, AOIWorldMapCreateData> item3 in m_BriefItemDataDict)
		{
			RemoveItem(item3.Key);
		}
		if (m_AOIQuadTree != null)
		{
			m_AOIQuadTree.Clear();
		}
		foreach (AOIItemBase tempRemove in m_TempRemoveList)
		{
			RemoveItem(tempRemove.GetSID());
		}
		m_TempRemoveList.Clear();
		m_AoiLoader.ClearAll();
		m_AlwaysDict.Clear();
		m_RangeCheckDict.Clear();
		m_PosChangeItemDict.Clear();
		m_NeedRefreshPosItemDict.Clear();
		m_BriefItemDataDict.Clear();
		m_BriefItemCreateQueue.Clear();
	}

	private void ClearAll()
	{
		CancelThread();
		ClearPendingWorldObjs();
		m_AOIQuadTree?.Clear();
		m_AOIQuadTree = null;
		m_AoiLoader?.ClearAll();
		m_ProbePosGetter = null;
		m_AoiLoadState = EAOILoadState.NotStart;
		m_SubmitLoadNum = 0;
		m_LoadedNum = 0;
		m_ProbePos = null;
	}

	public void SetPosProbe(IAOIPosProbeInterface probe)
	{
		m_ProbePosGetter = probe;
	}

	public Vector3 GetProbePos()
	{
		Vector3 result = m_ProbePos.GetValueOrDefault();
		if (m_ProbePosGetter != null)
		{
			result = m_ProbePosGetter.GetPos();
		}
		return result;
	}

	public bool IsAllLoadDone()
	{
		if (m_LoadedNum < m_LoadedTimes)
		{
			return false;
		}
		return m_AoiLoader.IsAllLoadDone();
	}

	public bool IsAllForceLoadDone()
	{
		return m_AoiLoader.IsAllForceLoadDone();
	}

	public void ForceCompleteLoadingAOI()
	{
		if (m_AoiLoadState != EAOILoadState.PrepareDone)
		{
			return;
		}
		for (int i = 0; i < m_LoadedTimes; i++)
		{
			if (m_LoadedNum >= m_LoadedTimes)
			{
				break;
			}
			CalcAOIVisible();
			ProcessBriefItemCreateQueue();
			m_AoiLoader.Update();
		}
	}

	public void DumpLoadState()
	{
		m_AoiLoader.DumpLoadState();
	}

	protected override void OnDispose()
	{
		UnregisterMainCtrlFsmStateChange();
		if (AzurWorld.playerMgr != null)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainCtrl);
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnMountStateChange);
		}
		s_AOIRangeScale = 1f;
		m_RegisterPlayerMgr = false;
		m_IsFlying = false;
		m_ChangeAOITimeSecond = 0.0;
		m_IsFlyAOIParam = false;
		m_CondMgr.Reset();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeChange);
		ClearAll();
		m_PauseReasonSet.Clear();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSvrSceneLeave, OnSvrSceneLeave);
		m_IsInLoading = false;
	}

	protected override void OnCreate()
	{
		m_CondMgr.Init();
		m_CurRangeGetter = m_DefRangeGetter;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnTimeChange);
		m_AoiLoader.Init(this, OnUpdateDone, m_EntityContainer.OnItemStartCreateEntity, m_EntityContainer.OnItemStartDestroyEntity);
		StartAOIThread();
		m_AOIDistCtrl.Init();
		QualityAgent<AOIQualityAgent> aOI = AzurQualityIDs.AOI;
		if (aOI != null)
		{
			m_DefRangeGetter.SetVisibleParam(new AOIQualityData(aOI.Data));
			m_AOIDistCtrl.ApplyByQuality(m_DefRangeGetter);
			ApplyParam(m_DefRangeGetter);
		}
		else
		{
			AzurQualityIDs.AOI?.Refresh(applyAllChanges: true);
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSvrSceneLeave, OnSvrSceneLeave);
		m_WorldMapWhiteDict.Clear();
		string text = TDGameTable.QueryString(ConstType.AOI_NEED_LOAD_IN_LOADING, "10|100;111,222,333|200;111,222,333");
		m_ParamReader.SetStr(text, '|');
		int num = m_ParamReader.Count();
		m_LoadDist = m_ParamReader.ReadFloat();
		for (int i = 1; i < num; i++)
		{
			m_ParamReader2.SetStr(m_ParamReader.ReadString(), ';');
			int num2 = m_ParamReader2.Count();
			for (int j = 0; j < num2; j++)
			{
				int key = m_ParamReader2.ReadInt();
				if (!m_WorldMapWhiteDict.TryGetValue(key, out var value))
				{
					value = new List<int>();
					m_WorldMapWhiteDict.set_Item(key, value);
				}
				m_ParamReader2.ReadString().ToListInt(value);
			}
		}
		GameObject gameObject = GameObject.Find("AzurShell");
		if (null != gameObject)
		{
			m_Shell = gameObject.GetComponent<AzurShell>();
		}
	}

	private void OnMountStateChange(EPlayerEvent id, VarList args)
	{
		RefreshMountState();
	}

	private void OnSetMainCtrl(EPlayerEvent id, VarList args)
	{
		RegisterMainCtrlFsmStateChange();
		RefreshMountState();
	}

	private void RegisterMainCtrlFsmStateChange()
	{
		if (!AppConfigManager.IsMobilePlatform)
		{
			EventListHandler<EFsmStateType, EFsmStateType> eventListHandler = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.handler?.onFsmStateChange;
			if (m_MainCtrlFsmStateChange != eventListHandler)
			{
				UnregisterMainCtrlFsmStateChange();
				m_MainCtrlFsmStateChange = eventListHandler;
				m_MainCtrlFsmStateChange?.Add(OnMainCtrlFsmStateChange);
			}
		}
	}

	private void UnregisterMainCtrlFsmStateChange()
	{
		m_MainCtrlFsmStateChange?.Remove(OnMainCtrlFsmStateChange);
		m_MainCtrlFsmStateChange = null;
	}

	private void OnMainCtrlFsmStateChange(EFsmStateType previousState, EFsmStateType currentState)
	{
		RefreshMountState();
	}

	private void RefreshMountState()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			return;
		}
		bool valueOrDefault = (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.state?.IsFlying() == true;
		if (m_IsFlying != valueOrDefault)
		{
			if (m_IsFlyAOIParam != valueOrDefault)
			{
				int num = 0;
				num = ((!valueOrDefault) ? TDGameTable.QueryInt(ConstType.BIG_WORLD_AOI3D_FlyExitDelay, 1) : TDGameTable.QueryInt(ConstType.BIG_WORLD_AOI3D_FlyEnterDelay, 3));
				m_ChangeAOITimeSecond = TimeUtility.NowServer + (double)num;
			}
			else
			{
				m_ChangeAOITimeSecond = 0.0;
			}
			m_IsFlying = valueOrDefault;
		}
	}

	private void OnSvrSceneLeave(EWorldEvent id, VarList args)
	{
		UnregisterMainCtrlFsmStateChange();
	}

	private void OnSceneLoadStart(EWorldEvent id, VarList args)
	{
		m_IsInLoading = true;
		UnregisterMainCtrlFsmStateChange();
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		m_IsInLoading = false;
		RegisterMainCtrlFsmStateChange();
		RefreshMountState();
	}

	public void Destroy()
	{
		UnregisterMainCtrlFsmStateChange();
		CancelThread();
	}

	private void CancelThread()
	{
		StopAOI();
	}

	protected override void OnUpdate(float dt)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid() && controllingHeroEntity.entity is AliveEntity aliveEntity && aliveEntity.data.isMainControl)
		{
			AzurWorld.AOI.UpdateAOI(controllingHeroEntity.entity.transform.position);
		}
		UpdateCameraViewData();
		ProcessBriefItemCreateQueue();
		UpdatePendingDeleteWorldObjs(dt);
		UpdateAOI(dt);
		m_AoiLoader.Update();
		if (!m_RegisterPlayerMgr && AzurWorld.playerMgr != null)
		{
			m_RegisterPlayerMgr = true;
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainCtrl);
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnMountStateChange);
			RegisterMainCtrlFsmStateChange();
			RefreshMountState();
		}
		UpdateFlyAOIParam();
	}

	private void UpdateFlyAOIParam()
	{
		if (!(m_ChangeAOITimeSecond <= 0.0) && !(TimeUtility.NowServer < m_ChangeAOITimeSecond))
		{
			m_IsFlyAOIParam = m_IsFlying;
			if (m_IsFlyAOIParam)
			{
				m_AOIDistCtrl.ApplyFlyParam(m_FlyRangeGetter);
			}
			RefreshCurGetter();
			m_ChangeAOITimeSecond = 0.0;
		}
	}

	private void ProcessBriefItemCreateQueue()
	{
		while (m_BriefItemCreateQueue.Count > 0)
		{
			m_BriefItemCreateQueue.TryDequeue(out var result);
			if (result.createCb != null)
			{
				result.createCb?.Invoke(result);
			}
		}
	}

	public static void EnqueueDeleteWorldObj(ulong guid)
	{
		if (guid != 0L && AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_PendingCreateWorldObjs.Remove(guid);
			AzurWorld.AOI.m_PendingDeleteWorldObjs.Add(guid);
		}
	}

	public static void AddCreateWorldObj(ulong guid, INeedSvrConfirmCreate item)
	{
		if (guid != 0L && AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_PendingCreateWorldObjs.set_Item(guid, item);
		}
	}

	public bool TryCancelWorldItemCreate(ulong guid, INeedSvrConfirmCreate request)
	{
		if (request == null)
		{
			return false;
		}
		bool flag = m_PendingCreateWorldObjs.TryGetValue(guid, out var value) && value == request;
		if (flag)
		{
			m_PendingCreateWorldObjs.Remove(guid);
		}
		foreach (Dictionary<ulong, INeedSvrConfirmCreate> inFlightCreateWorldObj in m_InFlightCreateWorldObjs)
		{
			if (inFlightCreateWorldObj.TryGetValue(guid, out var value2) && value2 == request)
			{
				inFlightCreateWorldObj.Remove(guid);
			}
		}
		return flag;
	}

	private void UpdatePendingDeleteWorldObjs(float dt)
	{
		m_PendingDeleteFlushTimer += dt;
		if (m_PendingDeleteFlushTimer < 0.3f)
		{
			return;
		}
		m_PendingDeleteFlushTimer = 0f;
		if (m_PendingDeleteWorldObjs.Count > 0)
		{
			CSRepeatedUint64 cSRepeatedUint = ProtoFactory.Get<CSRepeatedUint64>();
			cSRepeatedUint.RentU64s(m_PendingDeleteWorldObjs.Count);
			m_PendingDeleteWorldObjs.CopyTo(cSRepeatedUint.u64s, 0);
			ulong[] deletedGuids = new ulong[m_PendingDeleteWorldObjs.Count];
			m_PendingDeleteWorldObjs.CopyTo(deletedGuids);
			m_PendingDeleteWorldObjs.Clear();
			NetManager.SendMessage(CSProtoIDType.CSProtoTryDeleteWorldObj, cSRepeatedUint, (int errorCode, object _) =>
			{
				if (errorCode != 0)
				{
					ulong[] array = deletedGuids;
					for (int i = 0; i < array.Length; i++)
					{
						_ = array[i];
					}
				}
			}, isMask: false);
		}
		if (m_PendingCreateWorldObjs.Count <= 0)
		{
			return;
		}
		CSTryCreateWorldObj cSTryCreateWorldObj = ProtoFactory.Get<CSTryCreateWorldObj>();
		Dictionary<ulong, INeedSvrConfirmCreate> dict = new Dictionary<ulong, INeedSvrConfirmCreate>(m_PendingCreateWorldObjs);
		cSTryCreateWorldObj.RentObjs(m_PendingCreateWorldObjs.Count);
		m_PendingCreateWorldObjs.Keys.CopyTo(cSTryCreateWorldObj.objs, 0);
		m_PendingCreateWorldObjs.Clear();
		_ = dict.Count;
		m_InFlightCreateWorldObjs.Add(dict);
		List<ulong> itemGuids = new List<ulong>();
		foreach (KeyValuePair<ulong, INeedSvrConfirmCreate> item in dict)
		{
			if (item.Value is WorldItemServerInstanceComponent.CreateRequest)
			{
				itemGuids.Add(item.Key);
			}
		}
		try
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoTryCreateWorldObj, cSTryCreateWorldObj, (int errorCode, object msgData) =>
			{
				if (m_InFlightCreateWorldObjs.Contains(dict))
				{
					if (errorCode != 0)
					{
						foreach (ulong item2 in itemGuids)
						{
							MJLog.LogError("[WorldItem][CreateResponse] guid:{0} error:{1}", item2, errorCode, ELogModule.AOI);
						}
					}
					SendResult(dict, errorCode, msgData);
				}
			}, isMask: false);
		}
		catch
		{
			m_InFlightCreateWorldObjs.Remove(dict);
			dict.Clear();
			throw;
		}
	}

	private void SendResult(Dictionary<ulong, INeedSvrConfirmCreate> pendingCreateWorldObjs, int errorCode, object msgData)
	{
		List<ulong> value;
		using (CollectionPool<List<ulong>, ulong>.Get(out value))
		{
			value.Clear();
			value.AddRange(pendingCreateWorldObjs.Keys);
			try
			{
				foreach (ulong item in value)
				{
					if (!pendingCreateWorldObjs.Remove(item, out var value2))
					{
						continue;
					}
					int num = 0;
					try
					{
						num = value2.GetSID();
						if (num != 0)
						{
							value2.SendResult(item, errorCode, msgData);
						}
					}
					catch (Exception ex)
					{
						MJLog.LogError("[AOI_DEBUG][AOIItemEnemy][ReqCreate][CB] sId:[{0}] exception: [{1}] [{2}]", num, ex.ToString(), item, ELogModule.AOI);
					}
				}
			}
			finally
			{
				m_InFlightCreateWorldObjs.Remove(pendingCreateWorldObjs);
				pendingCreateWorldObjs.Clear();
			}
		}
	}

	private void ClearPendingWorldObjs()
	{
		m_PendingDeleteWorldObjs.Clear();
		m_PendingCreateWorldObjs.Clear();
		foreach (Dictionary<ulong, INeedSvrConfirmCreate> inFlightCreateWorldObj in m_InFlightCreateWorldObjs)
		{
			inFlightCreateWorldObj.Clear();
		}
		m_InFlightCreateWorldObjs.Clear();
		m_PendingDeleteFlushTimer = 0f;
	}

	private void UpdateAOI(float dt)
	{
		if (m_AOIQuadTree == null)
		{
			return;
		}
		m_AOIUpdateTime += dt;
		if (m_AOIUpdateTime < m_UpdateInterval)
		{
			return;
		}
		m_AOIUpdateTime = 0f;
		m_TempRemovePosChangeKeys.Clear();
		foreach (KeyValuePair<int, IAOIPosChangeItem> item in m_PosChangeItemDict)
		{
			IAOIPosChangeItem value = item.Value;
			if (value != null)
			{
				if (value is AOIItemBase aOIItemBase && aOIItemBase.GetRealAOILevel() == EAOILevel.Level_3)
				{
					m_TempRemovePosChangeKeys.Add(item.Key);
				}
				else
				{
					value.RefreshPos();
				}
			}
		}
		foreach (int tempRemovePosChangeKey in m_TempRemovePosChangeKeys)
		{
			m_PosChangeItemDict.TryRemove(tempRemovePosChangeKey, out var _);
		}
		m_TempRemovePosChangeKeys.Clear();
		foreach (KeyValuePair<int, AOIItemBase> item2 in m_NeedRefreshPosItemDict)
		{
			AOIItemBase value3 = item2.Value;
			if (value3 != null)
			{
				if (value3.GetRealAOILevel() == EAOILevel.Level_3)
				{
					m_TempRemovePosChangeKeys.Add(item2.Key);
				}
				else
				{
					value3.RefreshPos();
				}
			}
		}
		foreach (int tempRemovePosChangeKey2 in m_TempRemovePosChangeKeys)
		{
			m_NeedRefreshPosItemDict.TryRemove(tempRemovePosChangeKey2, out var _);
		}
		m_TempRemovePosChangeKeys.Clear();
	}

	public EAOILevel GetRealAOILevel(int sId)
	{
		return GetAOIItem(sId)?.GetRealAOILevel() ?? EAOILevel.None;
	}

	public AABB2D GetBounds(int sId)
	{
		return GetAOIItem(sId)?.GetBounds() ?? default(AABB2D);
	}

	public bool IsEntityCreated(int sId)
	{
		return GetAOIItem(sId)?.IsEntityCreated() ?? false;
	}

	public bool IsBlockByCond(int sId)
	{
		return GetAOIItem(sId)?.IsBlockByCond() ?? false;
	}

	public void SetNeedRefreshPos(int sId, bool needRefreshPos)
	{
		GetAOIItem(sId)?.SetNeedRefreshPos(needRefreshPos);
	}

	public void SetNeedRefreshPos(Entity entity, bool needRefreshPos)
	{
		int entityId = entity.data.entityId;
		foreach (KeyValuePair<int, AOIItemBase> item in m_AoiLoader.GetCreatedItemDict())
		{
			if (item.Value.GetEntityID() == entityId)
			{
				item.Value.SetNeedRefreshPos(needRefreshPos);
				break;
			}
		}
	}

	public int GetSIDByEntity(Entity entity)
	{
		int entityId = entity.data.entityId;
		foreach (KeyValuePair<int, AOIItemBase> item in m_AoiLoader.GetCreatedItemDict())
		{
			if (item.Value.GetEntityID() == entityId)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public bool OnThreadCalcEnd(AABB2D playerBounds, in List<AOICalcOutput> dirtyList)
	{
		if (m_PauseReasonSet.Count > 0)
		{
			return false;
		}
		if (m_AoiLoadState != EAOILoadState.PrepareDone)
		{
			return false;
		}
		if (!m_AoiLoader.IsCommandDone())
		{
			return false;
		}
		for (int i = 0; i < dirtyList.Count; i++)
		{
			AOICalcOutput aOICalcOutput = dirtyList.get_Item(i);
			int sId = aOICalcOutput.sId;
			EAOILevel eAOILevel = aOICalcOutput.aoiLevel;
			float dist2D = aOICalcOutput.dist2D;
			float dist3D = aOICalcOutput.dist3D;
			if (m_BriefItemDataDict.TryGetValue(sId, out var value))
			{
				if (AOIHelper.IsItemShouldCreateByLevel(eAOILevel))
				{
					m_BriefItemDataDict.TryRemove(sId, out var _);
					m_BriefItemCreateQueue.Enqueue(value);
				}
				continue;
			}
			AOIItemBase aOIItem = GetAOIItem(sId);
			if (aOIItem == null)
			{
				continue;
			}
			_ = m_LoadedNum;
			_ = m_LoadedTimes;
			if (m_IsInLoading && !AzurWorld.AOI.RangeGetter.GetQualityData().ignoreCondCheck && !aOIItem.NeedLoadedInLoading(m_WorldMapWhiteList) && dist2D >= m_LoadDist)
			{
				continue;
			}
			EAOILevel aOILevel = aOIItem.GetAOILevel();
			aOIItem.RefreshCamDataOnly(aOICalcOutput.camDist2D, aOICalcOutput.camDist3D);
			bool forceRefresh = AOIHelper.IsAOILevelChanged(aOIItem, eAOILevel);
			EAOIOutOfRangeReason reason;
			if (AOIHelper.IsItemShouldCreateByLevel(eAOILevel))
			{
				aOIItem.RefreshDataOnly(eAOILevel, dist2D, dist3D, EAOIOutOfRangeReason.None);
				aOIItem.RefreshViewDataOnly(aOICalcOutput.inViewCone, aOICalcOutput.viewAngleDeg);
				bool flag = aOICalcOutput.isExcluded && m_CondMgr.ShouldExclude(aOIItem, aOICalcOutput.isCacheExcluded, aOICalcOutput.excludeType);
				if (flag)
				{
					aOIItem.SetExcludeFlag(aOICalcOutput.isCacheExcluded);
				}
				if (aOIItem.GetExcludeFlag() | flag)
				{
					eAOILevel = EAOILevel.Level_2;
					reason = EAOIOutOfRangeReason.Exclude;
				}
				else
				{
					if (m_CondMgr.CanCreate(aOIItem, playerBounds, out reason))
					{
						m_AoiLoader.RefreshItem(aOIItem, eAOILevel, dist2D, dist3D, EAOIOutOfRangeReason.None, forceRefresh);
						if (aOIItem is IAOIPosChangeItem value3)
						{
							m_PosChangeItemDict.set_Item(sId, value3);
						}
						else if (aOIItem.IsPosChangeItem())
						{
							m_NeedRefreshPosItemDict.set_Item(sId, aOIItem);
						}
						continue;
					}
					_ = 4;
					eAOILevel = EAOILevel.Level_2;
				}
			}
			else
			{
				aOIItem.SetExcludeFlag(exclude: false);
				reason = EAOIOutOfRangeReason.Distance;
			}
			m_AoiLoader.RefreshItem(aOIItem, eAOILevel, dist2D, dist3D, reason, forceRefresh);
		}
		if (m_SubmitLoadNum == m_LoadedNum && m_SubmitLoadNum < m_LoadedTimes)
		{
			m_SubmitLoadNum++;
		}
		return true;
	}

	private void OnUpdateDone()
	{
		if (m_LoadedNum == m_SubmitLoadNum - 1)
		{
			m_LoadedNum++;
		}
	}

	public void UpdateAOI(Vector3 pos)
	{
		bool flag = !m_ProbePos.HasValue;
		m_ProbePos = pos;
		if (flag)
		{
			m_AoiLoadState |= EAOILoadState.PlayerPosReady;
		}
	}

	private AOIItemBase GetAOIItem(int sId)
	{
		if (m_AlwaysDict.TryGetValue(sId, out var value))
		{
			return value;
		}
		if (m_RangeCheckDict.TryGetValue(sId, out value))
		{
			return value;
		}
		return null;
	}

	private void OnTimeChange(EWorldEvent id, VarList args)
	{
		try
		{
			m_TempItemList.Clear();
			foreach (KeyValuePair<int, AOIItemBase> item in m_AoiLoader.GetCreatedItemDict())
			{
				m_TempItemList.Add(item.Value);
			}
			foreach (IAOIItem tempItem in m_TempItemList)
			{
				if (tempItem is IAOIPosChangeItem iAOIPosChangeItem)
				{
					iAOIPosChangeItem.OnGameTimeChange();
				}
			}
			m_TempItemList.Clear();
		}
		catch (Exception arg)
		{
			MJLog.LogError("[{0}]:OnTimeChange Exception:[{1}]", "AOI_DEBUG", arg);
		}
	}

	public static void RefreshPosChangeFlag(int sId, bool isPosChange)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_AOIQuadTree.RefreshPosChangeFlag(sId, isPosChange);
		}
	}

	public static void RefreshBounds(int sId, AABB2D bounds)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_AOIQuadTree.RefreshBounds(sId, bounds);
		}
	}

	public static bool RefreshParentId(int sId, int parentId)
	{
		if (AzurWorld.AOI == null || AzurWorld.AOI.m_AOIQuadTree == null)
		{
			return false;
		}
		return AzurWorld.AOI.m_AOIQuadTree.SetParent(sId, parentId);
	}

	public static void SetIgnoreHeight(int sId, bool iHeight)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_AOIQuadTree.SetIgnoreHeight(sId, iHeight);
		}
	}

	public static void SetHeightDist(int sId, int hDist)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_AOIQuadTree.SetHeightDist(sId, hDist);
		}
	}

	public static Vector3 GetPlayerPos()
	{
		if (AzurWorld.AOI == null || !AzurWorld.AOI.m_ProbePos.HasValue)
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && controllingHeroEntity.IsValid() && controllingHeroEntity.entity is AliveEntity aliveEntity && aliveEntity.data.isMainControl)
			{
				return controllingHeroEntity.entity.transform.position;
			}
			return Vector3.zero;
		}
		return AzurWorld.AOI.m_ProbePos.GetValueOrDefault();
	}

	private void UpdateCameraViewData()
	{
		Camera main = Camera.main;
		m_CameraViewSnapshot.UpdateFromCamera(main);
	}

	public CameraViewData GetCameraViewData()
	{
		return m_CameraViewSnapshot.GetForWorker();
	}

	public static void DebugAOI()
	{
		WorldAOIMgr aOI = AzurWorld.AOI;
		if (aOI == null)
		{
			return;
		}
		MJLog.LogError("[AOI_DEBUG][DebugAOI]RangeGetter is [{0}]", aOI.RangeGetter.ToString(), ELogModule.AOI);
		MJLog.LogError("[AOI_DEBUG][DebugAOI]Player pos is [{0}]", aOI.m_ProbePos.GetValueOrDefault(), ELogModule.AOI);
		foreach (KeyValuePair<int, AOICalcData> item in aOI.m_AOIQuadTree.GetAllItemDict())
		{
			int key = item.Key;
			AOICalcData value = item.Value;
			AOIItemBase aOIItem = aOI.GetAOIItem(key);
			if (aOIItem == null)
			{
				MJLog.LogError("[AOI_DEBUG][DebugAOI][{0}][{1}][{2}][{3}] item is null", key, value.Bounds.Pos, value.Bounds.range, value.dist2D, ELogModule.AOI);
			}
			else
			{
				MJLog.LogError("[AOI_DEBUG][DebugAOI][{0}][{1}][{2}][{3}][{4}][{5}]", key, value.Bounds.Pos, value.Bounds.range, value.dist2D, value.isVisible, aOIItem.GetDebugInfo(), ELogModule.AOI);
			}
		}
	}

	public void SetBattleBlockExemptType(EWorldObjectType objectType, bool exempt)
	{
		if (exempt)
		{
			m_BattleBlockExemptTypes.Add(objectType);
		}
		else
		{
			m_BattleBlockExemptTypes.Remove(objectType);
		}
	}

	public void ClearBattleBlockExemptTypes()
	{
		m_BattleBlockExemptTypes.Clear();
	}

	public static bool IsBattleBlockKeepItem(AOIItemBase itemBase)
	{
		WorldAOIMgr aOI = AzurWorld.AOI;
		if (aOI == null || itemBase == null)
		{
			return false;
		}
		if (aOI.m_BattleBlockExemptTypes.Count > 0 && aOI.m_BattleBlockExemptTypes.Contains(itemBase.GetObjectType()))
		{
			return true;
		}
		if (IsTaskCreatedPlayableItem(itemBase))
		{
			return true;
		}
		if (BattleBlockKeepHandler != null)
		{
			return BattleBlockKeepHandler(itemBase);
		}
		return false;
	}

	private static bool IsTaskCreatedPlayableItem(AOIItemBase itemBase)
	{
		if (itemBase is AOIItemPlayable aOIItemPlayable)
		{
			return aOIItemPlayable.IsDynamic();
		}
		if (itemBase is AOIItem_PlayableObject aOIItem_PlayableObject)
		{
			PlayableUnit playableUnit = AzurWorld.PlayableUnitMgr?.GetUnit(aOIItem_PlayableObject.GetPlayableId());
			if (playableUnit != null)
			{
				return playableUnit.createReason == EPlayableCreateReason.Task;
			}
			return false;
		}
		return false;
	}

	public static bool IsPlayableKeepItem(AOIItemBase itemBase)
	{
		if (!IsTaskCreatedPlayableItem(itemBase))
		{
			return IsRunningPlayableItem(itemBase);
		}
		return true;
	}

	private static bool IsRunningPlayableItem(AOIItemBase itemBase)
	{
		int num = 0;
		if (itemBase is AOIItemPlayable aOIItemPlayable)
		{
			num = aOIItemPlayable.GetPlayableId();
		}
		else if (itemBase is AOIItem_PlayableObject aOIItem_PlayableObject)
		{
			num = aOIItem_PlayableObject.GetPlayableId();
		}
		if (num != 0 && AzurWorld.PlayableUnitMgr != null)
		{
			return AzurWorld.PlayableUnitMgr.IsPlayableRunning(num);
		}
		return false;
	}

	public static bool IsTaskCreatedItem(AOIItemBase itemBase)
	{
		WorldInstanceCreationData userData = itemBase.GetUserData();
		if (userData.isTaskCreate)
		{
			return true;
		}
		if (itemBase is AOIItemPlayable || itemBase is AOIItem_PlayableObject || userData.dynamic)
		{
			return false;
		}
		int logicId = itemBase.GetLogicId();
		if (logicId == 0)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(logicId, AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			return data.isstory == 1;
		}
		return false;
	}

	private static void EnsureUnblockRuleCache()
	{
		if (s_UnblockSpawnerIds != null)
		{
			return;
		}
		s_UnblockSpawnerIds = new HashSet<int>();
		s_UnblockSpawnerTypes = new HashSet<int>();
		foreach (KeyValuePair<int, TDUnblockRule> item in TDBaseTable<TDUnblockRuleTable, TDUnblockRule, int>.GetInstance())
		{
			TDUnblockRule value = item.Value;
			if (value.rowOffset != 0)
			{
				if (value.spawnerID > 0)
				{
					s_UnblockSpawnerIds.Add(value.spawnerID);
				}
				else if (value.spawnerType > 0)
				{
					s_UnblockSpawnerTypes.Add(value.spawnerType);
				}
			}
		}
	}

	public static bool IsUnblockRuleSpawner(int spawnerId)
	{
		if (spawnerId <= 0)
		{
			return false;
		}
		EnsureUnblockRuleCache();
		return s_UnblockSpawnerIds.Contains(spawnerId);
	}

	public static bool IsUnblockRuleSpawnerType(int objectType)
	{
		if (objectType <= 0)
		{
			return false;
		}
		EnsureUnblockRuleCache();
		return s_UnblockSpawnerTypes.Contains(objectType);
	}

	public static bool IsUnblockRuleItem(AOIItemBase itemBase)
	{
		int itemSpawnerId = GetItemSpawnerId(itemBase);
		if (IsUnblockRuleSpawner(itemSpawnerId))
		{
			return true;
		}
		int objectType = (int)itemBase.GetObjectType();
		if (objectType <= 0 && itemSpawnerId > 0)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(itemSpawnerId);
			if (data.rowOffset != 0)
			{
				objectType = data.objectType;
			}
		}
		return IsUnblockRuleSpawnerType(objectType);
	}

	private static int GetItemSpawnerId(AOIItemBase itemBase)
	{
		if (!(itemBase is AOIItemEnemy))
		{
			return itemBase.GetUserData().spawnerId;
		}
		int logicId = itemBase.GetLogicId();
		if (logicId <= 0)
		{
			return 0;
		}
		if (TDWorldmapTable.IsDynamicObject(logicId))
		{
			return (AzurWorld.service?.map)?.GetDynamicData(logicId).spawnerId ?? 0;
		}
		TDWorldmap data = TDWorldmapTable.GetData(logicId, AzurWorld.Instance.CurWorldId);
		if (data.rowOffset == 0)
		{
			return 0;
		}
		return data.spawnerId;
	}

	public void SetAllDisable(bool disable, EAOIDisableType disableType, EAOIDisableReason reason)
	{
		for (EAOICheckType eAOICheckType = EAOICheckType.ImportantMonster; eAOICheckType < EAOICheckType.Max; eAOICheckType++)
		{
			m_CondMgr.SetCheckTypeDisable(disable, eAOICheckType, disableType, reason);
		}
	}

	public void SetCheckTypeDisable(bool disable, EAOICheckType checkType, EAOIDisableType disableType, EAOIDisableReason reason)
	{
		if (checkType > EAOICheckType.None && checkType < EAOICheckType.Max)
		{
			m_CondMgr.SetCheckTypeDisable(disable, checkType, disableType, reason);
		}
	}

	public void BlockBattleItemShow(bool block)
	{
		if (block)
		{
			foreach (MonsterGroupBattleInfo nowBattleInfo in BattleManager.battleNormalCenter.GetNowBattleInfoList())
			{
				List<EnemyUnit> list = nowBattleInfo.enemyGroup?.GetEnemyUnitList();
				if (list == null)
				{
					continue;
				}
				foreach (EnemyUnit item in list)
				{
					if (item != null)
					{
						m_InBattleSIDList.Add(item.AOIItemSID);
						SetItemInBattle(item.AOIItemSID, inBattle: true);
					}
				}
			}
		}
		else
		{
			foreach (int inBattleSID in m_InBattleSIDList)
			{
				SetItemInBattle(inBattleSID, inBattle: false);
			}
			m_InBattleSIDList.Clear();
		}
		for (EAOICheckType eAOICheckType = EAOICheckType.ImportantMonster; eAOICheckType < EAOICheckType.Max; eAOICheckType++)
		{
			if (eAOICheckType != EAOICheckType.ImportantItem)
			{
				m_CondMgr.SetCheckTypeDisable(block, eAOICheckType, EAOIDisableType.ExceptIgnore, EAOIDisableReason.Battle);
			}
		}
	}

	public int AddExcludeRange(EAOIExcludeType exType, int exId, Vector3 pos, float range, float height = 5f, EAOIExcludeMode excludeMode = EAOIExcludeMode.Cache)
	{
		return m_AOIQuadTree.AddExcludeRange(exType, exId, pos, range, height, excludeMode);
	}

	public bool RemoveExcludeRange(int sId)
	{
		return m_AOIQuadTree.RemoveExcludeRange(sId);
	}

	public void SetItemInBattle(int sId, bool inBattle)
	{
		GetAOIItem(sId)?.SetInBattle(inBattle);
	}

	public void RefreshEntityEffectLOD()
	{
		foreach (KeyValuePair<int, AOIItemBase> item in m_AoiLoader.GetCreatedItemDict())
		{
			item.Value.RefreshEffectDist(isEntityLoaded: false);
		}
	}

	public static void FindEffectBelongEntity(EffectLODTool lodTool)
	{
		if (AzurWorld.AOI == null)
		{
			return;
		}
		foreach (KeyValuePair<int, AOIItemBase> item in AzurWorld.AOI.m_AoiLoader.GetCreatedItemDict())
		{
			if (item.Value.FindEffectBelongEntity(lodTool))
			{
				item.Value.RefreshEffectDist(isEntityLoaded: false);
			}
		}
	}

	public bool CheckAllDisable(EAOIDisableType disableType)
	{
		bool result = true;
		for (EAOICheckType eAOICheckType = EAOICheckType.ImportantMonster; eAOICheckType < EAOICheckType.Max; eAOICheckType++)
		{
			if (!m_CondMgr.IsCheckTypeDisableAll(eAOICheckType))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static bool CanCreate(AOIItemBase itemBase, AABB2D playerBounds)
	{
		if (AzurWorld.AOI == null)
		{
			return false;
		}
		EAOIOutOfRangeReason reason;
		return AzurWorld.AOI.m_CondMgr.CanCreate(itemBase, playerBounds, out reason);
	}

	public static void ChangeCount(bool add, AOIItemBase itemBase)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_CondMgr.ChangeCount(add, itemBase);
		}
	}

	public static void OnEntityCreate(AOIItemBase itemBase)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_CondMgr.OnEntityCreate(itemBase);
		}
	}

	public static void ChangeSpecialRange(int range)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_CondMgr.ChangeSpecialRange(range);
		}
	}

	public static int GetSpecialRange()
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		return AzurWorld.AOI.m_CondMgr.GetSpecialRange();
	}

	public static void DumpCheckType(EAOICheckType checkType)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_CondMgr.DumpCheckType(checkType);
		}
	}

	public static int GetCreateRange(EAOICheckType checkType)
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		return AzurWorld.AOI.m_CondMgr.GetCreateRange(checkType);
	}

	public static int GetCreateHeight(EAOICheckType checkType)
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		return AzurWorld.AOI.m_CondMgr.GetCreateHeight(checkType);
	}

	public static void ChangeCanCreateCount(EAOILogicType logicType, int createCount, EWorldObjectType objType = EWorldObjectType.None)
	{
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.m_CondMgr.ChangeCanCreateCount(logicType, objType, createCount);
		}
	}

	public static int GetCurCreateCount(EAOILogicType logicType)
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		return AzurWorld.AOI.m_CondMgr.GetCurCreateCount(logicType);
	}

	public static int GetCurCreateCount(EAOICheckType checkType)
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		return AzurWorld.AOI.m_CondMgr.GetCurCreateCount(checkType);
	}

	public static int GetIgnoreCount(EAOICheckType checkType)
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		return AzurWorld.AOI.m_CondMgr.GetIgnoreCount(checkType);
	}

	public static int GetWorldAOIDebugVisibleRange(EAOICheckType checkType)
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		if (WorldAOIDebugPanel.instance != null && WorldAOIDebugPanel.OpenSwitch)
		{
			PlayerPrefsUtility.GetInt("WorldAOIPanel_Param" + Enum.GetName(typeof(EAOICheckType), checkType) + "_Range", -1, forceNoEncrypt: true);
		}
		return PlayerPrefsUtility.GetInt("WorldAOIPanel_Param" + Enum.GetName(typeof(EAOICheckType), checkType) + "_Range", -1, forceNoEncrypt: true);
	}

	public static int GetWorldAOIDebugVisibleHeight(EAOICheckType checkType)
	{
		if (AzurWorld.AOI == null)
		{
			return 0;
		}
		return PlayerPrefsUtility.GetInt("WorldAOIPanel_Param" + Enum.GetName(typeof(EAOICheckType), checkType) + "_Height", -1, forceNoEncrypt: true);
	}

	public static string GetWorldAOIDebugDesc(EAOICheckType checkType)
	{
		if (AzurWorld.AOI == null)
		{
			return string.Empty;
		}
		return "count:" + AzurWorld.AOI.CondMgr.GetCurCreateCount(checkType) + "| cacheRange:" + GetWorldAOIDebugVisibleRange(checkType) + "| cacheHeight:" + GetWorldAOIDebugVisibleHeight(checkType);
	}

	public void RemoveItem(int itemSID)
	{
		if (itemSID == 0)
		{
			return;
		}
		if (m_AlwaysDict.Remove(itemSID, out var value))
		{
			if (value == null)
			{
				return;
			}
			m_AOIQuadTree.RemoveItem(value);
			m_AoiLoader.RemoveObj(value);
			AOIItemFactory.ReleaseAOIItem(value);
		}
		if (m_RangeCheckDict.Remove(itemSID, out value))
		{
			m_AOIQuadTree.RemoveItem(value);
			m_AoiLoader.RemoveObj(value);
			AOIItemFactory.ReleaseAOIItem(value);
		}
		if (m_BriefItemDataDict.Remove(itemSID, out var _))
		{
			m_AOIQuadTree.RemoveItem(itemSID);
		}
		m_PosChangeItemDict.TryRemove(itemSID, out var _);
		m_NeedRefreshPosItemDict.TryRemove(itemSID, out var _);
	}

	public int CreateBriefItem(AOIBaseInfo data, AOIWorldMapCreateData createData)
	{
		if (m_AOIQuadTree == null)
		{
			MJLog.LogError("[AOI] QuadTree not init yet.{0} {1} {2} {3}", data.logicType, createData.worldMapId, data.isAlways, data.pos, ELogModule.AOI);
			return 0;
		}
		int num = AOIItemFactory.NewSID();
		int invisibleHeight = RangeGetter.GetQualityData().invisibleHeight;
		if (m_AOIQuadTree.AddItem(num, new AABB2D(data.pos, data.aoiRange), iPosChange: false, iPlayerRange: false, EAOICalcType.Rect, data.ignoreAoiHeightLimit, invisibleHeight, data.isAlways, data.isSilentPosChange))
		{
			m_BriefItemDataDict.set_Item(num, createData);
		}
		return num;
	}

	public int CreateStp(int stpId, Vector3 position, float aoiRange, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall)
	{
		AOIBaseInfo aOIBaseInfo = new AOIBaseInfo
		{
			logicType = EAOILogicType.STP,
			isAlways = false,
			pos = position,
			aoiRange = aoiRange
		};
		AOIItemSTP aOIItemSTP = AOIItemFactory.CreateAOIItem(aOIBaseInfo.logicType) as AOIItemSTP;
		aOIItemSTP.Init(stpId, afterCreateCall, beforeDestroyCall);
		aOIItemSTP.SetPos(aOIBaseInfo.pos);
		aOIItemSTP.SetAOIRange(aOIBaseInfo.aoiRange);
		aOIItemSTP.SetIgnoreHeight(ignore: true);
		return AddToContainer(aOIBaseInfo.isAlways, aOIItemSTP);
	}

	public int CreateEmp(AOIBaseInfo baseData, int empId, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall)
	{
		AOIItemEMP aOIItemEMP = AOIItemFactory.CreateAOIItem(baseData.logicType) as AOIItemEMP;
		aOIItemEMP.Init(empId, baseData, afterCreateCall, beforeDestroyCall);
		aOIItemEMP.SetPos(baseData.pos);
		aOIItemEMP.SetAOIRange(baseData.aoiRange);
		aOIItemEMP.SetIgnoreHeight(baseData.ignoreAoiHeightLimit);
		return AddToContainer(baseData.isAlways, aOIItemEMP);
	}

	public int CreateEEP(int eepId, Vector3 position, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall)
	{
		AOIBaseInfo data = new AOIBaseInfo
		{
			logicType = EAOILogicType.EEP,
			isAlways = false,
			pos = position
		};
		AOIItemEEP aOIItemEEP = AOIItemFactory.CreateAOIItem(data.logicType) as AOIItemEEP;
		aOIItemEEP.Init(eepId, data, afterCreateCall, beforeDestroyCall);
		return AddToContainer(isAlways: false, aOIItemEEP);
	}

	public int CreateRangeCheck(AOIBaseInfo baseData, Action<int, bool> inRangeChange, bool ignorePlayerRange)
	{
		AOIItemRangeCheck aOIItemRangeCheck = AOIItemFactory.CreateAOIItem(baseData.logicType) as AOIItemRangeCheck;
		aOIItemRangeCheck.Init(baseData, inRangeChange, ignorePlayerRange, EAOICalcType.Circle);
		aOIItemRangeCheck.SetPos(baseData.pos);
		aOIItemRangeCheck.SetAOIRange(baseData.aoiRange);
		aOIItemRangeCheck.SetIgnoreHeight(baseData.ignoreAoiHeightLimit);
		return AddToContainer(baseData.isAlways, aOIItemRangeCheck);
	}

	public int CreateRangeCheck(AOIBaseInfo baseData, Vector3 min, Vector3 max, Action<int, bool> inRangeChange, bool ignorePlayerRange)
	{
		AOIItemRangeCheck aOIItemRangeCheck = AOIItemFactory.CreateAOIItem(baseData.logicType) as AOIItemRangeCheck;
		aOIItemRangeCheck.Init(baseData, inRangeChange, ignorePlayerRange, EAOICalcType.Rect);
		aOIItemRangeCheck.SetBounds(min, max);
		return AddToContainer(baseData.isAlways, aOIItemRangeCheck);
	}

	public void CalcImmediately(int sId)
	{
		AOIItemBase value;
		if (m_AOIQuadTree == null || !m_AOIQuadTree.IsInitialized)
		{
			MJLog.LogError("[AOI_DEBUG] CalcImmediately failed: AOI not initialized. sid:{0}", sId, ELogModule.AOI);
		}
		else if (m_RangeCheckDict.TryGetValue(sId, out value) || m_AlwaysDict.TryGetValue(sId, out value))
		{
			Vector3 probePos = m_ProbePos.GetValueOrDefault();
			if (m_ProbePosGetter != null)
			{
				probePos = m_ProbePosGetter.GetPos();
			}
			m_AOIQuadTree.CalcImmediately(sId, probePos);
			m_AoiLoader.Update();
		}
	}

	public int CreatePlayableNode(AOIBaseInfo baseData, PlayableUnitNodeCreateData createData)
	{
		AOIItemPlayable aOIItemPlayable = AOIItemFactory.CreateAOIItem(baseData.logicType) as AOIItemPlayable;
		aOIItemPlayable.Init(baseData, createData);
		aOIItemPlayable.SetPos(baseData.pos);
		aOIItemPlayable.SetAOIRange(baseData.aoiRange);
		aOIItemPlayable.SetIgnoreHeight(baseData.ignoreAoiHeightLimit);
		return AddToContainer(baseData.isAlways, aOIItemPlayable);
	}

	public int CreatePlayableObjectEntity(AOIBaseInfo baseData, PlayableObjectEntityCreateData createData)
	{
		AOIItem_PlayableObject aOIItem_PlayableObject = AOIItemFactory.CreateAOIItem(baseData.logicType) as AOIItem_PlayableObject;
		aOIItem_PlayableObject.Init(baseData, createData);
		aOIItem_PlayableObject.SetPos(baseData.pos);
		aOIItem_PlayableObject.SetBoxColliderAABB(baseData.pos, baseData.aoiRange);
		aOIItem_PlayableObject.SetIgnoreHeight(baseData.ignoreAoiHeightLimit);
		return AddToContainer(baseData.isAlways, aOIItem_PlayableObject);
	}

	public void SetIgnoreRangeCheck(int sId, bool ignore, bool createImmediate = true)
	{
		if (m_RangeCheckDict.TryGetValue(sId, out var value))
		{
			value.SetIgnoreRangeCheck(ignore, createImmediate);
		}
		else if (m_AlwaysDict.TryGetValue(sId, out value))
		{
			value.SetIgnoreRangeCheck(ignore, createImmediate);
		}
	}

	public void SetRecvSvrSync(int sId, ESvrObjPresenceState state, bool refresh)
	{
		if (GetAOIItem(sId) is AOIItemEnemy aOIItemEnemy)
		{
			aOIItemEnemy.SetRecvSvrSync(state, refresh);
		}
	}

	public void SetNpcSpawnRotation(int sId, Quaternion rotation)
	{
		AOIItemBase aOIItem = GetAOIItem(sId);
		if (aOIItem is AOIItemNPC aOIItemNPC)
		{
			aOIItemNPC.SetSpawnRotation(rotation);
		}
		else if (aOIItem is AOIItem_SimplifiedNPC aOIItem_SimplifiedNPC)
		{
			aOIItem_SimplifiedNPC.SetSpawnRotation(rotation);
		}
	}

	public void SetPos(int sId, Vector3 position, bool internalUpdate = false)
	{
		AOIWorldMapCreateData value2;
		if (m_RangeCheckDict.TryGetValue(sId, out var value))
		{
			value.SetPos(position, internalUpdate);
		}
		else if (m_BriefItemDataDict.TryGetValue(sId, out value2))
		{
			m_AOIQuadTree.RefreshBounds(sId, position);
		}
		else if (m_AlwaysDict.TryGetValue(sId, out value))
		{
			value.SetPos(position, internalUpdate);
		}
	}

	public bool SetParent(int sId, int parentSID)
	{
		if (m_RangeCheckDict.TryGetValue(sId, out var value))
		{
			return value.SetParentId(parentSID);
		}
		if (m_AlwaysDict.TryGetValue(sId, out value))
		{
			return value.SetParentId(parentSID);
		}
		return false;
	}

	public int CreateWorldEntity(AOIBaseInfo baseData, WorldInstanceCreationData createData)
	{
		AOIItemBase aOIItemBase = AOIItemFactory.CreateAOIItem(baseData.logicType);
		aOIItemBase.Init(baseData, createData);
		aOIItemBase.SetPos(baseData.pos);
		aOIItemBase.SetBoxColliderAABB(baseData.pos, baseData.aoiRange);
		aOIItemBase.SetIgnoreHeight(baseData.ignoreAoiHeightLimit);
		aOIItemBase.SetSlientPosChange(baseData.isSilentPosChange);
		return AddToContainer(baseData.isAlways, aOIItemBase);
	}

	public void CreateEnemeyEntity(int sId)
	{
		if (GetAOIItem(sId) is AOIItemEnemy aOIItemEnemy)
		{
			aOIItemEnemy.CreateMonsterEntity();
		}
	}

	public int CreateEnemy(EnemyUnitKey createArgs, Vector3 position, int specialKiboType, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall, ref Action clearCachePos, LoadPriority loadPriority, Func<(bool, LoadPriority)> getLoadPriorityFunc = null, float aoiRange = 0f, bool isAoiHeight = false, EAOIItemCreateSource createSource = EAOIItemCreateSource.Unknown, int createSourceExpandData = 0, bool isFromSvrSync = false, ESvrObjPresenceState state = ESvrObjPresenceState.None, bool isLocalDirectCreate = false)
	{
		AOIBaseInfo aOIBaseInfo = new AOIBaseInfo
		{
			logicType = EAOILogicType.Enemy,
			isAlways = false,
			pos = position,
			aoiRange = aoiRange,
			ignoreAoiHeightLimit = isAoiHeight,
			createSourceExpandData = createSourceExpandData
		};
		AOIItemEnemy aOIItemEnemy = AOIItemFactory.CreateAOIItem(aOIBaseInfo.logicType) as AOIItemEnemy;
		aOIItemEnemy.Init(createArgs, specialKiboType, afterCreateCall, beforeDestroyCall, ref clearCachePos, createSource, loadPriority, getLoadPriorityFunc);
		aOIItemEnemy.SetFromSvrSync(isFromSvrSync);
		aOIItemEnemy.SetLocalDirectCreate(isLocalDirectCreate);
		aOIItemEnemy.SetGameType((m_Shell != null) ? m_Shell.config.entryType : EEntryType.Game, AzurWorld.Instance.IsWorldmapObjectNeedSync);
		aOIItemEnemy.SetPos(aOIBaseInfo.pos);
		aOIItemEnemy.SetAOIRange(aOIBaseInfo.aoiRange);
		aOIItemEnemy.SetIgnoreHeight(aOIBaseInfo.ignoreAoiHeightLimit);
		aOIItemEnemy.TryAddBossExcludeRange();
		aOIItemEnemy.SetRecvSvrSync(state);
		return AddToContainer(aOIBaseInfo.isAlways, aOIItemEnemy);
	}

	public int CreateOtherPlayerEntity(AOIBaseInfo baseData, uint playerRid, Func<int, uint, OtherPlayerData> onPlayerInRange, Action<int, uint> onPlayerOutOfRange)
	{
		AOIItemOtherPlayer aOIItemOtherPlayer = AOIItemFactory.CreateAOIItem(baseData.logicType) as AOIItemOtherPlayer;
		aOIItemOtherPlayer.Init(playerRid, baseData, onPlayerInRange, onPlayerOutOfRange);
		aOIItemOtherPlayer.SetPos(baseData.pos);
		aOIItemOtherPlayer.SetAOIRange(baseData.aoiRange);
		aOIItemOtherPlayer.SetIgnoreHeight(baseData.ignoreAoiHeightLimit);
		aOIItemOtherPlayer.SetIgnoreView(baseData.ignoreView);
		return AddToContainer(baseData.isAlways, aOIItemOtherPlayer);
	}

	public IReadOnlyDictionary<int, AOIItemBase> GetRangeCheckDict()
	{
		return m_RangeCheckDict;
	}

	private int AddToContainer(bool isAlways, AOIItemBase item)
	{
		int sID = item.GetSID();
		if (isAlways)
		{
			m_AlwaysDict.set_Item(sID, item);
		}
		else
		{
			m_RangeCheckDict.set_Item(sID, item);
		}
		m_AOIQuadTree.AddItem(item);
		return sID;
	}

	public void SetVATInstanceSwitchBlock(int sId, bool isBlocked)
	{
		if (!m_RangeCheckDict.TryGetValue(sId, out var value))
		{
			m_AlwaysDict.TryGetValue(sId, out value);
		}
		if (value != null)
		{
			(value as AOIItem_SimplifiedNPC)?.SetInstanceSwitchBlock(isBlocked);
		}
	}

	private void StartAOIThread()
	{
		if (_cts != null)
		{
			_cts.Dispose();
		}
		_cts = new CancellationTokenSource();
		_workerThread = new Thread(ThreadLoop)
		{
			IsBackground = true,
			Name = "AOIWorker"
		};
		_workerThread.Start(_cts.Token);
	}

	private void ThreadLoop(object obj)
	{
		CancellationToken cancellationToken = (CancellationToken)obj;
		int millisecondsTimeout = 300;
		while (!cancellationToken.IsCancellationRequested)
		{
			try
			{
				CalcAOIVisible();
			}
			catch (Exception)
			{
			}
			if (cancellationToken.WaitHandle.WaitOne(millisecondsTimeout))
			{
				break;
			}
		}
	}

	public void StopAOI()
	{
		_cts?.Cancel();
		_cts?.Dispose();
		_cts = null;
		_workerThread = null;
	}

	private void CalcAOIVisible()
	{
		if (m_AOIQuadTree != null && m_ProbePos.HasValue && m_AoiLoadState == EAOILoadState.PrepareDone)
		{
			Vector3 probePos = m_ProbePos.GetValueOrDefault();
			if (m_ProbePosGetter != null)
			{
				probePos = m_ProbePosGetter.GetPos();
			}
			m_AOIQuadTree.OnVisit(probePos);
		}
	}
}
