using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MultiTeamParser : IServerParser
{
	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public void OnSocket_9535(int errorCode, ReplyMatchedReady rsp)
	{
		m_MultiTeamStore.RspChangeReady((int)rsp.playerId, rsp.ready);
	}

	public void OnSocket_9520(int errorCode, CSSyncMatchTeamData rsp)
	{
		if (rsp != null)
		{
			try
			{
				AzurWorld.MultiTeamMgr.SyncUpdateTeam(rsp);
			}
			catch (Exception ex)
			{
				Debug.LogError("队伍信息变更通知异常：" + ex.Message);
			}
		}
	}

	public void OnSocket_9561(int ret, S2CTeamMemOnlineNtf ntf)
	{
		if (ntf != null)
		{
			EMultiTeamType teamType = AzurWorld.MultiTeamMgr.GetTeamType();
			if (AzurWorld.MultiTeamMgr.TryGetMultiDataByPlayerId(teamType, ntf.playerId, out var data))
			{
				data.SetOnLine(ntf.status == CMemOnlineStatus.CmosOnline);
				EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiOnlineChange);
			}
		}
	}

	public void OnSocket_9543(int errorCode, LeaveTeamSync rsp)
	{
		if (rsp != null)
		{
			AzurWorld.MultiTeamMgr.SyncExitTeam(rsp.playerId, rsp.newCaptain);
		}
	}

	public void OnSocket_9549(int errorcode, object msgdata)
	{
		AzurWorld.MultiTeamMgr.SyncDimMissTeam();
	}

	public void OnSocket_9531(int errorcode, object msgdata)
	{
		AzurWorld.MultiTeamMgr.SyncTeamNumberReady();
	}

	public void OnSocket_9521(int errorCode, CSSyncInviteData rsp)
	{
		AzurWorld.MultiTeamMgr.SyncTeamInvite(errorCode, rsp);
	}

	public void OnSocket_9532(int errorCode, CSRejectInviteJoin rsp)
	{
		m_MultiTeamStore.SyncStartReady(1, rsp.pid == 0);
		if (UIManager.IsPageShowed("pageKiboDuelInviteWaiting"))
		{
			StoreManager.GetStore<KiboArenaStore>().SyncKiboArenaRejectInvite_9532(errorCode, rsp);
		}
		else if (errorCode == 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_multiplayer_refuse"));
		}
	}

	public void OnSocket_9558(int errorCode, object msgData)
	{
		WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("residual_code_cellentrustplayerinfo_01"));
	}

	public void OnSocket_9538(int errorCode, CSUint32 rsp)
	{
		m_MultiTeamStore.ChangeLeader((int)rsp.u32);
	}

	public void RspTeamPlayerUIState(int player, int stateUI)
	{
		MultTeamNumData teamDataInPlayerId = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(player);
		if (teamDataInPlayerId != null && teamDataInPlayerId.PlayerState != (EMultiTeamPlayerState)stateUI)
		{
			teamDataInPlayerId.ChangePlayerState((EMultiTeamPlayerState)stateUI);
			VarList varList = VarList.Get();
			varList.AddInt(player);
			EventAdapter<EMultiTeamEvents>.instance?.Dispatch(EMultiTeamEvents.MultiTeamUIStateChange, varList);
		}
	}

	public void OnSocket_9545(int errorCode, MatchTeamMemberData rsp)
	{
		RspTeamPlayerUIState((int)rsp.pid, (int)rsp.uiStatus);
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)rsp.pid, out var data))
		{
			data.ChangeMainHeroId((int)rsp.controlHero);
			data.Heroes.Clear();
			data.SetHeroList(rsp.heros, rsp.clothes, rsp.wardrobe);
			data.ChangeLevel((int)rsp.lv);
			data.ChangePlayerName(rsp.name);
			data.ChangeNetState(m_MultiTeamStore.ResolveDisplayPing(rsp.pid, rsp.ping));
			data.ChangePlayerState((EMultiTeamPlayerState)rsp.uiStatus);
			if (data.TryGetHeroById((int)rsp.controlHero, out var data2))
			{
				data2.ChangeHp((int)rsp.attr.hp);
				data2.ChangeEnergy((int)rsp.attr.sp);
				data2.ChangeMaxHp((int)rsp.attr.maxHp);
				data2.ChangeMaxEnergy((int)rsp.attr.maxSp);
			}
		}
		MultTeamNumData teamDataInPlayerId = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(rsp.pid);
		if (teamDataInPlayerId != null)
		{
			teamDataInPlayerId.ChangeMainHeroId((int)rsp.controlHero);
			teamDataInPlayerId.Heroes.Clear();
			teamDataInPlayerId.SetHeroList(rsp.heros, rsp.clothes, rsp.wardrobe);
			teamDataInPlayerId.ChangeLevel((int)rsp.lv);
			teamDataInPlayerId.ChangePlayerName(rsp.name);
			teamDataInPlayerId.ChangeNetState(m_MultiTeamStore.ResolveDisplayPing(rsp.pid, rsp.ping));
			teamDataInPlayerId.ChangePlayerState((EMultiTeamPlayerState)rsp.uiStatus);
			if (teamDataInPlayerId.TryGetHeroById((int)rsp.controlHero, out var data3))
			{
				data3.ChangeHp((int)rsp.attr.hp);
				data3.ChangeEnergy((int)rsp.attr.sp);
				data3.ChangeMaxHp((int)rsp.attr.maxHp);
				data3.ChangeMaxEnergy((int)rsp.attr.maxSp);
			}
			if (rsp.petGroup != null)
			{
				AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>()?.UpdateSinglePetDuel(rsp.pid, (int)rsp.petGroup.heroId, rsp.petGroup.petInfos, rsp.petGroup.skills);
			}
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
		}
	}

	public void OnSocket_9544(int errorCode, CSUint32 rsp)
	{
		AzurWorld.MultiTeamMgr.SyncKickOutPlayer(errorCode, rsp);
	}

	public void OnSocket_9550(int errorCode, TeamAttrSync rsp)
	{
		if (rsp?.attrs == null)
		{
			return;
		}
		foreach (TeamMemberAttr attr in rsp.attrs)
		{
			if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)attr.playerId, out var data) && data.Heroes.TryGetValue(data.MainHeroPos, out var value) && ((uint)value.HeroHp != attr.hp || (uint)value.HeroEnergy != attr.sp || (uint)value.HeroMaxHp != attr.maxHp || (uint)value.HeroMaxEnergy != attr.maxSp))
			{
				value.ChangeHp(attr.hp);
				value.ChangeEnergy(attr.sp);
				value.ChangeMaxHp(attr.maxHp);
				value.ChangeMaxEnergy(attr.maxSp);
				EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamAttrChange);
			}
		}
	}

	public void OnSocket_9592(int errorCode, SCPlayerLikeList rsp)
	{
		if (rsp != null)
		{
			m_MultiTeamStore.SyncTeamLike((int)rsp.playerId, rsp.likePlayerIds, rsp.mapType);
		}
	}

	public void OnSocket_9512(int errorCode, SCMultiCampaignInfoSync rsp)
	{
		if (rsp == null || rsp.camps == null)
		{
			return;
		}
		foreach (MultiCampaignInfo camp in rsp.camps)
		{
			m_MultiTeamStore.m_MultiLimitEntrust.Add((int)camp.dungeonId, (int)camp.status, camp.startTime, camp.endTime, (int)camp.star, (int)camp.score, (int)camp.dungeonSceneId, camp.enableEndTime);
		}
	}

	public void OnSocket_9598(int errorCode, MultiCampaignDelayKickOut rsp)
	{
		if (rsp != null)
		{
			m_MultiTeamStore.KickOutPlayerInDungeon(rsp.ts, rsp.delay);
		}
	}

	public void OnSocket_9555(int errorCode, MultiCampaignInfo rsp)
	{
		if (rsp != null && AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg())
		{
			m_MultiTeamStore.m_MultiLimitEntrust.OpenSurpriseUI((int)rsp.dungeonId, rsp.enableEndTime);
		}
	}

	public void OnSocket_9593(int errorCode, SCTeamPlayerSettlementInfo rsp)
	{
		if (rsp != null)
		{
			AzurWorld.MultiTeamMgr.SyncSettlementData(rsp);
		}
	}

	public void OnSocket_9554(int errorCode, ApplyEnterTeamNtf rsp)
	{
		if (rsp != null)
		{
			AzurWorld.MultiTeamMgr.NtfEnterTeam(errorCode, rsp);
		}
	}

	public void OnSocket_9553(int errorCode, MatchStatusSync rsp)
	{
		if (rsp != null)
		{
			if (m_MultiTeamStore.GetSelfTeamData(out var data))
			{
				data.ChangeMatchTime(rsp.ts);
			}
			m_MultiTeamStore.SetPlayMatchTime((ulong)rsp.tsMs);
			m_MultiTeamStore.SyncStartMatch(rsp.status == 1, rsp.reason);
		}
	}

	public void OnSocket_9546(int errorCode, ChangeDungeonSync rsp)
	{
		if (rsp != null)
		{
			m_MultiTeamStore.SyncChangeLevelId((int)rsp.dungeonId, rsp.ask);
			StoreManager.GetStore<KiboArenaStore>().SyncMapChangeReq_9546(errorCode, rsp);
		}
	}

	public void OnSocket_9547(int errorCode, CSUint32 rsp)
	{
	}

	public void OnSocket_9548(int errorCode, ReplyChangeDungeonSync rsp)
	{
		if (rsp != null)
		{
			m_MultiTeamStore.RspAcceptLevelChange((int)rsp.playerId, rsp.accept);
			StoreManager.GetStore<KiboArenaStore>().SyncMapChangeReply_9548(errorCode, rsp);
		}
	}

	public void OnSocket_9557(int errorCode, S2CTeamUrgeSync rsp)
	{
		if (rsp != null)
		{
			m_MultiTeamStore.RspTeamUrge(rsp.playerId, rsp.urgeEndCd);
		}
	}

	public void OnSocket_9560(int errorCode, S2CTeamLoadingNtf rsp)
	{
		if (rsp != null)
		{
			m_MultiTeamStore.SyncTeamLoadingInfo(rsp.sceneType, rsp.teamId);
		}
	}

	public void OnSocket_9599(int errorCode, SCMultiCampaignStartFailed rsp)
	{
		if (rsp != null && rsp.req != null)
		{
			m_MultiTeamStore.SyncCreateTeamFailed(rsp.req);
		}
	}

	public void OnSocket_9566(int errorCode, CampaignPingSync rsp)
	{
		if (rsp != null)
		{
			AzurWorld.playerMgr?.SyncCampaignPing(rsp);
		}
	}

	public void Dispose()
	{
	}
}
