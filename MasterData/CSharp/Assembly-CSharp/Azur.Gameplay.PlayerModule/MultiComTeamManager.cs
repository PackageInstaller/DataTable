using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Azur.Gameplay.PlayerModule;

public class MultiComTeamManager : BasePlay<EPlayerEvent>
{
	private MultiEnumChange m_MultiEnumChange = new MultiEnumChange();

	private MultiNetComponent m_MultiNetComponent = new MultiNetComponent();

	private TimerComponent m_TimerComponent;

	public MultiFlyMsgLimit m_MultiFlyMsgLimit = new MultiFlyMsgLimit();

	private const int NEST_GUIDE_LEVEL = 901;

	public const int NEST_GUIDE_SITE = 3;

	private MultiTeamExternalData m_MultiTeamExternalData;

	private bool m_blockAcceptInvite;

	private int m_blockAcceptInviteTimerId;

	private readonly string m_Lv = "Lv.{0} {1}";

	private const int MAX_STAR_CONDITION_NUM = 3;

	private const string MULTIPLE_TEAM_PAGE_NAME = "PageMultipleTeam";

	private const string DUNGEON_ENTRUST_ENTRANCE_PAGE_NAME = "pageDungeonEntrustEntrance";

	private const string MAIN_CITY_PAGE_NAME = "pageMainCity";

	private const string LOADING_NAME = "loading";

	private const string NETWORK_NAME = "pageNetworkWaiting";

	private bool m_needCheckFirstOpenPage;

	private TDUiView m_multipleTeamPageUIViewCfg;

	private MultipleTeamSettingData m_multipleTeamSettingData = new MultipleTeamSettingData();

	private AssetPreloader m_multipleTeamScenePreloader;

	private const float MULTIPLE_TEAM_SCENE_PRELOAD_EXPIRE = 60f;

	private bool m_hasOpenedMultiple;

	private PageDungeonEntrustEntranceParam m_pendingEntrustEntranceParam;

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public bool InTransfer { get; private set; }

	protected override void OnInit()
	{
		base.OnInit();
		m_MultiFlyMsgLimit.Init();
		_InitDungeonTeam();
	}

	protected override void OnDispose()
	{
		m_MultiFlyMsgLimit.Destroy();
		_DisposeDungeonTeam();
		_StopBlockAcceptInviteTimer();
		base.OnDispose();
	}

	public bool TryGetMultiDataByPosition(EMultiTeamType teamType, int position, out MultTeamNumData data)
	{
		data = null;
		if (!IsTeamType(teamType))
		{
			return false;
		}
		return m_MultiTeamStore.TryGetTeamData(position, out data);
	}

	public bool TryGetMultiDataByPlayerId(EMultiTeamType teamType, ulong playerId, out MultTeamNumData data)
	{
		data = null;
		if (!IsTeamType(teamType))
		{
			return false;
		}
		return m_MultiTeamStore.TryGetTeamDatByPlayerId((int)playerId, out data);
	}

	public bool TryGetSelfDataByPlayerId(EMultiTeamType teamType, out MultTeamNumData data)
	{
		data = null;
		if (!IsTeamType(teamType))
		{
			return false;
		}
		return m_MultiTeamStore.GetSelfTeamData(out data);
	}

	public void GetAllTeamData(EMultiTeamType teamType, ref List<MultTeamNumData> dataList)
	{
		if (IsTeamType(teamType))
		{
			m_MultiTeamStore.GetAllTeamData(ref dataList);
		}
	}

	public int GetCurrentTeamCount(EMultiTeamType teamType)
	{
		if (!IsTeamType(teamType))
		{
			return 0;
		}
		return m_MultiTeamStore.GetTeamCount();
	}

	public bool GetIsPlayerInNestTeam()
	{
		return GetCurrentTeamCount(EMultiTeamType.MultiNest) != 0;
	}

	public int GetPlayerGetLikeNumber(ulong playerId)
	{
		return m_MultiTeamStore.GetPlayerGetLikeNumber(playerId);
	}

	public int GetCurrentTeamId()
	{
		return m_MultiTeamStore.m_CurrentTeamId;
	}

	public EMultiTeamType GetTeamType()
	{
		return m_MultiTeamStore.GetCurrentMultiTeamType();
	}

	public T GetMultiTeamExternalData<T>() where T : MultiTeamExternalData
	{
		if (m_MultiTeamExternalData == null)
		{
			T externalData = ClassManager.Get<T>();
			InitSelfData(externalData);
		}
		_ = m_MultiTeamExternalData is T;
		return m_MultiTeamExternalData as T;
	}

	public void ClearEndData()
	{
		m_MultiTeamStore.ClearEndData();
		DestroyExternalData();
	}

	public void TrySetupPetDuelSuccess()
	{
		if (AzurWorld.NestCoopMgr != null && AzurWorld.NestCoopMgr.CurrentPhaseType == ENestCoopPhaseType.Reward)
		{
			GetMultiTeamExternalData<MultiNestExternalData>()?.SetupPetDuel(NestCoopEndSettlementType.Success);
		}
	}

	public void BlockAcceptInviteByTimeline(bool block)
	{
		m_blockAcceptInvite = block;
		if (block)
		{
			_StartBlockAcceptInviteTimer();
		}
		else
		{
			_StopBlockAcceptInviteTimer();
		}
	}

	public bool IsBlockAcceptInvite()
	{
		return m_blockAcceptInvite;
	}

	public void ReqEnterSingleMaterialDungeon(int dungeonId)
	{
		m_MultiTeamStore.ReqEnterSingleMaterialDungeon(dungeonId);
	}

	public void ReqEnterLevel(int levelId, EMultiTeamType teamType = EMultiTeamType.MultiBattle, int siteId = 0)
	{
		if (teamType != EMultiTeamType.MultiNest || siteId != 0)
		{
			m_MultiTeamStore.ReqEnterLevel(levelId, teamType, siteId);
		}
	}

	public void ReqCreateTeam(int levelId, EMultiTeamType teamType, int siteId = 0)
	{
		if (teamType != EMultiTeamType.MultiNest || siteId != 0)
		{
			m_MultiNetComponent.ReqCreateTeam(levelId, teamType, siteId);
		}
	}

	public void ReqCreateNestTeam(int levelId, int siteId = 0)
	{
		if (StoreManager.GetStore<NestCoopStore>().TryGetSiteDataByLevel(levelId, out var info))
		{
			ReqCreateTeam(levelId, EMultiTeamType.MultiNest, (int)info.siteId);
			return;
		}
		if (levelId == 901)
		{
			ReqCreateTeam(levelId, EMultiTeamType.MultiNest, 3);
			return;
		}
		string text = "";
		foreach (KeyValuePair<uint, Lens.Gameplay.UI.NestCoopSiteInfo> item in StoreManager.GetStore<NestCoopStore>().GetSiteDataDic)
		{
			text = text + "\nlevelId: " + item.Value.siteLevel + " siteId: " + item.Key;
		}
		Debug.LogError("未找到levelId对应的siteId, 无法创建队伍, 有效映射: " + text);
	}

