using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine.Rendering;
using XLua;

namespace Azur.Gameplay.NestCoop;

public class NestCoopManager : BasePlay<ENestCoopEvent>, IPhaseTransition, IPhaseDataAccess
{
	private Dictionary<ENestCoopPhaseType, INestCoopPhase> m_Phases;

	private INestCoopPhase m_CurrentPhase;

	private NestCoopFlowController m_FlowController;

	private NestCoopDataHandler m_DataHandler;

	private bool m_IsInitialized;

	private NestCoopServerData m_ServerData;

	private IStatusToPhaseMapper m_StatusMapper;

	private NestCoopStatus m_LastStatus;

	private ENestCoopPhaseType? m_PendingPhaseTransition;

	private bool isCreateBoss;

	private int m_nestGuideId = -1;

	public const int NEST_GUIDE_LEVEL = 901;

	public const int NEST_GUIDE_SITE = 3;

	private bool m_isWait = true;

	private bool m_IsRefreshReconnectCreateBoss;

	private bool m_IsRefreshReconnectCrateOtherEntity;

	public ENestCoopPhaseType CurrentPhaseType => m_CurrentPhase?.PhaseType ?? ENestCoopPhaseType.Init;

	public bool IsRunning
	{
		get
		{
			if (m_IsInitialized && m_CurrentPhase != null)
			{
				return m_CurrentPhase.IsRunning;
			}
			return false;
		}
	}

	public NestCoopDataHandler DataHandler => m_DataHandler;

	public NestCoopModuleAdapter ModuleAdapter { get; }

	NestCoopDataHandler IPhaseDataAccess.DataHandler => m_DataHandler;

	public int GetNestCoopId
	{
		get
		{
			if (m_ServerData == null || m_ServerData.NestCoopCampaign == null)
			{
				return 0;
			}
			return (int)m_ServerData.NestCoopCampaign.dungeonId;
		}
	}

	public NestCoopStatus GetNestCoopStatus => m_ServerData.GetServerStatus;

	public NestCoopFinReason GetCoopFinReason => m_ServerData.GetFinReason;

	public int GetStateStartTime
	{
		get
		{
			if (m_ServerData?.NestCoopInfo == null)
			{
				return 0;
			}
			return (int)m_ServerData.NestCoopInfo.stateStartTime;
		}
	}

	public int GetStateEndTime
	{
		get
		{
			if (m_ServerData?.NestCoopInfo == null)
			{
				return 0;
			}
			return (int)m_ServerData.NestCoopInfo.stateEndTime;
		}
	}

	public int GetStartTime
	{
		get
		{
			if (m_ServerData?.NestCoopInfo == null)
			{
				return 0;
			}
			return (int)m_ServerData.NestCoopInfo.startTime;
		}
	}

	public int GetEndTime
	{
		get
		{
			if (m_ServerData?.NestCoopInfo == null)
			{
				return 0;
			}
			return (int)m_ServerData.NestCoopInfo.endTime;
		}
	}

	public int GetMapId
	{
		get
		{
			if (m_ServerData?.NestCoopInfo == null || m_ServerData.NestCoopCampaign == null)
			{
				return 0;
			}
			return (int)m_ServerData.NestCoopCampaign.dungeonSceneId;
		}
	}

	public NestCoopSummonInfo GetSummonInfo => m_ServerData?.SummonInfo;

	public NestCoopInfo GetNestCoopInfo => m_ServerData?.NestCoopInfo;

	public NestCoopStat GetNestCoopStat => m_ServerData?.NestCoopStat;

	public NestCoopServerData GetServerData => m_ServerData;

	public int nestGuideId
	{
		get
		{
			if (m_nestGuideId == -1)
			{
				TDGame data = TDGameTable.GetData("NESTCOOP_TUTORIAL_GUIDEID");
				m_nestGuideId = ((!data.IsEmpty()) ? data.intVal : 0);
			}
			return m_nestGuideId;
		}
	}

	public void EndScene()
	{
		OnInit();
		m_IsInitialized = true;
	}

	public void LeaveScene()
	{
		AzurWorld.NestCoopKiboDuelMgr.Quit();
		OnRemoveEvent();
		AzurWorld.MultiTeamMgr.ClearEndData();
		OnReset();
	}

