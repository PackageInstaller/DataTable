using System.Text;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public class MultiNetComponent
{
	private MultiEnumChange m_enumChange = new MultiEnumChange();

	private int m_indexCount;

	public void Init()
	{
	}

	public void Dispose()
	{
	}

	public void ReqCreateTeam(int levelId, EMultiTeamType teamType, int siteId)
	{
		CSCreateMatchTeam cSCreateMatchTeam = ProtoFactory.Get<CSCreateMatchTeam>();
		cSCreateMatchTeam.dungeonId = (uint)levelId;
		m_enumChange.ChangeSystemToWorldEnum(teamType, out var worldType);
		cSCreateMatchTeam.sceneType = (uint)worldType;
		if (teamType == EMultiTeamType.MultiNest)
		{
			cSCreateMatchTeam.dungeonSite = (uint)siteId;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoCreateMatchTeam, cSCreateMatchTeam, null, isMask: false);
	}

	public void ExitTeam(bool isDisbandTeam)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (isDisbandTeam ? 1u : 0u);
		NetManager.SendMessage(CSProtoIDType.CSProtoLeaveMatchTeam, cSUint, null, isMask: false);
	}

	public void KickOutPlayer(ulong playerId)
	{
		CSKickOutMatchTeam cSKickOutMatchTeam = ProtoFactory.Get<CSKickOutMatchTeam>();
		cSKickOutMatchTeam.pid = (uint)playerId;
		NetManager.SendMessage(CSProtoIDType.CSProtoKickOutMatchTeam, cSKickOutMatchTeam, null, isMask: false);
	}

	public void ReqInvitePlayer(ulong playerId, int position, int dungeonId)
	{
		CSInviteJoin cSInviteJoin = ProtoFactory.Get<CSInviteJoin>();
		cSInviteJoin.pid = (uint)playerId;
		cSInviteJoin.position = (uint)position;
		cSInviteJoin.isQuit = false;
		cSInviteJoin.dungeonId = (uint)dungeonId;
		NetManager.SendMessage(CSProtoIDType.CSProtoInviteJoin, cSInviteJoin, null, isMask: false);
	}

	public void ReqAcceptInvitePlayer(ulong teamId, bool isAccepted)
	{
		CSReplyInviteJoin cSReplyInviteJoin = ProtoFactory.Get<CSReplyInviteJoin>();
		cSReplyInviteJoin.inviteId = teamId;
		cSReplyInviteJoin.isAccept = isAccepted;
		NetManager.SendMessage(CSProtoIDType.CSProtoReplyInviteJoin, cSReplyInviteJoin, null, isMask: false);
	}

	public void ReqPushTeamWorld(int levelId, int TeamId, string playerName, EMultiTeamType teamType)
	{
		long value = AzurWorld.playerMgr.myPlayerId * 10 + m_indexCount;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(levelId);
		stringBuilder.Append(":");
		stringBuilder.Append(TeamId);
		stringBuilder.Append(":");
		stringBuilder.Append(playerName);
		stringBuilder.Append(":");
		stringBuilder.Append((int)teamType);
		stringBuilder.Append(":");
		stringBuilder.Append(value);
		m_indexCount++;
		string t = stringBuilder.ToString();
		int t2 = LuaShitManager.L_ChatStore.DoFunc<int>("getCurrentWorldChannelId");
		int num = 5;
		num = ((teamType == EMultiTeamType.MultiBattle) ? 5 : 6);
		LuaShitManager.L_ChatStore.DoAction("req_multiChatInfo", t2, 2, num, t, TDWordsTable.GetValue("residual_code_multiteamaction_02"));
	}

	public void ReqEnterTeam(int teamId, MultiTeamApplySrc src = MultiTeamApplySrc.None)
	{
		CSTeamApplyEnter cSTeamApplyEnter = ProtoFactory.Get<CSTeamApplyEnter>();
		cSTeamApplyEnter.teamId = (uint)teamId;
		cSTeamApplyEnter.src = (uint)src;
		NetManager.SendMessage(CSProtoIDType.CSProtoApplyEnterTeam, cSTeamApplyEnter, null, isMask: false);
	}

	public void ReqApproveEnterTeam(ulong PlayerId)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)PlayerId;
		NetManager.SendMessage(CSProtoIDType.CSProtoApproveEnterTeam, cSUint, null, isMask: false);
	}

	public void ReqTeamNumberReady()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMatchedReady, null, null, isMask: false);
	}

	public void ReqTeamSettingLimit(int src, int level)
	{
	}

	public void ReqChangeNumberReady(bool ready)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (ready ? 1u : 0u);
		NetManager.SendMessage(CSProtoIDType.CSProtoReplyMatchedReady, cSUint, null, isMask: false);
	}

	public void ReqMultipleTeamSetting(long teamId, uint levelLimit, OnNetMsgCallback callback = null)
	{
		TeamV2UpdateTeamLimitReq teamV2UpdateTeamLimitReq = ProtoFactory.Get<TeamV2UpdateTeamLimitReq>();
		TeamV2Limit teamV2Limit = ProtoFactory.Get<TeamV2Limit>();
		teamV2Limit.SetLevel(levelLimit);
		teamV2UpdateTeamLimitReq.SetTeamId(teamId);
		teamV2UpdateTeamLimitReq.teamLimit = teamV2Limit;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2UpdateLimit, teamV2UpdateTeamLimitReq, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke(errorCode, msgData);
				AzurWorld.MultiTeamMgr.SetLocalMultipleTeamSetting((int)levelLimit);
			}
		});
	}
}