	public void SyncUpdateTeam(CSSyncMatchTeamData sync)
	{
		if (sync == null || sync.team == null)
		{
			return;
		}
		if (sync.team.teamId == 0)
		{
			if (m_MultiTeamStore.GetTeamCount() > 0)
			{
				SyncDimMissTeam();
			}
		}
		else
		{
			m_MultiTeamStore.SetType(sync.team);
			InitAndUpdateExternalData(m_MultiTeamStore.GetCurrentMultiTeamType(), sync);
			m_MultiTeamStore.SyncTeamNumberChange(sync.team, sync.reason);
		}
	}

	public void ReqExitTeam(bool isDisbandTeam)
	{
		m_MultiNetComponent.ExitTeam(isDisbandTeam);
	}

	public void SyncDimMissTeam()
	{
		m_MultiTeamStore.DismissTeam();
	}

	public void SyncExitTeam(ulong playerId, ulong newCaptain)
	{
		m_MultiTeamStore.LeaveTeam((int)playerId, (int)newCaptain);
	}

	public void ReqKickOutPlayer(ulong playerId)
	{
		m_MultiNetComponent.KickOutPlayer(playerId);
	}

	public void SyncKickOutPlayer(int errorCode, CSUint32 rsp)
	{
		m_MultiTeamStore.KickPlayer((int)rsp.u32);
	}

