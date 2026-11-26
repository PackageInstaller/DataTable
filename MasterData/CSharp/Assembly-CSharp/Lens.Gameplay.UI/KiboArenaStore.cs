using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PriorityQueue;
using ProtoBuf;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class KiboArenaStore : BaseStore
{
	private bool m_IsCreatingCampaign;

	private float m_CampaignCreateReqTime;

	private const float CampaignCreateReentryTimeout = 30f;

	private List<ulong> arenaPetguids = new List<ulong>();

	private List<ulong> allFormationPetGuid = new List<ulong>();

	public List<ulong> allEnemyPetGuid = new List<ulong>();

	public Dictionary<int, ulong> firstPickInfo = new Dictionary<int, ulong>();

	private Dictionary<int, int> playerCampDict = new Dictionary<int, int>();

	private Dictionary<int, bool> initPickReadyState = new Dictionary<int, bool>();

	public Dictionary<int, int> scoreDict = new Dictionary<int, int>();

	public int enemyCatchItem;

	public int enemyId;

	public int enemyRank;

	public string enemyName;

	private float cd;

	private int m_CurMatchingDungeonId;

	private int m_rankedMatchDungeonId;

	private KiboDuelPlayerInfo m_pvpEnemyPlayerInfo;

	private AvatarData m_pvpEnemyAvatarData;

	private ulong m_pvpEnemyAvatarPlayerId;

	private bool m_IsMatching;

	private KiboArenaRankInfo m_rankInfo = new KiboArenaRankInfo();

	private int m_teamId;

	public ulong cdEndTime;

	public int maxCost { get; private set; }

	public float currentCost { get; private set; }

	public bool isInBuffTime { get; set; }

	public List<ulong> ArenaPetguids => arenaPetguids;

	public List<ulong> AllFormationPetGuid => allFormationPetGuid;

	public void SyncKiboArenaMatch(int errorCode, MatchStatusSync rspData)
	{
		if (errorCode == 0 && rspData.status == 2)
		{
			m_IsMatching = false;
			m_CurMatchingDungeonId = 0;
			m_rankedMatchDungeonId = (int)rspData.dungeonId;
			using (MemoryStream source = new MemoryStream(rspData.datas.get_Item(0)))
			{
				SetEnemyPlayerId(Serializer.Deserialize<KiboDuelPlayerInfo>(source));
			}
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpMatchSucess);
		}
	}

	public void SyncKiboArenaInvite_9575(int errorCode, InviteSuccessDataSync rspData)
	{
		if (errorCode == 0)
		{
			using (MemoryStream source = new MemoryStream(rspData.datas.get_Item(0)))
			{
				SetEnemyPlayerId(Serializer.Deserialize<KiboDuelPlayerInfo>(source));
			}
			if (UIManager.IsPageShowed("pageKiboDuelInviteWaiting"))
			{
				UIManager.Close("pageKiboDuelInviteWaiting");
			}
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("mode", 6);
			luaOptions.table.Set("playerId", m_pvpEnemyPlayerInfo.playerId);
			UIManager.Open("pagePetDuelMain", luaOptions);
		}
	}

	public void SyncKiboArenaRejectInvite_9532(int errorCode, CSRejectInviteJoin rspData)
	{
		if (errorCode == 0)
		{
			if (UIManager.IsPageShowed("pageKiboDuelInviteWaiting"))
			{
				UIManager.Close("pageKiboDuelInviteWaiting");
			}
			string value = TDWordsTable.GetValue("ui_kiboDuel_17");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}

	public void SyncLeaveRoom_9563(int errorCode, CSUint32 rspData)
	{
		if (errorCode == 0 && rspData.u32 == GetPvpEnemyPlayerId())
		{
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpLeaveRoom);
		}
	}

	public void SyncMultiCampaignPlayerLoaded_9603(int errorCode, CSUint32 rspData)
	{
		if (errorCode == 0 && rspData != null && rspData.u32 == GetPvpEnemyPlayerId())
		{
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpLoadingEnd);
		}
	}

	public void SyncMapChangeReq_9546(int errorCode, ChangeDungeonSync rspData)
	{
		if (errorCode == 0 && (rspData.playerId == GetPvpEnemyPlayerId() || rspData.cancel))
		{
			VarList varList = VarList.Get();
			int value = (int)rspData.dungeonId;
			if (rspData.random)
			{
				value = 0;
			}
			varList.AddInt(value);
			varList.AddInt((int)rspData.playerId);
			varList.AddBool(rspData.ask);
			varList.AddBool(rspData.cancel);
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeMapReq, varList);
		}
	}

	public void SyncMapChangeReply_9548(int errorCode, ReplyChangeDungeonSync rspData)
	{
		if (errorCode == 0)
		{
			VarList varList = VarList.Get();
			varList.AddInt((int)rspData.playerId);
			varList.AddBool(rspData.accept);
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeMapReply, varList);
		}
	}

	public void SyncUIStatus_9565(int errorCode, PlayerUIStatusData rspData)
	{
		if (errorCode == 0 && rspData.playerId == GetPvpEnemyPlayerId())
		{
			VarList varList = VarList.Get();
			varList.AddInt((int)rspData.status);
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeUIStatus, varList);
		}
	}

	public void SyncFormationUpdate_11709(int errorCode, SCKiboDuelGroup rspData)
	{
		if (errorCode == 0 && rspData.playerId == GetPvpEnemyPlayerId())
		{
			m_pvpEnemyPlayerInfo.playerId = rspData.playerId;
			if (rspData.group.heroId != m_pvpEnemyPlayerInfo.data.hero)
			{
				m_pvpEnemyPlayerInfo.data.hero = rspData.group.heroId;
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeFormation);
			}
		}
	}

	public void SnycMatchedRank_11862(int errorCode, SCMatchRankSync rspData)
	{
		if (errorCode != 0)
		{
			return;
		}
		foreach (CommonMatchRank rankData in rspData.rankDatas)
		{
			if (rankData.mode == 1)
			{
				m_rankInfo.UpdateServerData(rankData);
				AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiboAreaRrankUpdate);
			}
		}
	}

	public void SnycKiboDuelArenaCompetitionSeason_11864(int errorCode, SCKiboDuelArenaCompetitionSeasonSync rspData)
	{
		if (errorCode == 0)
		{
			m_rankInfo.UpdateSeasonData(rspData);
		}
	}

	public void Req_CSProtoStartMatch(bool isStartMatching, int dungeonId, Action callback = null)
	{
		m_IsMatching = isStartMatching;
		m_CurMatchingDungeonId = dungeonId;
		if (isStartMatching)
		{
			AzurWorld.KiboDuelArenaMgr.PrepareForNewArenaRound();
		}
		if (AzurWorld.KiboArenaSystemMgr.GetIsRankMode())
		{
			CompetitionStartMatch competitionStartMatch = ProtoFactory.Get<CompetitionStartMatch>();
			competitionStartMatch.mode = 1u;
			competitionStartMatch.cancel = !isStartMatching;
			NetManager.SendMessage(CSProtoIDType.CSProtoCompetitionStartMatch, competitionStartMatch);
		}
		else if (isStartMatching)
		{
			TeamV2StartMatchReq teamV2StartMatchReq = new TeamV2StartMatchReq();
			int gameplayID = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonId).gameplayID;
			teamV2StartMatchReq.target = new TeamV2MatchTarget
			{
				dungeonSystemId = (uint)gameplayID,
				typ = CampaignType.CtKiboduelArenaPvp
			};
			NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2StartMatch, teamV2StartMatchReq);
		}
		else
		{
			TeamV2CancelMatchReq teamV2CancelMatchReq = new TeamV2CancelMatchReq();
			int gameplayID2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonId).gameplayID;
			teamV2CancelMatchReq.target = new TeamV2MatchTarget
			{
				dungeonSystemId = (uint)gameplayID2,
				typ = CampaignType.CtKiboduelArenaPvp
			};
			NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2CancelMatch, teamV2CancelMatchReq);
		}
	}

	public void Req_CSProtoMultiCampaignCreate(int dungeonId, Action callback = null)
	{
		if (m_IsCreatingCampaign)
		{
			float num = Time.realtimeSinceStartup - m_CampaignCreateReqTime;
			if (num < 30f)
			{
				MJLog.LogError("[ARENA] Req_CSProtoMultiCampaignCreate blocked: create in flight, elapsed:{0}s dungeonId:{1}", num, dungeonId, ELogModule.KiboArena);
				return;
			}
		}
		m_IsCreatingCampaign = true;
		m_CampaignCreateReqTime = Time.realtimeSinceStartup;
		AzurWorld.KiboDuelArenaMgr.PrepareForNewArenaRound();
		CSMultiCampaignStart cSMultiCampaignStart = ProtoFactory.Get<CSMultiCampaignStart>();
		cSMultiCampaignStart.dungeonId = (uint)dungeonId;
		if (AzurWorld.KiboArenaSystemMgr.GetIsRankMode())
		{
			cSMultiCampaignStart.dungeonId = (uint)m_rankedMatchDungeonId;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignCreate, cSMultiCampaignStart, (int errCode, object rspData) =>
		{
			if (errCode > 0)
			{
				m_IsCreatingCampaign = false;
			}
			else if (callback != null)
			{
				callback();
			}
		});
	}

	public void ClearCampaignCreateGuard()
	{
		m_IsCreatingCampaign = false;
	}

	public void ReqInvitePlayer(int playerId, int dungeonId)
	{
		TeamV2InviteReq teamV2InviteReq = ProtoFactory.Get<TeamV2InviteReq>();
		teamV2InviteReq.targetPlayer = (uint)playerId;
		teamV2InviteReq.teamTyp = 401;
		teamV2InviteReq.target = new TeamV2Target();
		teamV2InviteReq.target.dungeonSystemId = 0u;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2Invite, teamV2InviteReq, null, isMask: false);
	}

	public void CancelReqInvitePlayer(int playerId)
	{
		TeamV2CancelInviteReq teamV2CancelInviteReq = ProtoFactory.Get<TeamV2CancelInviteReq>();
		teamV2CancelInviteReq.targetPlayer = (uint)playerId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2CancelInvite, teamV2CancelInviteReq, null, isMask: false);
	}

	public void ReqAcceptPlayer(long teamId, int dungeonId, bool isAccepted, int targetPlayerId = 0)
	{
		TeamV2ReplyInviteReq teamV2ReplyInviteReq = ProtoFactory.Get<TeamV2ReplyInviteReq>();
		teamV2ReplyInviteReq.SetReject(!isAccepted);
		teamV2ReplyInviteReq.SetPlayerId((uint)targetPlayerId);
		teamV2ReplyInviteReq.SetTargetPlayer(AzurWorld.playerMgr.myPlayerId);
		teamV2ReplyInviteReq.SetTeamId(teamId);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2ReplyInvite, teamV2ReplyInviteReq);
	}

	public void ReqLeaveRoom()
	{
		TeamV2LeaveTeamReq teamV2LeaveTeamReq = new TeamV2LeaveTeamReq();
		teamV2LeaveTeamReq.teamId = m_teamId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2LeaveTeam, teamV2LeaveTeamReq);
	}

	public void ReqChangeMap(int dungeonId, bool isCancel = false)
	{
		if (isCancel)
		{
			TeamV2CancelChangeTargetReq teamV2CancelChangeTargetReq = new TeamV2CancelChangeTargetReq();
			teamV2CancelChangeTargetReq.teamId = m_teamId;
			NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2CancelChangeTarget, teamV2CancelChangeTargetReq);
			return;
		}
		TeamV2StartChangeTargetReq teamV2StartChangeTargetReq = new TeamV2StartChangeTargetReq();
		teamV2StartChangeTargetReq.teamId = m_teamId;
		teamV2StartChangeTargetReq.target = new TeamV2Target();
		int gameplayID = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonId).gameplayID;
		teamV2StartChangeTargetReq.target.dungeonSystemId = (uint)gameplayID;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2StartChangeTarget, teamV2StartChangeTargetReq);
	}

	public void ReqReplyMapChange(int dungeonId, bool accept)
	{
		TeamV2VoteChangeTargetReq teamV2VoteChangeTargetReq = new TeamV2VoteChangeTargetReq();
		teamV2VoteChangeTargetReq.teamId = m_teamId;
		teamV2VoteChangeTargetReq.accept = accept;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2VoteChangeTarget, teamV2VoteChangeTargetReq);
	}

	public void ReqChangeUIStatus(int playerId, int status)
	{
		PlayerUIStatusData playerUIStatusData = ProtoFactory.Get<PlayerUIStatusData>();
		playerUIStatusData.playerId = (uint)playerId;
		playerUIStatusData.status = (uint)status;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerUIStatusReq, playerUIStatusData, null, isMask: false);
	}

	public void ReqKiboArenaPvpReStart(int op)
	{
		CSKiboDuelArenaRestartConfirm cSKiboDuelArenaRestartConfirm = ProtoFactory.Get<CSKiboDuelArenaRestartConfirm>();
		cSKiboDuelArenaRestartConfirm.op = (CSKiboDuelArenaRestartConfirm.ConfirmOp)op;
		NetManager.SendMessage(CSProtoIDType.CSProtoArenaRestartConfirm, cSKiboDuelArenaRestartConfirm);
	}

	public void ReqLoadingPageComplete()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoadingPageComplete);
	}

	public void ReqMatchRankGetReward(int rewardId)
	{
		CSMatchRankGetReward cSMatchRankGetReward = ProtoFactory.Get<CSMatchRankGetReward>();
		cSMatchRankGetReward.mode = 1u;
		cSMatchRankGetReward.rewardId = (uint)rewardId;
		NetManager.SendMessage(CSProtoIDType.CSProtoMatchRankGetReward, cSMatchRankGetReward);
	}

	public void ReqTeamV2Prepare(bool isCancel)
	{
		if (!isCancel)
		{
			AzurWorld.KiboDuelArenaMgr.PrepareForNewArenaRound();
		}
		TeamV2PrepareReq teamV2PrepareReq = new TeamV2PrepareReq();
		teamV2PrepareReq.teamId = m_teamId;
		teamV2PrepareReq.cancel = isCancel;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2Prepare, teamV2PrepareReq);
	}

	public void SyncKiboArenaInvite_11859(TeamV2InviteSync rsp)
	{
		switch (rsp.reason)
		{
		case InviteSyncReason.IsrInviting:
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("playerId", (int)rsp.inviting.targetPlayer);
			luaTable.Set("title", TDWordsTable.GetValue("ui_kiboDuel_15"));
			luaTable.Set("content", string.Format(TDWordsTable.GetValue("ui_kiboDuel_80"), rsp.inviting.targetPlayerName));
			luaTable.Set("showMode", 2);
			UIManager.Open<PageKiboDuelInviteWaiting>(ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
			break;
		}
		case InviteSyncReason.IsrInvited:
			if (AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg(EFlyMsgLimitType.KiboDuel))
			{
				MultiAcceptData multiAcceptData = ClassManager.Get<MultiAcceptData>();
				multiAcceptData.InvitedPlayerId = (int)rsp.invited.playerId;
				multiAcceptData.InvitedPlayerName = rsp.invited.playerName;
				multiAcceptData.TeamId = (int)rsp.invited.teamId;
				multiAcceptData.DungeonId = TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetData((int)rsp.invited.target.dungeonSystemId).dungeonId;
				multiAcceptData.TeamType = (int)rsp.invited.teamTyp;
				multiAcceptData.TickTime = Time.realtimeSinceStartup;
				ColorUtility.TryParseHtmlString("#9A4758", out var color);
				multiAcceptData.TitleColor = color;
				multiAcceptData.SmallTitle = TDWordsTable.GetValue("ui_kiboDuel_05");
				multiAcceptData.Title = TDWordsTable.GetValue("ui_kiboDuel_78");
				AzurWorld.FlymsgManager.Enqueue("kiboDuelInvite_flyMsg", multiAcceptData);
			}
			break;
		case InviteSyncReason.IsrInviteJoinTeamReject:
			if (UIManager.IsPageShowed("pageKiboDuelInviteWaiting"))
			{
				UIManager.Close("pageKiboDuelInviteWaiting");
			}
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_kiboDuel_17"));
			break;
		case InviteSyncReason.IsrInvitingReject:
			if (UIManager.IsPageShowed("pageKiboDuelInviteWaiting"))
			{
				UIManager.Close("pageKiboDuelInviteWaiting");
			}
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_kiboDuel_17"));
			break;
		case InviteSyncReason.IsrInvitedCancel:
		{
			bool flag = false;
			foreach (PriorityItem item in AzurWorld.FlymsgManager.FlymsgPlaying)
			{
				if (item.name == "kiboDuelInvite_flyMsg")
				{
					flag = true;
					break;
				}
			}
			AzurWorld.FlymsgManager.ClearFlymsg();
			if (flag)
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_16"));
			}
			break;
		}
		case InviteSyncReason.IsrInvitedReject:
			AzurWorld.FlymsgManager.ClearFlymsg();
			break;
		case InviteSyncReason.IsrInvitingCancel:
		case InviteSyncReason.IsrInvitingAccept:
		case InviteSyncReason.IsrInvitedAccept:
		case InviteSyncReason.IsrInvitedJoinTeam:
			break;
		}
	}

	public void SyncKiboArenaTeamUpdate_11823(TeamV2TeamUpdateNotify rsp)
	{
		switch (rsp.reason)
		{
		case TeamV2UpdateReason.T2urJoin:
			if (rsp.team == null)
			{
				break;
			}
			m_teamId = (int)rsp.team.teamId;
			if (rsp.team.memberLists.Count != 2)
			{
				break;
			}
			{
				foreach (TeamV2Member memberList in rsp.team.memberLists)
				{
					if ((int)memberList.playerId != AzurWorld.playerMgr.myPlayerId)
					{
						KiboDuelPlayerInfo kiboDuelPlayerInfo = ProtoFactory.Get<KiboDuelPlayerInfo>();
						kiboDuelPlayerInfo.SetPlayerId(memberList.playerId);
						enemyRank = (int)memberList.data.rank;
						enemyName = memberList.data.name;
						kiboDuelPlayerInfo.data = memberList.data.petDuelGroup;
						SetEnemyPlayerId(kiboDuelPlayerInfo);
						SyncPvpEnemyAvatarData(memberList);
						if (UIManager.IsPageShowed("pageKiboDuelInviteWaiting"))
						{
							UIManager.Close("pageKiboDuelInviteWaiting");
						}
						if (UIManager.IsPageShowed("pagePetFinishDuel") || UIManager.IsPageShowed("PageFailureKiboDuel"))
						{
							break;
						}
						if (rsp.team.target != null)
						{
							StoreManager.GetStore<TeamMatchStore>().Beh.InitDungeon((int)rsp.team.target.dungeonSystemId, CampaignType.CtKiboduelArenaPvp);
						}
						LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
						luaOptions.table.Set("mode", 6);
						luaOptions.table.Set("playerId", m_pvpEnemyPlayerInfo.playerId);
						UIManager.Open("pagePetDuelMain", luaOptions);
					}
				}
				break;
			}
		case TeamV2UpdateReason.T2urFsmMatchSucc:
			if (rsp.team == null || rsp.team.memberLists.Count != 2)
			{
				break;
			}
			{
				foreach (TeamV2Member memberList2 in rsp.team.memberLists)
				{
					if ((int)memberList2.playerId != AzurWorld.playerMgr.myPlayerId)
					{
						KiboDuelPlayerInfo kiboDuelPlayerInfo2 = ProtoFactory.Get<KiboDuelPlayerInfo>();
						kiboDuelPlayerInfo2.SetPlayerId(memberList2.playerId);
						enemyRank = (int)memberList2.data.rank;
						enemyName = ((memberList2.data.name == string.Empty) ? TDRandomNameTable.GetOneRandomName() : memberList2.data.name);
						kiboDuelPlayerInfo2.data = memberList2.data.petDuelGroup;
						SetEnemyPlayerId(kiboDuelPlayerInfo2);
						SyncPvpEnemyAvatarData(memberList2);
						m_IsMatching = false;
						m_CurMatchingDungeonId = 0;
						AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpMatchSucess);
					}
				}
				break;
			}
		case TeamV2UpdateReason.T2urFsmChange:
		{
			VarList varList = VarList.Get();
			int num2 = (int)rsp.team.changeTarget.dungeonSystemId;
			if (num2 != 0)
			{
				TDKiboDuelPvp data2 = TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetData(num2);
				if (data2 == null)
				{
					break;
				}
				num2 = data2.dungeonId;
			}
			varList.AddInt(num2);
			if (rsp.team.changeVotes.Length != 0)
			{
				varList.AddInt((int)rsp.team.changeVotes[0]);
			}
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeMapReq, varList);
			break;
		}
		case TeamV2UpdateReason.T2urFsmMatchCancel:
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpMatchCancel);
			break;
		case TeamV2UpdateReason.T2urFsmChangeSucc:
		{
			int num = (int)rsp.team.target.dungeonSystemId;
			if (num != 0)
			{
				TDKiboDuelPvp data = TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetData(num);
				if (data == null)
				{
					break;
				}
				num = data.dungeonId;
			}
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeMapReply, VarList.Get() < 1 < num);
			break;
		}
		case TeamV2UpdateReason.T2urFsmChangeFail:
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeMapReply, VarList.Get() < 2);
			break;
		case TeamV2UpdateReason.T2urFsmChangeCheckFail:
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeMapReply, VarList.Get() < 3);
			break;
		case TeamV2UpdateReason.T2urCancelChangeTarget:
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeMapReply, VarList.Get() < 4);
			break;
		}
	}

	public void SyncLeaveTeam_11826(TeamV2MemberLeaveNotify rspData)
	{
		if (rspData.playerId == AzurWorld.playerMgr.myPlayerId)
		{
			m_teamId = 0;
			RemoveKiboDuelInviteFlymsg();
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpLeaveRoom);
			if (UIManager.IsPageShowed("pagePetDuelMain") && rspData.reason == TeamV2LeaveReason.T2lrPvpReject)
			{
				string value = TDWordsTable.GetValue("ui_kiboDuel_39");
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
			}
		}
	}

	private void RemoveKiboDuelInviteFlymsg()
	{
		FlymsgManager flymsgManager = AzurWorld.FlymsgManager;
		for (int num = flymsgManager.FlymsgPlaying.Count - 1; num >= 0; num--)
		{
			if (flymsgManager.FlymsgPlaying.get_Item(num).name == "kiboDuelInvite_flyMsg")
			{
				flymsgManager.CancelFlymsg(flymsgManager.FlymsgPlaying.get_Item(num).UUID, "KiboDuelLeaveTeam");
			}
		}
		for (object obj = flymsgManager.PopFlymsg("kiboDuelInvite_flyMsg"); obj != null; obj = flymsgManager.PopFlymsg("kiboDuelInvite_flyMsg"))
		{
			if (obj is IClass { objIndex: >0u } obj2)
			{
				ClassManager.Free(obj2);
			}
		}
	}

	public void SyncTeamMemberInfo_11825(TeamV2MemberUpdateNotify rspData)
	{
		if (rspData.member.playerId == GetPvpEnemyPlayerId())
		{
			bool flag = isHeroChanged(rspData.member.data.petDuelGroup.hero);
			bool flag2 = isPetFormationChanged(rspData.member.data.petDuelGroup);
			m_pvpEnemyPlayerInfo.data = rspData.member.data.petDuelGroup;
			SyncPvpEnemyAvatarData(rspData.member);
			if (flag)
			{
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeHero);
			}
			if (flag2)
			{
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeFormation);
			}
			VarList varList = VarList.Get();
			varList.AddInt((int)rspData.member.data.uiStatus);
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SyncPvpChangeUIStatus, varList);
		}
	}

	public bool isHeroChanged(uint hero)
	{
		return m_pvpEnemyPlayerInfo.data.hero != hero;
	}

	public bool isPetFormationChanged(PetDuelGroupNormalInfo info)
	{
		if (m_pvpEnemyPlayerInfo.data.pets.Count != info.pets.Count)
		{
			return true;
		}
		for (int i = 0; i < info.pets.Count; i++)
		{
			if (i > m_pvpEnemyPlayerInfo.data.pets.Count - 1 || m_pvpEnemyPlayerInfo.data.pets.get_Item(i).id != info.pets.get_Item(i).id || m_pvpEnemyPlayerInfo.data.pets.get_Item(i).catchItem != info.pets.get_Item(i).catchItem)
			{
				return true;
			}
		}
		return false;
	}

	public override void Initialize()
	{
	}

	public void SyncPlayerHandList(SCKiboDuelArenaCardInfo rspData)
	{
		cd = rspData.globalCdEndtime;
		arenaPetguids.Clear();
		if (rspData.petGuids != null)
		{
			ulong[] petGuids = rspData.petGuids;
			foreach (ulong item in petGuids)
			{
				arenaPetguids.Add(item);
			}
		}
		cdEndTime = rspData.globalCdEndtime;
		AzurWorld.KiboArenaSystemMgr.RefreshCardList();
	}

	public void SyncSelfPetInfo(List<KiboDuelPetAttrInfo> petInfos)
	{
		allFormationPetGuid.Clear();
		foreach (KiboDuelPetAttrInfo petInfo in petInfos)
		{
			allFormationPetGuid.Add(petInfo.petGuid.guid);
		}
		AzurWorld.KiboArenaSystemMgr.InitCardList();
	}

	public void SyncEnemyPetInfo(List<KiboDuelPetAttrInfo> petInfos)
	{
		allEnemyPetGuid.Clear();
		List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		foreach (KiboDuelPetAttrInfo petInfo in petInfos)
		{
			allEnemyPetGuid.Add(petInfo.petGuid.guid);
			PetData arenaPet = store.GetArenaPet(petInfo.petGuid.guid);
			if (arenaPet != null)
			{
				list.Add(new KiboDuelFormationPetInfo
				{
					guid = petInfo.petGuid.guid,
					petConfigId = arenaPet.configId
				});
			}
		}
		AzurWorld.KiboDuelSystemMgr.InitEnemyKiboDuelPetName(list);
	}

	public void SyncFirstCardInfo(SCKiboDuelArenaFirstInfo rspData)
	{
		int id = (int)rspData.id;
		ulong petGuid = rspData.petGuid;
		firstPickInfo.set_Item(id, petGuid);
		if (rspData.id != AzurWorld.playerMgr.myPlayerId)
		{
			enemyCatchItem = (int)rspData.catchItem;
		}
		if (!(initPickReadyState.TryGetValue(id, out var value) & value))
		{
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.OnInitCardPick, VarList.Get() < id < petGuid);
		}
	}

	public void SyncPlayerInfo(SCKiboDuelPVPAllInfo rspData)
	{
		foreach (KiboDuelPVPPlayerInfo playerInfo in rspData.playerInfoes)
		{
			int playerId = (int)playerInfo.playerId;
			int playerCamp = (int)playerInfo.playerCamp;
			playerCampDict.set_Item(playerId, playerCamp);
			if (playerId != AzurWorld.playerMgr.myPlayerId)
			{
				enemyId = playerId;
				enemyRank = (int)playerInfo.rank;
			}
		}
	}

	public void SyncInitPickState(SCKiboDuelArenaFirstConfirmInfo rspData)
	{
		foreach (KiboDuelArenaFirstConfirmInfo confirmInfo in rspData.confirmInfos)
		{
			int playerId = (int)confirmInfo.playerId;
			bool isConfirm = confirmInfo.isConfirm;
			initPickReadyState.set_Item(playerId, isConfirm);
		}
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.OnInitPickPlayerConfirm);
	}

	public bool CheckPlayerConfirm(bool isSelf)
	{
		if (isSelf)
		{
			initPickReadyState.TryGetValue((int)AzurWorld.playerMgr.myPlayerId, out var value);
			return value;
		}
		initPickReadyState.TryGetValue(enemyId, out var value2);
		return value2;
	}

	public void SyncScoreInfo(SCKiboDuelArenaScoreInfo rspData)
	{
		foreach (KiboDuelArenaScoreInfo scoreInfo in rspData.scoreInfos)
		{
			int camp = (int)scoreInfo.camp;
			int score = (int)scoreInfo.score;
			foreach (KeyValuePair<int, int> item in playerCampDict)
			{
				int key = item.Key;
				if (item.Value == camp)
				{
					scoreDict.set_Item(key, score);
					break;
				}
			}
		}
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.RefreshScore);
	}

	public int GetScore(bool isSelf)
	{
		int key = (isSelf ? ((int)AzurWorld.playerMgr.myPlayerId) : enemyId);
		scoreDict.TryGetValue(key, out var value);
		return value;
	}

	public void SyncCostInfo(SCKiboDuelArenaActionPointSync rspData)
	{
		maxCost = rspData.maxPoints / 100;
		currentCost = (float)rspData.currentPoints / 100f;
		AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.RefreshKiBoDuelCost, VarList.Get() < currentCost);
	}

	public void OnSocket_11800(SCKiboDuelArenaInfo rspData)
	{
		if (isInBuffTime != rspData.inSpeedStage)
		{
			isInBuffTime = rspData.inSpeedStage;
		}
		AzurWorld.KiboArenaSystemMgr.NotifyBuffTime(rspData.statusElapsedTime);
	}

	public void ClearData()
	{
		enemyId = 0;
		maxCost = 0;
		currentCost = 0f;
		cdEndTime = 0uL;
		enemyCatchItem = 0;
		isInBuffTime = false;
		arenaPetguids.Clear();
		firstPickInfo.Clear();
		playerCampDict.Clear();
		initPickReadyState.Clear();
		scoreDict.Clear();
	}

	public override void Clear()
	{
		ClearData();
		m_pvpEnemyAvatarData = null;
		m_pvpEnemyAvatarPlayerId = 0uL;
	}

	public bool GetisMatching()
	{
		return m_IsMatching;
	}

	public ulong GetPvpEnemyPlayerId()
	{
		if (m_pvpEnemyPlayerInfo == null)
		{
			return 0uL;
		}
		return m_pvpEnemyPlayerInfo.playerId;
	}

	public ulong GetPvpEnemyHeroId()
	{
		if (m_pvpEnemyPlayerInfo == null)
		{
			return 0uL;
		}
		return m_pvpEnemyPlayerInfo.data.hero;
	}

	public uint GetPvpEnemyHeroSkinId()
	{
		if (m_pvpEnemyPlayerInfo?.data == null)
		{
			return 0u;
		}
		return m_pvpEnemyPlayerInfo.data.heroSkinId;
	}

	public uint GetPvpEnemySpawnerId()
	{
		if (m_pvpEnemyPlayerInfo?.data == null)
		{
			return 0u;
		}
		return m_pvpEnemyPlayerInfo.data.spawnerId;
	}

	public int GetCurMatchingDungeonId()
	{
		return m_CurMatchingDungeonId;
	}

	public LuaTable GetKiboArenaPvpEnemyFormationInfo()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		if (m_pvpEnemyPlayerInfo != null && m_pvpEnemyPlayerInfo.data != null)
		{
			luaTable.Set("pet_guids", m_pvpEnemyPlayerInfo.data.pets);
			luaTable.Set("hero", m_pvpEnemyPlayerInfo.data.hero);
			luaTable.Set("hero_skin_id", m_pvpEnemyPlayerInfo.data.heroSkinId);
		}
		return luaTable;
	}

	public void SetEnemyPlayerId(KiboDuelPlayerInfo info)
	{
		m_pvpEnemyPlayerInfo = info;
		m_pvpEnemyAvatarData = null;
		m_pvpEnemyAvatarPlayerId = 0uL;
	}

	public AvatarData GetPvpEnemyAvatarData(ulong playerId)
	{
		if (m_pvpEnemyAvatarPlayerId != playerId)
		{
			return null;
		}
		return m_pvpEnemyAvatarData;
	}

	private void SyncPvpEnemyAvatarData(TeamV2Member member)
	{
		m_pvpEnemyAvatarData = null;
		m_pvpEnemyAvatarPlayerId = member.playerId;
		if (member.data.wardrobe == null || member.data.clothes == null)
		{
			return;
		}
		PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();
		playerWardrobeData.Populate(member.data.wardrobe);
		playerWardrobeData.PopulateDecorate(member.data.clothes);
		AvatarData avatarData = new AvatarData();
		avatarData.Refresh(playerWardrobeData);
		int num = ((avatarData.Sex != 0) ? avatarData.Sex : ((int)member.data.clothes.sex));
		if (num == 1 || num == 2)
		{
			if (member.data.wardrobe.parts.Count == 0 || avatarData.Complexion <= 0)
			{
				AvatarData avatarData2 = new AvatarData();
				avatarData2.SetDefaultAvatarData(num);
				avatarData.CopyPartInfoFrom(avatarData2);
				avatarData.SetSex(num);
			}
			m_pvpEnemyAvatarData = avatarData.Freeze();
		}
	}

	public KiboArenaRankInfo GetRankInfo()
	{
		return m_rankInfo;
	}

	public int GetPlayerRank()
	{
		return m_rankInfo.rank;
	}

	public int GetEnemyRank()
	{
		if (enemyRank != 0)
		{
			return enemyRank;
		}
		return 1;
	}

	public string GetEnemyName()
	{
		return enemyName;
	}
}
