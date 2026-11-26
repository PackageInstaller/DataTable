using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.FlyMsgManager.Flymsg;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using Protocal.Scene;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class TeamMatchStore : BaseStore
{
	private const double INVITE_FRIEND_CD = 30.0;

	private const string INVITE_FRIEND_CD_TIMER_TAG = "invite_friend_cd_timer_tag";

	private Dictionary<uint, double> m_inviteCdEndTimeDic = new Dictionary<uint, double>();

	private Queue<TeamV2InviteJoinTeamReq> m_waitingInvitations = new Queue<TeamV2InviteJoinTeamReq>();

	private List<SettlementTeamMember> m_cachedMemberList;

	public TeamMatchDataBeh Beh;

	public void req_MultipleTeamSettlementOption(bool bStay)
	{
		CSSetMultiCampaignTeamOption cSSetMultiCampaignTeamOption = ProtoFactory.Get<CSSetMultiCampaignTeamOption>();
		cSSetMultiCampaignTeamOption.SetStay(bStay);
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignSetTeamOptionReq, cSSetMultiCampaignTeamOption);
	}

	public void req_InviteFriendJoinTeam(CampaignType type, int systemId, uint playerId)
	{
		if (IsInviteInCD(playerId))
		{
			return;
		}
		_RefreshInviteCD(playerId);
		TeamV2InviteJoinTeamReq teamV2InviteJoinTeamReq = ProtoFactory.Get<TeamV2InviteJoinTeamReq>();
		teamV2InviteJoinTeamReq.SetPlayerId(playerId);
		if (!Beh.IsCreateSTeamed())
		{
			if (m_waitingInvitations == null)
			{
				m_waitingInvitations = new Queue<TeamV2InviteJoinTeamReq>();
			}
			m_waitingInvitations.Enqueue(teamV2InviteJoinTeamReq);
			Beh.CSProtoTeamV2CreateTeam();
		}
		else
		{
			teamV2InviteJoinTeamReq.SetTeamId(Beh.CurTeam.teamId);
			NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2InviteJoinTeam, teamV2InviteJoinTeamReq);
		}
	}

	public void ClearFriendInviteQueue(bool send = true)
	{
		Queue<TeamV2InviteJoinTeamReq> waitingInvitations = m_waitingInvitations;
		if (waitingInvitations == null || waitingInvitations.Count <= 0 || !Beh.IsCreateSTeamed())
		{
			return;
		}
		if (!send)
		{
			m_waitingInvitations.Clear();
			return;
		}
		long teamId = Beh.CurTeam.teamId;
		while (m_waitingInvitations.Count > 0)
		{
			TeamV2InviteJoinTeamReq teamV2InviteJoinTeamReq = m_waitingInvitations.Dequeue();
			teamV2InviteJoinTeamReq.teamId = teamId;
			NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2InviteJoinTeam, teamV2InviteJoinTeamReq);
		}
	}

	public void req_ResponseInviteJoin(bool accept, long teamId)
	{
		TeamV2ReplyInviteJoinReq teamV2ReplyInviteJoinReq = ProtoFactory.Get<TeamV2ReplyInviteJoinReq>();
		teamV2ReplyInviteJoinReq.SetIsAccept(accept);
		teamV2ReplyInviteJoinReq.SetPlayerId(AzurWorld.playerMgr.myPlayerId);
		teamV2ReplyInviteJoinReq.SetTeamId(teamId);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2ReplyInviteJoin, teamV2ReplyInviteJoinReq);
	}

	public void CacheTeam(List<InitMapMember> teamMembers, int dungeonId, CampaignType campaignType)
	{
		bool flag = Beh.IsCreateSTeamed();
		if (m_cachedMemberList == null)
		{
			m_cachedMemberList = new List<SettlementTeamMember>(teamMembers.Count);
		}
		ClearTeamMemberList();
		for (int i = 0; i < teamMembers.Count; i++)
		{
			m_cachedMemberList.Add(new SettlementTeamMember
			{
				teamMember = teamMembers.get_Item(i),
				stayState = ((!flag && AzurWorld.playerMgr?.myPlayerId != teamMembers.get_Item(i).pid) ? EMultipleTeamMemberStayState.Quit : EMultipleTeamMemberStayState.Waiting)
			});
		}
		EDungeonEntrustChallengeType challengeType;
		int num;
		switch (campaignType)
		{
		default:
			return;
		case CampaignType.CtDungeonMaterial:
		{
			TDDungeonMaterial dataByDungeonId3 = TDDungeonMaterialTable.GetDataByDungeonId(dungeonId);
			challengeType = EDungeonEntrustChallengeType.MultiMaterial;
			num = ((!(dataByDungeonId3 == null)) ? dataByDungeonId3.id : 0);
			break;
		}
		case CampaignType.CtDungeonWeekly:
		{
			TDDungeonWeekly dataByDungeonId2 = TDDungeonWeeklyTable.GetDataByDungeonId(dungeonId);
			challengeType = EDungeonEntrustChallengeType.MultiWeeklyBoss;
			num = ((!(dataByDungeonId2 == null)) ? dataByDungeonId2.id : 0);
			break;
		}
		case CampaignType.CtScene:
		{
			TDDungeonCrisiscrusade dataByDungeonId = TDDungeonCrisiscrusadeTable.GetDataByDungeonId(dungeonId);
			challengeType = EDungeonEntrustChallengeType.MultiCrisiscrusade;
			num = ((!(dataByDungeonId == null)) ? dataByDungeonId.id : 0);
			break;
		}
		}
		if (num > 0 && AzurWorld.DungeonEntrustManager.store != null)
		{
			AzurWorld.DungeonEntrustManager.store.SetCurChallenge(challengeType, num);
		}
	}

	public void ClearTeamMemberList()
	{
		m_cachedMemberList.Clear();
	}

	public List<SettlementTeamMember> GetCachedMemberLists()
	{
		return m_cachedMemberList;
	}

	public void CheckNeedQuitTeamWhenExitDungeon()
	{
		if (Beh.IsCreateSTeamed())
		{
			req_MultipleTeamSettlementOption(bStay: false);
		}
	}

	public bool IsInviteInCD(uint playerId)
	{
		if (m_inviteCdEndTimeDic.TryGetValue(playerId, out var value))
		{
			return value > TimeUtility.NowServer;
		}
		return false;
	}

	public double GetInviteCdEndInterval(uint playerId)
	{
		return m_inviteCdEndTimeDic.GetValueOrDefault(playerId, 0.0) - TimeUtility.NowServer;
	}

	public string GetInviteCdTimerTag()
	{
		return "invite_friend_cd_timer_tag";
	}

	public void OnInviteSync(int errorCode, TeamV2InviteSync rsp)
	{
		if (errorCode != 0)
		{
			return;
		}
		TeamV2InviteJoinTeam inviteJoinTeam = rsp.inviteJoinTeam;
		CampaignType? campaignType;
		if (inviteJoinTeam == null)
		{
			TeamV2Invite invited = rsp.invited;
			campaignType = ((invited != null) ? new CampaignType?(invited.teamTyp) : rsp.inviting?.teamTyp);
		}
		else
		{
			campaignType = inviteJoinTeam.teamTyp;
		}
		CampaignType? campaignType2 = campaignType;
		if (campaignType2.HasValue && campaignType2 == CampaignType.CtKiboduelArenaPvp)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncKiboArenaInvite_11859(rsp);
			return;
		}
		switch (rsp.reason)
		{
		case InviteSyncReason.IsrInvitedJoinTeam:
			_ShowInviteFlyMsg(rsp);
			break;
		case InviteSyncReason.IsrInviteJoinTeamReject:
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_multiplayer_refuse"));
			break;
		}
	}

	private void _RefreshInviteCD(uint playerId)
	{
		m_inviteCdEndTimeDic.set_Item(playerId, TimeUtility.NowServer + 30.0);
	}

	private void _ShowInviteFlyMsg(TeamV2InviteSync rsp)
	{
		if (!AzurWorld.MultiTeamMgr.CanShowMultipleTeamInvite())
		{
			return;
		}
		CampaignType teamTyp = rsp.inviteJoinTeam.teamTyp;
		if (teamTyp == CampaignType.CtDungeonMaterial || teamTyp == CampaignType.CtDungeonWeekly || teamTyp == CampaignType.CtScene)
		{
			string title = teamTyp switch
			{
				CampaignType.CtDungeonMaterial => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData((int)rsp.inviteJoinTeam.target.dungeonSystemId).name.value, 
				CampaignType.CtDungeonWeekly => TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData((int)rsp.inviteJoinTeam.target.dungeonSystemId).name.value, 
				CampaignType.CtScene => TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData((int)rsp.inviteJoinTeam.target.dungeonSystemId).name.value, 
				_ => string.Empty, 
			};
			TeamMatchInviteData teamMatchInviteData = ClassManager.Get<TeamMatchInviteData>();
			teamMatchInviteData.OnReset();
			TeamMatchInviteData teamMatchInviteData2 = teamMatchInviteData;
			teamMatchInviteData2.SystemId = teamTyp switch
			{
				CampaignType.CtDungeonMaterial => 1734, 
				CampaignType.CtDungeonWeekly => 1735, 
				CampaignType.CtScene => 1733, 
				_ => 0, 
			};
			teamMatchInviteData.InvitePlayerId = rsp.inviteJoinTeam.playerId;
			teamMatchInviteData.InvitePlayerName = rsp.inviteJoinTeam.playerName;
			teamMatchInviteData.TeamId = rsp.inviteJoinTeam.teamId;
			teamMatchInviteData.TickTime = Time.realtimeSinceStartup;
			teamMatchInviteData.Title = title;
			ColorUtility.TryParseHtmlString("#4E657A", out var color);
			teamMatchInviteData.TitleColor = color;
			TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(teamMatchInviteData.SystemId);
			if (data != null)
			{
				teamMatchInviteData.SmallTitle = data.name.value;
			}
			AzurWorld.FlymsgManager.Enqueue("teamMatchInvite_flyMsg", teamMatchInviteData);
		}
	}

	public void OnTeamOption(int errorCode, MultiCampaignPlayerTeamOption option)
	{
		if (errorCode > 0)
		{
			return;
		}
		List<SettlementTeamMember> cachedMemberList = m_cachedMemberList;
		if (cachedMemberList == null || cachedMemberList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_cachedMemberList.Count; i++)
		{
			if (m_cachedMemberList.get_Item(i).teamMember.pid == option.playerId)
			{
				m_cachedMemberList.get_Item(i).stayState = (option.stay ? EMultipleTeamMemberStayState.Stay : EMultipleTeamMemberStayState.Quit);
				break;
			}
		}
		VarList varList = VarList.Get();
		varList.AddUint(option.playerId);
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.MemberStayStateUpdate, varList);
	}

	public override void Initialize()
	{
		Beh = new TeamMatchDataBeh();
	}

	public override void Clear()
	{
		Beh.Clear();
	}

	public static TeamMatchStore GetStore()
	{
		return StoreManager.GetStore<TeamMatchStore>();
	}

	public static CampaignType GetCampTypeBySystemId(int systemId)
	{
		return systemId switch
		{
			1734 => CampaignType.CtDungeonMaterial, 
			1735 => CampaignType.CtDungeonWeekly, 
			_ => CampaignType.CtScene, 
		};
	}

	public static int GetSystemIdByCampType(CampaignType campType)
	{
		return campType switch
		{
			CampaignType.CtDungeonMaterial => 1734, 
			CampaignType.CtDungeonWeekly => 1735, 
			_ => 1734, 
		};
	}
}