	public void ReqInvitePlayer(ulong playerId, int position, EMultiTeamType teamType)
	{
		int currentLevelId = m_MultiTeamStore.GetCurrentLevelId();
		m_MultiNetComponent.ReqInvitePlayer(playerId, position, currentLevelId);
		VarList varList = VarList.Get();
		varList.AddInt(position);
		varList.AddInt((int)teamType);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiInviteFriend, varList);
	}

	public void ReqInviteNestPlayer(ulong playerId, int position)
	{
		ReqInvitePlayer(playerId, position, EMultiTeamType.MultiNest);
	}

	public void SyncTeamInvite(int errorCode, CSSyncInviteData rsp)
	{
		if (errorCode != 0 || !m_MultiFlyMsgLimit.CanShowMultiFlyMsg())
		{
			return;
		}
		MultiAcceptData multiAcceptData = ClassManager.Get<MultiAcceptData>();
		multiAcceptData.InvitedPlayerId = (int)rsp.invite.pid;
		multiAcceptData.InvitedPlayerName = rsp.invite.name;
		multiAcceptData.TeamId = (int)rsp.invite.teamId;
		multiAcceptData.DungeonId = (int)rsp.invite.dungeonId;
		multiAcceptData.TeamType = (int)rsp.invite.sceneType;
		multiAcceptData.TickTime = Time.realtimeSinceStartup;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData((int)rsp.invite.dungeonId);
		if (rsp.invite.sceneType == 12)
		{
			TDDungeonCrisiscrusade data2 = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", multiAcceptData.DungeonId));
			multiAcceptData.Title = string.Format(m_Lv, data2.level, data2.name.value);
			ColorUtility.TryParseHtmlString("#4E657A", out var color);
			multiAcceptData.TitleColor = color;
			multiAcceptData.SmallTitle = TDWordsTable.GetValue("dungeon_crisiscrusade_invite_title");
			AzurWorld.FlymsgManager.Enqueue("pageAcceptInvite", multiAcceptData);
		}
		else if (rsp.invite.sceneType == 22)
		{
			if (!AzurWorld.NestCoopMgr.NeedGuide())
			{
				TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(2001);
				ColorUtility.TryParseHtmlString("#563c78", out var color2);
				multiAcceptData.TitleColor = color2;
				multiAcceptData.SmallTitle = TDWordsTable.GetValue("nestcoop_invite_title");
				TDNestcoopLevel data3 = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(multiAcceptData.DungeonId);
				TDEnemy data4 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data3.enemyID);
				multiAcceptData.Title = string.Format(m_Lv, data3.recommendLv, data4.name.value);
				AzurWorld.FlymsgManager.Enqueue("pageAcceptInvite", multiAcceptData);
			}
		}
		else if (data != null && data.dungeonType == 401)
		{
			if (rsp.invite.cancel)
			{
				AzurWorld.FlymsgManager.ClearFlymsg();
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_16"));
			}
			if (!AzurWorld.KiboArenaSystemMgr.GetAllowKiboArenaInvite())
			{
				StoreManager.GetStore<KiboArenaStore>().ReqAcceptPlayer((uint)multiAcceptData.TeamId, multiAcceptData.DungeonId, isAccepted: false);
				return;
			}
			ColorUtility.TryParseHtmlString("#9A4758", out var color3);
			multiAcceptData.TitleColor = color3;
			multiAcceptData.SmallTitle = TDWordsTable.GetValue("ui_kiboDuel_05");
			multiAcceptData.Title = TDWordsTable.GetValue("ui_kiboDuel_78");
			AzurWorld.FlymsgManager.Enqueue("kiboDuelInvite_flyMsg", multiAcceptData);
		}
	}

	public void ReqAcceptInvitePlayer(ulong teamId, bool isAccepted)
	{
		m_MultiNetComponent.ReqAcceptInvitePlayer(teamId, isAccepted);
	}

	public void ReqPushTeamWorld(int levelId, int TeamId, string PlayerName, EMultiTeamType teamType)
	{
		m_MultiNetComponent.ReqPushTeamWorld(levelId, TeamId, PlayerName, teamType);
	}

	public void ReqEnterTeam(int teamId, MultiTeamApplySrc src)
	{
		m_MultiNetComponent.ReqEnterTeam(teamId, src);
	}

	public void NtfEnterTeam(int errorCode, ApplyEnterTeamNtf rsp)
	{
		if (rsp != null)
		{
			m_MultiTeamStore.AddTeamData(rsp.playerId, rsp.name, (int)rsp.prefixTitle, (int)rsp.suffixTitle, (int)rsp.level, (int)rsp.icon);
		}
	}

	public void ReqApproveEnterTeam(ulong playerId)
	{
		m_MultiNetComponent.ReqApproveEnterTeam(playerId);
	}

	public void ReqTeamNumberReady()
	{
		m_MultiNetComponent.ReqTeamNumberReady();
	}

	public void SyncTeamNumberReady()
	{
		m_MultiTeamStore.CastReady();
		int teamLeaderPlayerId = m_MultiTeamStore.GetTeamLeaderPlayerId();
		if (m_MultiTeamStore.GetCurrentMultiTeamType() == EMultiTeamType.MultiNest && teamLeaderPlayerId != AzurWorld.playerMgr.myPlayerId && !UIManager.IsPageShowed("pageNestTeam") && m_MultiFlyMsgLimit.CanShowMultiFlyMsg())
		{
			NestInviteData nestInviteData = ClassManager.Get<NestInviteData>();
			bool flag = m_MultiTeamStore.TryGetTeamDatByPlayerId(teamLeaderPlayerId, out var data);
			bool selfTeamData = m_MultiTeamStore.GetSelfTeamData(out var data2);
			if ((flag & selfTeamData) && !data2.IsReady)
			{
				nestInviteData.Desc = string.Format(TDWordsTable.GetValue("nestcoop_invite_source"), data.PlayerName);
				nestInviteData.PlayerId = (ulong)data.PlayerId;
				nestInviteData.OnAccept = AcceptReadyNestInvite;
				nestInviteData.Time = 30;
				UIManager.Open<PageNestCoopReadyInvite>(nestInviteData);
			}
		}
	}

	public void ReqChangeNumberReady(bool ready)
	{
		bool flag = true;
		if (ready && m_MultiTeamStore.GetCurrentMultiTeamType() == EMultiTeamType.MultiBattle)
		{
			List<int> value;
			using (ListPool<int>.Get(out value))
			{
				value.Add(70002);
				flag = AzurWorld.ConditionMgr.SafeQuickCheck(value);
			}
		}
		if (flag)
		{
			m_MultiNetComponent.ReqChangeNumberReady(ready);
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_multiteamaction_01"));
		}
	}

	public void RspChangNumberReady(ulong playerId, bool ready)
	{
		m_MultiTeamStore.RspChangeReady((int)playerId, ready);
	}

	public void SyncSettlementData(SCTeamPlayerSettlementInfo sync)
	{
		if (AzurWorld.proxyCenter.curWorldType == EWorldType.MultiDungeon)
		{
			m_MultiTeamStore.m_TeamEndData.OnReset();
			m_MultiTeamStore.SetMvp(sync.mvpPlayerId);
			ulong num = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
			foreach (TeamPlayerSettlementItemInfo info in sync.infoes)
			{
				if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)info.playerId, out var data))
				{
					int clothingId = (data.TryGetHeroById(data.MainHeroPos, out var data2) ? data2.ClothingId : data.MainHeroPos);
					m_MultiTeamStore.SetScore(info.playerId, info.score, data.Level, data.MainHeroPos, data.PlayerName, clothingId);
				}
				else if (num == info.playerId)
				{
					string playerName = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
					uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
					ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType).mainControl;
					HeroData hero = AzurWorld.heroMgr.GetHero(mainControl);
					int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
					if (hero != null)
					{
						int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(mainControl, hero.configId);
						m_MultiTeamStore.SetScore(info.playerId, info.score, level, hero.configId, playerName, usingClothingId);
					}
				}
			}
			StoreManager.GetStore<EntrustTaskNewStore>().MultiSettlement.SaveResult(sync);
		}
		else if (AzurWorld.proxyCenter.curWorldType == EWorldType.NestCoop)
		{
			GetMultiTeamExternalData<MultiNestExternalData>()?.UpdateEndSettlement(sync);
		}
	}

	public void ReqNestTeamLimitSetting(int src, int level)
	{
		m_MultiNetComponent.ReqTeamSettingLimit(src, level);
	}

	public void ReqAddLike(ulong playerId)
	{
		uint[] tmp_player_ids = new uint[1] { (uint)playerId };
		m_MultiTeamStore.ReqTeamLike(tmp_player_ids);
	}

	public void NtfTeamLoading(uint sceneTypeId, ulong teamId)
	{
		if ((int)teamId == GetCurrentTeamId())
		{
			_ = 22;
		}
	}

	public void NtfCreateTeamFailed(CSMultiCampaignStart info)
	{
		_ = info.sceneType;
		_ = info.dungeonId;
		_ = 22;
	}

	public bool CanShowMultipleTeamInvite()
	{
		return m_MultiFlyMsgLimit.CanShowMultiFlyMsg();
	}

	private void InitSelfData<T>(T externalData) where T : MultiTeamExternalData
	{
		m_MultiTeamExternalData = externalData;
	}

	private void DestroyExternalData()
	{
		if (m_MultiTeamExternalData != null)
		{
			m_MultiTeamExternalData.Dispose();
			m_MultiTeamExternalData = null;
		}
	}

	private void DestroySingleExternalData(ulong playerId)
	{
		if (m_MultiTeamExternalData != null && m_MultiTeamExternalData is MultiNestExternalData multiNestExternalData)
		{
			multiNestExternalData.RemoveSingle(playerId);
		}
	}

	private bool IsTeamType(EMultiTeamType teamType)
	{
		EMultiTeamType currentMultiTeamType = m_MultiTeamStore.GetCurrentMultiTeamType();
		if (teamType != currentMultiTeamType)
		{
			return false;
		}
		return true;
	}

	private void InitAndUpdateExternalData(EMultiTeamType teamType, CSSyncMatchTeamData data)
	{
		bool flag = false;
		if (m_MultiTeamExternalData == null)
		{
			flag = true;
			m_MultiTeamStore?.ClearEndData();
		}
		else if (m_MultiTeamExternalData.TeamType != teamType)
		{
			ClearEndData();
			flag = true;
		}
		if (flag)
		{
			switch (teamType)
			{
			case EMultiTeamType.MultiBattle:
			{
				MultiBattleExternalData externalData2 = ClassManager.Get<MultiBattleExternalData>();
				InitSelfData(externalData2);
				break;
			}
			case EMultiTeamType.MultiNest:
			{
				MultiNestExternalData externalData = ClassManager.Get<MultiNestExternalData>();
				InitSelfData(externalData);
				break;
			}
			}
		}
		if (m_MultiTeamExternalData != null)
		{
			m_MultiTeamExternalData.TeamType = teamType;
		}
		if (teamType != EMultiTeamType.MultiBattle && teamType == EMultiTeamType.MultiNest && m_MultiTeamExternalData is MultiNestExternalData multiNestExternalData && data.team != null && data.team.members != null)
		{
			multiNestExternalData.UpdatePetDuel(data.team.members);
		}
	}

	private void AcceptReadyNestInvite()
	{
		if (m_MultiTeamStore.CheckTeamMemberReadyCond())
		{
			if (m_MultiTeamStore.GetTeamCount() > 0)
			{
				UIManager.BackToRoot((bool res) =>
				{
				});
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("nestcoop_invite_ready_noteam"));
			}
		}
	}

	private bool CheckMemberCardSet(ulong playerId)
	{
		MultiNestExternalData multiTeamExternalData = GetMultiTeamExternalData<MultiNestExternalData>();
		NestCoopPetDuelData data = new NestCoopPetDuelData();
		bool flag = multiTeamExternalData.TryGetPetDuelData(playerId, ref data);
		if (TryGetMultiDataByPlayerId(EMultiTeamType.MultiNest, playerId, out var _) & flag)
		{
			if (data.PetList.Count < 8)
			{
				return false;
			}
			for (int i = 0; i < data.PetList.Count; i++)
			{
				if (data.PetList.get_Item(i).Id == 0)
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	private void _StartBlockAcceptInviteTimer()
	{
		_StopBlockAcceptInviteTimer();
		TimerMgr.instance.Once((float _) =>
		{
			BlockAcceptInviteByTimeline(block: false);
		}, 10f);
	}

	private void _StopBlockAcceptInviteTimer()
	{
		if (m_blockAcceptInviteTimerId > 0)
		{
			TimerMgr.instance.Stop(m_blockAcceptInviteTimerId);
			m_blockAcceptInviteTimerId = 0;
		}
	}

	private void _InitDungeonTeam()
	{
		UIManager.RegisterEvent(EUIStatus.Opened, _OnOpenPage);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, _OnTransfer);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneEnd, _OnTransfer);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, _OnTransferComplete);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, _OnTransferComplete);
	}

	private void _DisposeDungeonTeam()
	{
		UIManager.UnregisterEvent(EUIStatus.Opened, _OnOpenPage);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, _OnTransfer);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, _OnTransfer);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, _OnTransferComplete);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, _OnTransferComplete);
	}

	public int GetMultipleTeamLevelLimit()
	{
		return m_multipleTeamSettingData.GetLevelLimit();
	}

	public void TryOpenPageMultipleTeam(int dungeonId)
	{
		_TryOpenPageMultipleThroughEntrance(ParseDungeonMaterialConfig(dungeonId), EDungeonEntrustEntranceType.DailyEntrust);
	}

	public void TryOpenPageMultipleWeekly(int dungeonId)
	{
		_TryOpenPageMultipleThroughEntrance(ParseDungeonWeeklyConfig(dungeonId), EDungeonEntrustEntranceType.WeeklyBoss);
	}

	public void TryOpenPageMultipleCrisiscrusade(int crisiscrusadeId)
	{
		_TryOpenPageMultipleThroughEntrance(ParseDungeonCrisiscrusadeConfig(crisiscrusadeId), EDungeonEntrustEntranceType.CrisisCrusade);
	}

	public void ReturnToDungeonAndOpenAccessoryBag(int dungeonId, EDungeonEntrustChallengeType challengeType)
	{
		if (dungeonId <= 0)
		{
			return;
		}
		PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
		pageDungeonEntrustEntranceParam.OnReset();
		switch (challengeType)
		{
		case EDungeonEntrustChallengeType.MultiMaterial:
		{
			PageDungeonMaterialParam pageDungeonMaterialParam = ClassManager.Get<PageDungeonMaterialParam>();
			pageDungeonMaterialParam.OnReset();
			pageDungeonMaterialParam.dungeonMaterialId = dungeonId;
			pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.DailyEntrust;
			pageDungeonEntrustEntranceParam.jumpOptions = pageDungeonMaterialParam;
			break;
		}
		case EDungeonEntrustChallengeType.MultiWeeklyBoss:
		{
			TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(dungeonId);
			if (data == null)
			{
				ClassManager.Free(pageDungeonEntrustEntranceParam);
				return;
			}
			PageWeeklyBossEntrustParam pageWeeklyBossEntrustParam = ClassManager.Get<PageWeeklyBossEntrustParam>();
			pageWeeklyBossEntrustParam.OnReset();
			pageWeeklyBossEntrustParam.dungeonGroupId = data.dungeongroup;
			pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.WeeklyBoss;
			pageDungeonEntrustEntranceParam.jumpOptions = pageWeeklyBossEntrustParam;
			break;
		}
		case EDungeonEntrustChallengeType.MultiCrisiscrusade:
		{
			PageCrisesConfrontationDetailUIOptions pageCrisesConfrontationDetailUIOptions = ClassManager.Get<PageCrisesConfrontationDetailUIOptions>();
			pageCrisesConfrontationDetailUIOptions.OnReset();
			pageCrisesConfrontationDetailUIOptions.ConfigId = dungeonId;
			pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.CrisisCrusade;
			pageDungeonEntrustEntranceParam.jumpOptions = pageCrisesConfrontationDetailUIOptions;
			break;
		}
		default:
			ClassManager.Free(pageDungeonEntrustEntranceParam);
			return;
		}
		pageDungeonEntrustEntranceParam.openAccessoryBagAfterRestore = true;
		if (challengeType == EDungeonEntrustChallengeType.MultiWeeklyBoss)
		{
			AzurWorld.UIRestoreMgr.RemoveUIRestoreData("pageDungeonEntrustWeeklyBoss");
		}
		_ScheduleEntrustEntranceReturn(pageDungeonEntrustEntranceParam);
	}

	private void _TryOpenPageMultipleThroughEntrance(PageMultipleTeamParams multipleTeamParam, EDungeonEntrustEntranceType entranceType)
	{
		if (multipleTeamParam == null)
		{
			return;
		}
		InTransfer = true;
		PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
		pageDungeonEntrustEntranceParam.OnReset();
		pageDungeonEntrustEntranceParam.EntrustType = entranceType;
		pageDungeonEntrustEntranceParam.jumpOptions = multipleTeamParam;
		UIRestoreData uIRestoreData = AzurWorld.UIRestoreMgr.GetUIRestoreData("pageDungeonEntrustEntrance");
		if (uIRestoreData.UIName == "pageDungeonEntrustEntrance")
		{
			uIRestoreData.UIdata = pageDungeonEntrustEntranceParam;
			if (AzurWorld.UIRestoreMgr.UpdateUIRestoreData(uIRestoreData))
			{
				return;
			}
		}
		m_pendingEntrustEntranceParam = pageDungeonEntrustEntranceParam;
	}

	private void _ScheduleEntrustEntranceReturn(PageDungeonEntrustEntranceParam entranceParam)
	{
		InTransfer = true;
		m_pendingEntrustEntranceParam = null;
		UIRestoreData uIRestoreData = AzurWorld.UIRestoreMgr.GetUIRestoreData("pageDungeonEntrustEntrance");
		if (uIRestoreData.UIName == "pageDungeonEntrustEntrance")
		{
			uIRestoreData.UIdata = entranceParam;
			if (AzurWorld.UIRestoreMgr.UpdateUIRestoreData(uIRestoreData))
			{
				return;
			}
		}
		m_pendingEntrustEntranceParam = entranceParam;
	}

	public void SetCheckFirstOpenPage()
	{
		m_needCheckFirstOpenPage = true;
		if (m_multipleTeamPageUIViewCfg == null && TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName("PageMultipleTeam", out var uiView))
		{
			m_multipleTeamPageUIViewCfg = uiView;
		}
	}

	public void SetLocalMultipleTeamSetting(int levelLimit)
	{
		m_multipleTeamSettingData.SetLevelLimit(levelLimit);
	}

	public void ReqUpdateTeamSetting(long teamId, int levelLimit, OnNetMsgCallback callback = null)
	{
		if (levelLimit > 0)
		{
			m_MultiNetComponent.ReqMultipleTeamSetting(teamId, (uint)levelLimit, callback);
		}
	}

	public bool CheckDungeonMaterialUnlock(int dungeonMaterialId, bool showTip)
	{
		if (TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId) == null)
		{
			return false;
		}
		if (!AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.DiffShow))
		{
			if (showTip)
			{
				AzurWorld.DungeonEntrustManager.ShowDungeonMaterialConditionMsg(dungeonMaterialId, EDungeonMaterialConditionType.DiffShow);
			}
			return false;
		}
		if (!AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.DiffUnlock))
		{
			if (showTip)
			{
				AzurWorld.DungeonEntrustManager.ShowDungeonMaterialConditionMsg(dungeonMaterialId, EDungeonMaterialConditionType.DiffUnlock);
			}
			return false;
		}
		return true;
	}

	public bool CheckDungeonWeeklyUnlock(int dungeonWeeklyId, bool showTip)
	{
		if (!AzurWorld.DungeonEntrustManager.GetWeeklyBossUnlockedByTabId(dungeonWeeklyId, out var condList))
		{
			int condId = AzurWorld.ConditionMgr.CreateCond(condList, null);
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", AzurWorld.ConditionMgr.GetCond(condId)?.ShowMsg(), isChangeSceneClear: true);
			AzurWorld.ConditionMgr.Free(condId);
			return false;
		}
		return true;
	}

	public void req_ApplyEnterTeam(long teamId, int campType, int systemId, long worldInvite)
	{
		if (!AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanResponseMultiFlyMsg())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
		}
		else
		{
			StoreManager.GetStore<TeamMatchStore>()?.Beh.req_TeamV2ApplyEnterTeam(teamId, campType, systemId, worldInvite);
		}
	}

	public PageMultipleTeamParams ParseDungeonMaterialConfig(int dungeonMaterialId)
	{
		TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId);
		if (data == null)
		{
			return null;
		}
		PageMultipleTeamParams pageMultipleTeamParams = ClassManager.Get<PageMultipleTeamParams>();
		pageMultipleTeamParams.OnReset();
		pageMultipleTeamParams.systemId = 1734;
		pageMultipleTeamParams.dungeonId = data.dungeonId;
		pageMultipleTeamParams.configId = dungeonMaterialId;
		string[] multBack = data.multBack;
		if (multBack != null && multBack.Length > 0)
		{
			pageMultipleTeamParams.imgBg = data.multBack[0];
		}
		multBack = data.multPic;
		if (multBack != null && multBack.Length > 0)
		{
			pageMultipleTeamParams.imgPic = data.multPic[0];
		}
		pageMultipleTeamParams.title = data.name.value;
		pageMultipleTeamParams.recommendLevel = data.level.ToString();
		pageMultipleTeamParams.staminaCost = data.stamina;
		TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(data.dungeonId);
		if (data2 != null)
		{
			List<CellMultipleTeamStarItemParam> list = new List<CellMultipleTeamStarItemParam>(3);
			List<uint> list2 = AzurWorld.DungeonEntrustManager.DungeonStarCompleteList(dungeonMaterialId);
			int num = math.min(3, data2.challengeDes.Count);
			for (int i = 0; i < num; i++)
			{
				CellMultipleTeamStarItemParam cellMultipleTeamStarItemParam = ClassManager.Get<CellMultipleTeamStarItemParam>();
				cellMultipleTeamStarItemParam.OnReset();
				cellMultipleTeamStarItemParam.desc = data2.challengeDes.get_Item(i).value;
				cellMultipleTeamStarItemParam.complete = list2 != null && i < list2.Count && list2.get_Item(i) == 1;
				List<RewardData> list3 = i switch
				{
					0 => DataUtil.ParseRewardConfig(data.starRewardShow1), 
					1 => DataUtil.ParseRewardConfig(data.starRewardShow2), 
					2 => DataUtil.ParseRewardConfig(data.starRewardShow3), 
				};
				if (list3 != null && list3.Count > 0)
				{
					cellMultipleTeamStarItemParam.rewardCountStr = list3.get_Item(0).itemNum.ToString();
					cellMultipleTeamStarItemParam.rewardIcon = AzurWorld.ItemMgr.getItemConfig(list3.get_Item(0).itemType, list3.get_Item(0).itemId)?.icon ?? string.Empty;
					list.Add(cellMultipleTeamStarItemParam);
				}
			}
			pageMultipleTeamParams.starConditions = list;
		}
		pageMultipleTeamParams.rangeRewardDataList = DataUtil.ParseRangeRewardConfig(data.rewardShow);
		return pageMultipleTeamParams;
	}

	public void PreloadMultipleTeamScene()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			if (m_multipleTeamScenePreloader != null && !m_multipleTeamScenePreloader.isDispose)
			{
				m_multipleTeamScenePreloader.SetAutoClear();
				return;
			}
			m_multipleTeamScenePreloader = AssetPreloader.Create("PageMultipleTeamChecker");
			m_multipleTeamScenePreloader.SetAutoClear();
			m_multipleTeamScenePreloader.Preload<GameObject>("Program/UIScene/pre_nestScene_ui_01.prefab");
		}
	}

	public void CancelPreloadMultipleTeamScene()
	{
		if (m_multipleTeamScenePreloader != null)
		{
			if (!m_multipleTeamScenePreloader.isDispose)
			{
				m_multipleTeamScenePreloader.Clear();
				m_multipleTeamScenePreloader.Dispose();
			}
			m_multipleTeamScenePreloader = null;
		}
	}

	public void OpenDungeonMaterialMultipleTeamPage(int dungeonMaterialId)
	{
		PageMultipleTeamParams pageMultipleTeamParams = ParseDungeonMaterialConfig(dungeonMaterialId);
		if (pageMultipleTeamParams != null)
		{
			AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiMaterial, dungeonMaterialId);
			PreloadMultipleTeamScene();
			UIManager.Open<PageMultipleTeam>(pageMultipleTeamParams);
		}
	}

	public void OpenDungeonMaterialChangeLevelPage()
	{
		PageMultipleTeamChangeLevelParam pageMultipleTeamChangeLevelParam = ClassManager.Get<PageMultipleTeamChangeLevelParam>();
		pageMultipleTeamChangeLevelParam.OnReset();
		List<string> list = new List<string>();
		List<List<CellMultipleTeamLevelItemParam>> list2 = new List<List<CellMultipleTeamLevelItemParam>>();
		int curChallengeId = AzurWorld.DungeonEntrustManager.store.GetCurChallengeId();
		int defaultTabIndex = 0;
		int defaultLevelIndex = 0;
		int num = 0;
		foreach (KeyValuePair<int, TDDungeonMaterialTag> item in TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance())
		{
			if (!AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(item.Key, EDungeonMaterialConditionType.TagShow) || !AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(item.Key, EDungeonMaterialConditionType.TagUnlock))
			{
				continue;
			}
			list.Add(item.Value.name.value);
			List<int> typeListByTagId = TDDungeonMaterialTypeTable.GetTypeListByTagId(item.Key);
			if (typeListByTagId == null || typeListByTagId.Count <= 0)
			{
				MJLog.LogError("DungeonMaterial tag {0}, 没有对应材料本type配置", item.Key);
				continue;
			}
			List<CellMultipleTeamLevelItemParam> list3 = new List<CellMultipleTeamLevelItemParam>(typeListByTagId.Count);
			int num2 = 0;
			foreach (int item2 in typeListByTagId)
			{
				if (!AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(item2, EDungeonMaterialConditionType.TypeShow) || !AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(item2, EDungeonMaterialConditionType.TypeUnlock))
				{
					continue;
				}
				TDDungeonMaterialType data = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(item2);
				if (data == null)
				{
					continue;
				}
				CellMultipleTeamLevelItemParam cellMultipleTeamLevelItemParam = ClassManager.Get<CellMultipleTeamLevelItemParam>();
				cellMultipleTeamLevelItemParam.OnReset();
				int num3 = 0;
				int defaultSelectDiffIndex = 0;
				bool flag = false;
				List<int> dungeonMaterialIdsByType = TDDungeonMaterialTable.GetDungeonMaterialIdsByType(item2);
				if (dungeonMaterialIdsByType == null || dungeonMaterialIdsByType.Count <= 0)
				{
					MJLog.LogError("DungeonMaterial type {0}, 没有对应材料本配置", item2);
					continue;
				}
				List<CellMultipleTeamDiffItemParam> list4 = new List<CellMultipleTeamDiffItemParam>(dungeonMaterialIdsByType.Count);
				for (int i = 0; i < dungeonMaterialIdsByType.Count; i++)
				{
					int num4 = dungeonMaterialIdsByType.get_Item(i);
					if (!AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(num4, EDungeonMaterialConditionType.DiffShow))
					{
						continue;
					}
					TDDungeonMaterial data2 = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(num4);
					if (!(data2 == null))
					{
						if (num4 == curChallengeId)
						{
							defaultTabIndex = num;
							defaultLevelIndex = num2;
							defaultSelectDiffIndex = num3;
							flag = true;
						}
						else if (!flag && AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(num4, EDungeonMaterialConditionType.DiffUnlock))
						{
							defaultSelectDiffIndex = num3;
						}
						CellMultipleTeamDiffItemParam cellMultipleTeamDiffItemParam = ClassManager.Get<CellMultipleTeamDiffItemParam>();
						cellMultipleTeamDiffItemParam.OnReset();
						cellMultipleTeamDiffItemParam.id = num4;
						cellMultipleTeamDiffItemParam.index = num3;
						cellMultipleTeamDiffItemParam.name = data2.name.ToString();
						TDDungeonMaterialDiff data3 = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(data2.diff);
						if (data3 != null)
						{
							cellMultipleTeamDiffItemParam.diffStr = data3.name;
						}
						cellMultipleTeamDiffItemParam.unlockCondition = data2.unlock;
						cellMultipleTeamDiffItemParam.rangeRewardList = DataUtil.ParseRangeRewardConfig(data2.rewardShow);
						list4.Add(cellMultipleTeamDiffItemParam);
						num3++;
					}
				}
				cellMultipleTeamLevelItemParam.diffList = list4;
				cellMultipleTeamLevelItemParam.defaultSelectDiffIndex = defaultSelectDiffIndex;
				cellMultipleTeamLevelItemParam.sort = data.sortId;
				list3.Add(cellMultipleTeamLevelItemParam);
				num2++;
			}
			list3.Sort((CellMultipleTeamLevelItemParam a, CellMultipleTeamLevelItemParam b) => a.sort - b.sort);
			list2.Add(list3);
			num++;
		}
		pageMultipleTeamChangeLevelParam.systemId = 1734;
		pageMultipleTeamChangeLevelParam.tabNameList = list;
		pageMultipleTeamChangeLevelParam.levelList = list2;
		pageMultipleTeamChangeLevelParam.defaultTabIndex = defaultTabIndex;
		pageMultipleTeamChangeLevelParam.defaultLevelIndex = defaultLevelIndex;
		UIManager.Open<PageMultipleTeamChangeLevel>(pageMultipleTeamChangeLevelParam);
	}

	public bool CheckCanChangeLevel(int systemId, int levelId)
	{
		return StoreManager.GetStore<TeamMatchStore>().Beh.CheckDungeonLevel(levelId);
	}

	public PageMultipleTeamParams ParseDungeonWeeklyConfig(int dungeonWeeklyId)
	{
		TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(dungeonWeeklyId);
		if (data == null)
		{
			return null;
		}
		PageMultipleTeamParams pageMultipleTeamParams = ClassManager.Get<PageMultipleTeamParams>();
		pageMultipleTeamParams.OnReset();
		pageMultipleTeamParams.systemId = 1735;
		pageMultipleTeamParams.dungeonId = data.dungeonId;
		pageMultipleTeamParams.configId = dungeonWeeklyId;
		pageMultipleTeamParams.title = data.name.ToString();
		pageMultipleTeamParams.recommendLevel = data.recommendedlevel.ToString();
		pageMultipleTeamParams.staminaCost = data.stamina.get_Item(0).get_Item(2);
		pageMultipleTeamParams.imgBg = ((data.multBack != null && data.multBack.Length != 0) ? data.multBack[0] : string.Empty);
		pageMultipleTeamParams.imgPic = ((data.multPic != null && data.multPic.Length != 0) ? data.multPic[0] : string.Empty);
		TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(data.dungeonId);
		if (data2 != null)
		{
			List<CellMultipleTeamStarItemParam> list = new List<CellMultipleTeamStarItemParam>(3);
			int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(data.dungeonId);
			int num = math.min(3, data2.challengeDes.Count);
			for (int i = 0; i < num; i++)
			{
				CellMultipleTeamStarItemParam cellMultipleTeamStarItemParam = ClassManager.Get<CellMultipleTeamStarItemParam>();
				cellMultipleTeamStarItemParam.OnReset();
				cellMultipleTeamStarItemParam.desc = data2.challengeDes.get_Item(i).value;
				cellMultipleTeamStarItemParam.complete = (multiCampaignStarInfo & (1 << i)) != 0;
				List<RewardData> list2 = i switch
				{
					0 => DataUtil.ParseRewardConfig(data.starRewardShow1), 
					1 => DataUtil.ParseRewardConfig(data.starRewardShow2), 
					2 => DataUtil.ParseRewardConfig(data.starRewardShow3), 
				};
				if (list2 != null && list2.Count > 0)
				{
					cellMultipleTeamStarItemParam.rewardCountStr = list2.get_Item(0).itemNum.ToString();
					cellMultipleTeamStarItemParam.rewardIcon = AzurWorld.ItemMgr.getItemConfig(list2.get_Item(0).itemType, list2.get_Item(0).itemId)?.icon ?? string.Empty;
					list.Add(cellMultipleTeamStarItemParam);
				}
			}
			pageMultipleTeamParams.starConditions = list;
			pageMultipleTeamParams.rangeRewardDataList = DataUtil.ParseRangeRewardConfig(data.rewardShow);
		}
		return pageMultipleTeamParams;
	}

	public void OpenDungeonWeeklyChangeLevelPage()
	{
		PageMultipleTeamChangeLevelParam pageMultipleTeamChangeLevelParam = ClassManager.Get<PageMultipleTeamChangeLevelParam>();
		pageMultipleTeamChangeLevelParam.OnReset();
		List<string> tabNameList = new List<string> { TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1735).name.value };
		List<List<CellMultipleTeamLevelItemParam>> list = new List<List<CellMultipleTeamLevelItemParam>>
		{
			new List<CellMultipleTeamLevelItemParam>()
		};
		Dictionary<int, List<int>> weeklyDatas = AzurWorld.DungeonEntrustManager.m_weeklyDatas;
		int defaultTabIndex = 0;
		int lastVisitWeeklyBossId = AzurWorld.DungeonEntrustManager.GetLastVisitWeeklyBossId();
		foreach (KeyValuePair<int, List<int>> item in weeklyDatas)
		{
			int key = item.Key;
			if (!AzurWorld.DungeonEntrustManager.GetWeeklyBossUnlocked(key))
			{
				continue;
			}
			CellMultipleTeamLevelItemParam cellMultipleTeamLevelItemParam = ClassManager.Get<CellMultipleTeamLevelItemParam>();
			cellMultipleTeamLevelItemParam.OnReset();
			List<CellMultipleTeamDiffItemParam> list2 = new List<CellMultipleTeamDiffItemParam>();
			int num = 0;
			foreach (int item2 in item.Value)
			{
				TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(item2);
				CellMultipleTeamDiffItemParam cellMultipleTeamDiffItemParam = ClassManager.Get<CellMultipleTeamDiffItemParam>();
				cellMultipleTeamDiffItemParam.OnReset();
				cellMultipleTeamDiffItemParam.id = item2;
				cellMultipleTeamDiffItemParam.index = num;
				cellMultipleTeamDiffItemParam.diffStr = AzurWorld.DungeonEntrustManager.IntToRoman(data.difficulty);
				cellMultipleTeamDiffItemParam.name = data.name.ToString();
				cellMultipleTeamDiffItemParam.unlockCondition = data.GetUnlockCondition();
				cellMultipleTeamDiffItemParam.rangeRewardList = DataUtil.ParseRangeRewardConfig(data.rewardShow);
				list2.Add(cellMultipleTeamDiffItemParam);
				num++;
			}
			cellMultipleTeamLevelItemParam.diffList = list2;
			cellMultipleTeamLevelItemParam.defaultSelectDiffIndex = AzurWorld.DungeonEntrustManager.GetLastVisitWeeklyDifficultyId(key);
			if (cellMultipleTeamLevelItemParam.defaultSelectDiffIndex == -1)
			{
				cellMultipleTeamLevelItemParam.defaultSelectDiffIndex = AzurWorld.DungeonEntrustManager.GetWeeklyBossDefaultDifficulty(key);
			}
			list.get_Item(0).Add(cellMultipleTeamLevelItemParam);
		}
		pageMultipleTeamChangeLevelParam.systemId = 1735;
		pageMultipleTeamChangeLevelParam.tabNameList = tabNameList;
		pageMultipleTeamChangeLevelParam.levelList = list;
		pageMultipleTeamChangeLevelParam.defaultTabIndex = defaultTabIndex;
		pageMultipleTeamChangeLevelParam.defaultLevelIndex = lastVisitWeeklyBossId;
		UIManager.Open<PageMultipleTeamChangeLevel>(pageMultipleTeamChangeLevelParam);
	}

	public PageMultipleTeamParams ParseDungeonCrisiscrusadeConfig(int crisiscrusadeId)
	{
		TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(crisiscrusadeId);
		if (data == null)
		{
			return null;
		}
		PageMultipleTeamParams pageMultipleTeamParams = ClassManager.Get<PageMultipleTeamParams>();
		pageMultipleTeamParams.OnReset();
		pageMultipleTeamParams.systemId = 1733;
		pageMultipleTeamParams.dungeonId = data.dungeonId;
		pageMultipleTeamParams.configId = crisiscrusadeId;
		pageMultipleTeamParams.title = data.name.ToString();
		pageMultipleTeamParams.recommendLevel = data.level.ToString();
		pageMultipleTeamParams.staminaCost = ((data.stamina != null && data.stamina.Count > 0) ? data.stamina.get_Item(0) : 0);
		pageMultipleTeamParams.imgBg = string.Empty;
		pageMultipleTeamParams.imgPic = string.Empty;
		TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(data.dungeonId);
		if (data2 != null)
		{
			List<CellMultipleTeamStarItemParam> list = new List<CellMultipleTeamStarItemParam>(3);
			int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(data.dungeonId);
			int num = math.min(3, data2.challengeDes.Count);
			for (int i = 0; i < num; i++)
			{
				CellMultipleTeamStarItemParam cellMultipleTeamStarItemParam = ClassManager.Get<CellMultipleTeamStarItemParam>();
				cellMultipleTeamStarItemParam.OnReset();
				cellMultipleTeamStarItemParam.desc = data2.challengeDes.get_Item(i).value;
				cellMultipleTeamStarItemParam.complete = (multiCampaignStarInfo & (1 << i)) != 0;
				List<RewardData> list2 = i switch
				{
					0 => DataUtil.ParseRewardConfig(data.starRewardShow1), 
					1 => DataUtil.ParseRewardConfig(data.starRewardShow2), 
					2 => DataUtil.ParseRewardConfig(data.starRewardShow3), 
				};
				if (list2 != null && list2.Count > 0)
				{
					cellMultipleTeamStarItemParam.rewardCountStr = list2.get_Item(0).itemNum.ToString();
					cellMultipleTeamStarItemParam.rewardIcon = AzurWorld.ItemMgr.getItemConfig(list2.get_Item(0).itemType, list2.get_Item(0).itemId)?.icon ?? string.Empty;
					list.Add(cellMultipleTeamStarItemParam);
				}
			}
			pageMultipleTeamParams.starConditions = list;
			pageMultipleTeamParams.rangeRewardDataList = DataUtil.ParseRangeRewardConfig(data.rewardShow);
		}
		return pageMultipleTeamParams;
	}

	public void OpenDungeonCrisiscrusadeMultipleTeamPage(int crisiscrusadeId)
	{
		PageMultipleTeamParams pageMultipleTeamParams = ParseDungeonCrisiscrusadeConfig(crisiscrusadeId);
		if (pageMultipleTeamParams != null)
		{
			AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiCrisiscrusade, crisiscrusadeId);
			PreloadMultipleTeamScene();
			UIManager.Open<PageMultipleTeam>(pageMultipleTeamParams);
		}
	}

	public void OpenDungeonCrisiscrusadeChangeLevelPage()
	{
		PageMultipleTeamChangeLevelParam pageMultipleTeamChangeLevelParam = ClassManager.Get<PageMultipleTeamChangeLevelParam>();
		pageMultipleTeamChangeLevelParam.OnReset();
		List<string> list = new List<string>();
		List<List<CellMultipleTeamLevelItemParam>> list2 = new List<List<CellMultipleTeamLevelItemParam>>();
		int curChallengeId = AzurWorld.DungeonEntrustManager.store.GetCurChallengeId();
		bool flag = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType() == EDungeonEntrustChallengeType.MultiCrisiscrusade;
		List<int> limiteEntrust = MultiTeamManager.GetLimiteEntrust();
		int defaultTabIndex = 0;
		int defaultLevelIndex = 0;
		bool flag2 = false;
		Dictionary<int, List<TDDungeonCrisiscrusade>> dictionary = new Dictionary<int, List<TDDungeonCrisiscrusade>>();
		foreach (KeyValuePair<int, TDDungeonCrisiscrusade> item3 in TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance())
		{
			if (!dictionary.TryGetValue(item3.Value.difficulty, out var value))
			{
				value = new List<TDDungeonCrisiscrusade>();
				dictionary.Add(item3.Value.difficulty, value);
			}
			value.Add(item3.Value);
		}
		int num = 0;
		foreach (KeyValuePair<int, TDDungeonCrisiscrusadeInfo> item4 in TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>.GetInstance())
		{
			TDDungeonCrisiscrusadeInfo value2 = item4.Value;
			string value3 = TDWordsTable.GetValue("ui_page_crisiscrusade_dungeon_level");
			if (string.IsNullOrEmpty(value3))
			{
				list.Add(MapLvTabDataBuilder.RomanNumeralForDifficultLv(value2.difficulty));
			}
			else
			{
				list.Add(string.Format(value3, MapLvTabDataBuilder.RomanNumeralForDifficultLv(value2.difficulty)));
			}
			List<CellMultipleTeamLevelItemParam> list3 = new List<CellMultipleTeamLevelItemParam>();
			if (dictionary.TryGetValue(value2.difficulty, out var value4))
			{
				List<(TDDungeonCrisiscrusade, int)> list4 = new List<(TDDungeonCrisiscrusade, int)>(value4.Count);
				foreach (TDDungeonCrisiscrusade item5 in value4)
				{
					int item = LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getMultiDungeonPassScore", item5.id);
					list4.Add((item5, item));
				}
				list4.Sort(((TDDungeonCrisiscrusade Config, int Score) a, (TDDungeonCrisiscrusade Config, int Score) b) =>
				{
					int num4 = b.Config.difftype.CompareTo(a.Config.difftype);
					if (num4 != 0)
					{
						return num4;
					}
					num4 = a.Score.CompareTo(b.Score);
					return (num4 == 0) ? a.Config.id.CompareTo(b.Config.id) : num4;
				});
				int num2 = 0;
				foreach (var item6 in list4)
				{
					TDDungeonCrisiscrusade item2 = item6.Item1;
					List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(item2.taskShowVStr);
					if (listListInt != null && listListInt.Count > 0 && !AzurWorld.ConditionMgr.CheckCond(listListInt))
					{
						continue;
					}
					List<List<int>> listListInt2 = Singleton<TableMgr>.Instance.GetListListInt(item2.taskUnlockVStr);
					if ((listListInt2 == null || listListInt2.Count <= 0 || AzurWorld.ConditionMgr.CheckCond(listListInt2)) && (item2.difftype != 2 || (limiteEntrust != null && limiteEntrust.Contains(item2.dungeonId))))
					{
						CellMultipleTeamLevelItemParam cellMultipleTeamLevelItemParam = ClassManager.Get<CellMultipleTeamLevelItemParam>();
						cellMultipleTeamLevelItemParam.OnReset();
						CellMultipleTeamDiffItemParam cellMultipleTeamDiffItemParam = ClassManager.Get<CellMultipleTeamDiffItemParam>();
						cellMultipleTeamDiffItemParam.OnReset();
						cellMultipleTeamDiffItemParam.id = item2.id;
						cellMultipleTeamDiffItemParam.index = 0;
						cellMultipleTeamDiffItemParam.name = item2.name.ToString();
						cellMultipleTeamDiffItemParam.diffStr = item2.difficulty.ToString();
						cellMultipleTeamDiffItemParam.unlockCondition = listListInt2;
						cellMultipleTeamDiffItemParam.rangeRewardList = DataUtil.ParseRangeRewardConfig(item2.rewardShow);
						cellMultipleTeamLevelItemParam.diffList = new List<CellMultipleTeamDiffItemParam> { cellMultipleTeamDiffItemParam };
						cellMultipleTeamLevelItemParam.defaultSelectDiffIndex = 0;
						if (flag && !flag2 && item2.id == curChallengeId)
						{
							defaultTabIndex = num;
							defaultLevelIndex = num2;
							flag2 = true;
						}
						list3.Add(cellMultipleTeamLevelItemParam);
						num2++;
					}
				}
			}
			if (list3.Count == 0)
			{
				list.RemoveAt(list.Count - 1);
				continue;
			}
			list2.Add(list3);
			num++;
		}
		if (!flag2)
		{
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				List<CellMultipleTeamLevelItemParam> list5 = list2.get_Item(num3);
				if (list5 != null && list5.Count > 0)
				{
					defaultTabIndex = num3;
					defaultLevelIndex = 0;
					break;
				}
			}
		}
		pageMultipleTeamChangeLevelParam.systemId = 1733;
		pageMultipleTeamChangeLevelParam.tabNameList = list;
		pageMultipleTeamChangeLevelParam.levelList = list2;
		pageMultipleTeamChangeLevelParam.defaultTabIndex = defaultTabIndex;
		pageMultipleTeamChangeLevelParam.defaultLevelIndex = defaultLevelIndex;
		UIManager.Open<PageMultipleTeamChangeLevel>(pageMultipleTeamChangeLevelParam);
	}

	private void _OnOpenPage(EUIStatus eType, VarList args)
	{
		if (!m_needCheckFirstOpenPage)
		{
			return;
		}
		string text = args.GetString(0);
		switch (text)
		{
		case "loading":
			return;
		case "pageNetworkWaiting":
			return;
		}
		if (UIManager.GetPageConfig(text).group != EUIGroup.Freedom)
		{
			m_needCheckFirstOpenPage = false;
			if (text == "PageMultipleTeam")
			{
				m_hasOpenedMultiple = true;
			}
			else
			{
				UIManager.Dequeue("PageMultipleTeam");
			}
		}
	}

	private void _OnTransfer(EGameFlowEvent eType, VarList args)
	{
		InTransfer = false;
	}

	private void _OnTransferComplete(EGameFlowEvent eType, VarList args)
	{
		if (m_pendingEntrustEntranceParam != null && AzurWorld.proxyCenter != null && !AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			PageDungeonEntrustEntranceParam pendingEntrustEntranceParam = m_pendingEntrustEntranceParam;
			m_pendingEntrustEntranceParam = null;
			UIManager.Open<PageDungeonEntrustEntrance>(pendingEntrustEntranceParam, (bool success) =>
			{
			});
		}
	}
}