	void IPhaseTransition.RequestTransition(ENestCoopPhaseType targetPhase)
	{
		TransitionToPhase(targetPhase);
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_IsInitialized)
		{
			m_FlowController?.Update(deltaTime);
		}
	}

	public void TransitionToPhase(ENestCoopPhaseType phaseType)
	{
		if ((m_CurrentPhase == null || m_CurrentPhase.PhaseType != phaseType) && m_Phases.TryGetValue(phaseType, out var value))
		{
			if (m_CurrentPhase != null && m_CurrentPhase.IsRunning)
			{
				m_CurrentPhase.OnExit();
			}
			m_CurrentPhase = value;
			m_CurrentPhase.OnEnter();
			ENestCoopEvent? eventTypeFromPhaseType = GetEventTypeFromPhaseType(phaseType);
			if (eventTypeFromPhaseType.HasValue)
			{
				Dispatch(eventTypeFromPhaseType.Value);
			}
		}
	}

	private ENestCoopEvent? GetEventTypeFromPhaseType(ENestCoopPhaseType phaseType)
	{
		return phaseType switch
		{
			ENestCoopPhaseType.Init => (ENestCoopEvent?)ENestCoopEvent.Init, 
			ENestCoopPhaseType.Waiting => ENestCoopEvent.Waiting, 
			ENestCoopPhaseType.Performance => ENestCoopEvent.Performance, 
			ENestCoopPhaseType.Battle => ENestCoopEvent.Battle, 
			ENestCoopPhaseType.Result => ENestCoopEvent.Result, 
			ENestCoopPhaseType.StarSettle => ENestCoopEvent.StarSettle, 
			ENestCoopPhaseType.Reward => ENestCoopEvent.Reward, 
			ENestCoopPhaseType.End => ENestCoopEvent.End, 
			_ => null, 
		};
	}

	public void OnNetworkMessageTransition(ENestCoopPhaseType phaseType)
	{
		TransitionToPhase(phaseType);
	}

	internal INestCoopPhase GetCurrentPhase()
	{
		return m_CurrentPhase;
	}

	public INestCoopPhase GetPhase(ENestCoopPhaseType phaseType)
	{
		m_Phases.TryGetValue(phaseType, out var value);
		return value;
	}

	public void HandleServerData()
	{
		if (!m_IsInitialized)
		{
			return;
		}
		if (m_ServerData?.NestCoopInfo != null)
		{
			NestCoopStatus status = m_ServerData.NestCoopInfo.status;
			if (status != m_LastStatus)
			{
				m_LastStatus = status;
				CheckStatusAndTransition(status);
			}
		}
		Dispatch(ENestCoopEvent.SyncServerData);
	}

	public void SetStatusMapper(IStatusToPhaseMapper mapper)
	{
		m_StatusMapper = mapper ?? new NestCoopStatusToPhaseMapper();
	}

	public void QuitNestCoop()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignQuit);
	}

	private void CheckStatusAndTransition(NestCoopStatus status)
	{
		if (m_StatusMapper == null)
		{
			m_StatusMapper = new NestCoopStatusToPhaseMapper();
		}
		ENestCoopPhaseType phaseByStatus = m_StatusMapper.GetPhaseByStatus(status);
		switch (phaseByStatus)
		{
		default:
			if (!CheckBossIsCrate() && !isCreateBoss)
			{
				m_PendingPhaseTransition = phaseByStatus;
				return;
			}
			break;
		case ENestCoopPhaseType.Init:
			break;
		case ENestCoopPhaseType.None:
			return;
		}
		TransitionToPhase(phaseByStatus);
		m_PendingPhaseTransition = null;
	}

	public void SetCSKiboSummonSyncInfo(NestCoopSummonInfo info)
	{
		if (m_ServerData == null)
		{
			m_ServerData = new NestCoopServerData();
		}
		m_ServerData.SetSummonInfo(info);
	}

	public void SetNestCoopInfo(NestCoopInfo info)
	{
		if (m_ServerData == null)
		{
			m_ServerData = new NestCoopServerData();
		}
		NestCoopStatus nestCoopStatus = info?.status ?? NestCoopStatus.NccsNone;
		if (nestCoopStatus != m_LastStatus)
		{
			m_LastStatus = nestCoopStatus;
			m_ServerData.SetNestCoopInfo(info);
			CheckStatusAndTransition(nestCoopStatus);
		}
		else
		{
			m_ServerData.SetNestCoopInfo(info);
		}
	}

	public void SetNestCoopStat(NestCoopStat info)
	{
		if (m_ServerData == null)
		{
			m_ServerData = new NestCoopServerData();
		}
		m_ServerData.SetNestCoopStat(info);
	}

	public void SetNestCoopCampaign(SCNestCoopCampaign info)
	{
		if (m_ServerData == null)
		{
			m_ServerData = new NestCoopServerData();
		}
		m_ServerData.SetNestCoopCampaign(info);
		m_isWait = true;
	}

	public void SetNestCoopPlayerState(NestCoopPlayerStateInfo info)
	{
		if (m_ServerData == null)
		{
			m_ServerData = new NestCoopServerData();
		}
		m_ServerData.SetNestCoopPlayerStateInfo(info);
	}

	public void SetNestCoopStarlinkResult(NestCoopStarlinkResult info)
	{
		MultiNestExternalData multiTeamExternalData = AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>();
		if (multiTeamExternalData == null)
		{
			return;
		}
		if (info.result == NestCoopStarlinkStatus.NcslsSucc)
		{
			Lens.Gameplay.UI.PetData petData = new Lens.Gameplay.UI.PetData(info.petInfo.guid);
			petData.Populate(info.petInfo);
			petData.guid = (ulong)info.playerId;
			if (info.playerId == AzurWorld.playerMgr.myPlayerId)
			{
				LuaShitManager.L_PetStore.DoFunc<PetbaseInfo, LuaTable>("setTmpPetItem", info.petInfo);
			}
			multiTeamExternalData.UpdateSingleEndData((ulong)info.playerId, ECatchType.Catch, isNpc: false, petData);
		}
		else if (info.result == NestCoopStarlinkStatus.NcslsFail)
		{
			multiTeamExternalData.UpdateSingleEndData((ulong)info.playerId, ECatchType.NoCatch, isNpc: false, null);
		}
		else if (info.result == NestCoopStarlinkStatus.NcslsAbort)
		{
			multiTeamExternalData.UpdateSingleEndData((ulong)info.playerId, ECatchType.Fail, isNpc: false, null);
			if (info.playerId == AzurWorld.playerMgr.myPlayerId)
			{
				InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
				AzurWorld.PetCatchManagerMgr.ExitMultiplePetCatchStep();
			}
		}
		if (info.result != NestCoopStarlinkStatus.NcslsAbort && AzurWorld.PetCatchManagerMgr.IsNestCoopPetCatch())
		{
			AzurWorld.PetCatchManagerMgr.MultipleReceivePetCatch(info.result == NestCoopStarlinkStatus.NcslsSucc, 0.8f, info.playerId, info.petCatchItem);
		}
	}

	public void SyncMapPlayerWorldBuff(MapPlayerWorldBuffSync info)
	{
		int num = 8002;
		foreach (MapPlayerWorldBuffUpdate updateList in info.updateLists)
		{
			uint playerId = updateList.playerId;
			uint deleteGuid = updateList.deleteGuid;
			if (deleteGuid == 0)
			{
				uint buffId = updateList.info.buffId;
				uint guid = updateList.info.guid;
				if (buffId == num)
				{
					AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.UpdateCatchBuffData(playerId, isAdd: true, guid);
				}
			}
			else
			{
				AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.UpdateCatchBuffData(playerId, isAdd: false, deleteGuid);
			}
		}
	}

	public NestCoopPlayerState GetPlayerState(int playerId)
	{
		if (m_ServerData == null)
		{
			return NestCoopPlayerState.NcpsNone;
		}
		return m_ServerData.GetPlayerState(playerId);
	}

	protected override void OnCreate()
	{
		m_FlowController = new NestCoopFlowController(this);
		m_Phases = new Dictionary<ENestCoopPhaseType, INestCoopPhase>
		{
			{
				ENestCoopPhaseType.Init,
				new NestCoopInitPhase(this, this)
			},
			{
				ENestCoopPhaseType.Waiting,
				new NestCoopWaitingPhase(this, this)
			},
			{
				ENestCoopPhaseType.Performance,
				new NestCoopPerformancePhase(this, this)
			},
			{
				ENestCoopPhaseType.Battle,
				new NestCoopBattlePhase(this, this)
			},
			{
				ENestCoopPhaseType.Result,
				new NestCoopResultPhase(this, this)
			},
			{
				ENestCoopPhaseType.StarSettle,
				new NestCoopStarSettlePhase(this, this)
			},
			{
				ENestCoopPhaseType.Reward,
				new NestCoopRewardPhase(this, this)
			},
			{
				ENestCoopPhaseType.End,
				new NestCoopEndPhase(this, this)
			}
		};
	}

	protected override void OnDispose()
	{
		m_Phases?.Clear();
		m_Phases = null;
		m_FlowController = null;
		OnReset();
	}

	private void OnReset()
	{
		if (m_CurrentPhase != null && m_CurrentPhase.IsRunning)
		{
			m_CurrentPhase.OnExit();
		}
		m_CurrentPhase = null;
		m_DataHandler?.Clear();
		m_DataHandler = null;
		m_ServerData?.Clear();
		m_ServerData = null;
		m_StatusMapper = null;
		m_LastStatus = NestCoopStatus.NccsNone;
		m_PendingPhaseTransition = null;
		m_IsInitialized = false;
		isCreateBoss = false;
		OnRemoveEvent();
	}

	private new void OnInit()
	{
		AzurWorld.NestCoopKiboDuelMgr.CreateBattleFieldEntity(OnCreateFsmCallback);
		if (CheckBossIsCrate())
		{
			isCreateBoss = true;
			NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoadFinish);
		}
		else
		{
			OnAddEvent();
		}
		if (GetNestCoopStatus != NestCoopStatus.NccsLose && GetNestCoopStatus != NestCoopStatus.NccsWin && GetNestCoopStatus != NestCoopStatus.NccsQuit && GetNestCoopStatus != NestCoopStatus.NccsQuitTimeout)
		{
			OnCreateFsmCallback(null);
		}
	}

	private void OnCreateFsmCallback(EntityHandle handle)
	{
		if ((CheckBossIsCrate() || isCreateBoss) && m_PendingPhaseTransition.HasValue)
		{
			ENestCoopPhaseType value = m_PendingPhaseTransition.Value;
			m_PendingPhaseTransition = null;
			TransitionToPhase(value);
		}
		else
		{
			CheckStatusAndTransition(m_ServerData.GetServerStatus);
		}
	}

	private void OnAddEvent()
	{
		EntityManager.entityBirthHandler.Add(OnEntityBirthHandler);
	}

	private void OnRemoveEvent()
	{
		EntityManager.entityBirthHandler.Remove(OnEntityBirthHandler);
	}

	private void OnEntityBirthHandler(EntityHandle obj)
	{
		if (obj.GetEntity<KiBoBossEntity>() != null)
		{
			isCreateBoss = true;
			OnRemoveEvent();
			NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoadFinish);
			if (m_PendingPhaseTransition.HasValue)
			{
				ENestCoopPhaseType value = m_PendingPhaseTransition.Value;
				m_PendingPhaseTransition = null;
				TransitionToPhase(value);
			}
		}
	}

	private bool CheckBossIsCrate()
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		for (int i = 0; i < allAliveEntity.Count; i++)
		{
			if (allAliveEntity.get_Item(i).GetEntity<KiBoBossEntity>() != null)
			{
				return true;
			}
		}
		return false;
	}

	public bool NeedGuide()
	{
		if (!LuaShitManager.GuideManager.DoFunc<bool>("canStartGuide"))
		{
			return false;
		}
		if (nestGuideId > 0 && TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>.GetData(nestGuideId) != null && !WorldAdapter.GetIsGuidComplete(nestGuideId, isCheckOne: false))
		{
			return true;
		}
		return false;
	}

	public void ShowGuideTip()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("multiteamhub_nestcoop_trail_window_1");
		pageCommonTipParams.confirmCallback = EnterGuideLevel;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public void EnterGuideLevel()
	{
		AzurWorld.MultiTeamMgr.ReqCreateTeam(901, EMultiTeamType.MultiNest, 3);
	}

	private void OnEntityBossBirthHandler(EntityHandle obj)
	{
		KiBoBossEntity entity = obj.GetEntity<KiBoBossEntity>();
		bool flag = false;
		if (!m_IsRefreshReconnectCrateOtherEntity)
		{
			flag = CheckTeamEntity();
		}
		if (flag && m_IsRefreshReconnectCreateBoss)
		{
			EntityManager.entityBirthHandler.Remove(OnEntityBossBirthHandler);
			AzurWorld.PetCatchManagerMgr.RefreshReconnect();
			m_IsRefreshReconnectCreateBoss = false;
			m_IsRefreshReconnectCrateOtherEntity = false;
		}
		else if (entity != null)
		{
			m_IsRefreshReconnectCreateBoss = true;
			if (m_IsRefreshReconnectCrateOtherEntity)
			{
				EntityManager.entityBirthHandler.Remove(OnEntityBossBirthHandler);
				AzurWorld.PetCatchManagerMgr.RefreshReconnect();
				m_IsRefreshReconnectCreateBoss = false;
				m_IsRefreshReconnectCrateOtherEntity = false;
			}
		}
	}

	private bool CheckTeamEntity()
	{
		if (!m_isWait)
		{
			return false;
		}
		List<long> playerIdList = ListPool<long>.Get();
		if (PlayerUnitHelper.GetPlayerTeamHero(ref playerIdList))
		{
			if (playerIdList.Count != m_ServerData.GetPlayerCount)
			{
				return false;
			}
			for (int i = 0; i < playerIdList.Count; i++)
			{
				EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(PlayerHelper.GetInternalData(playerIdList.get_Item(i)).heroGuid);
				if (aliveEntityByUUID == null || aliveEntityByUUID.entity == null || aliveEntityByUUID.entity.data == null)
				{
					return false;
				}
			}
		}
		m_IsRefreshReconnectCrateOtherEntity = true;
		return true;
	}

	public void GMSwitchPhase(int phase)
	{
		TransitionToPhase((ENestCoopPhaseType)phase);
	}
}
