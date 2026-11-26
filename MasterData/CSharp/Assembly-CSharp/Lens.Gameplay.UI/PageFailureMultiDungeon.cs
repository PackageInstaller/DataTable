using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureMultiDungeon")]
public class PageFailureMultiDungeon : PageFailureSettlement
{
	private bool m_isWaitingRestart;

	protected override int m_configId => 50001;

	protected override bool m_showExitBtn => true;

	protected override bool m_showRestartBtn => IsLeader();

	protected override bool m_showReportBtn => IsReportPlayerVisible();

	private bool IsLeader()
	{
		EDungeonEntrustChallengeType curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
		bool num = curChallengeType == EDungeonEntrustChallengeType.MultiMaterial || curChallengeType == EDungeonEntrustChallengeType.MultiWeeklyBoss;
		bool flag = curChallengeType == EDungeonEntrustChallengeType.SingleMaterial || curChallengeType == EDungeonEntrustChallengeType.SingleWeeklyBoss;
		if (num)
		{
			if (StoreManager.GetStore<TeamMatchStore>().Beh.IsCreateSTeamed())
			{
				return StoreManager.GetStore<TeamMatchStore>().Beh.MyIsLeader();
			}
			return false;
		}
		if (flag)
		{
			return true;
		}
		if (curChallengeType == EDungeonEntrustChallengeType.MultiCrisiscrusade)
		{
			if (AzurWorld.MultipleDungeonMgr.GetTeamMemberCount() <= 1)
			{
				return true;
			}
			TeamMatchDataBeh beh = StoreManager.GetStore<TeamMatchStore>().Beh;
			if (beh.IsCreateSTeamed())
			{
				return beh.MyIsLeader();
			}
			return false;
		}
		MultTeamNumData selfTeamData = MultiTeamManager.GetSelfTeamData();
		if (selfTeamData != null && selfTeamData.IsLeader)
		{
			return true;
		}
		if (StoreManager.GetStore<MultiTeamStore>().GetLastKnownTeamLeaderPlayerId() != (int)AzurWorld.playerMgr.myPlayerId)
		{
			return AzurWorld.MultipleDungeonMgr.GetTeamMemberCount() == 1;
		}
		return true;
	}

	private bool IsReportPlayerVisible()
	{
		ReportStore store = ReportStore.GetStore();
		if (StoreManager.GetStore<TeamMatchStore>().Beh.IsCreateSTeamed())
		{
			return store.IsMultiBattleReportEnabled(GetSettlementTeamMembers());
		}
		return store.IsMultiBattleReportEnabled();
	}

	private List<SettlementTeamMember> GetSettlementTeamMembers()
	{
		return StoreManager.GetStore<TeamMatchStore>().GetCachedMemberLists();
	}

	protected override void InitPage()
	{
		m_isWaitingRestart = false;
		base.InitPage();
		EventAdapter<EMultiTeamEvents>.instance.RegisterEvent(EMultiTeamEvents.MultiTeamCampaignQuit, OnMultiTeamCampaignQuit);
	}

	public override void OnClose()
	{
		EventAdapter<EMultiTeamEvents>.instance.UnregisterEvent(EMultiTeamEvents.MultiTeamCampaignQuit, OnMultiTeamCampaignQuit);
		base.OnClose();
	}

	protected override void OnClickExit()
	{
		if (!m_isWaitingRestart)
		{
			if (StoreManager.GetStore<TeamMatchStore>().Beh.IsCreateSTeamed())
			{
				StoreManager.GetStore<TeamMatchStore>().req_MultipleTeamSettlementOption(bStay: false);
			}
			bool flag = AzurWorld.MultipleDungeonMgr.GetTeamMemberCount() == 1;
			AzurWorld.MultipleDungeonMgr.QuitDungeon(flag);
			if (flag)
			{
				SetCloseUI();
			}
		}
	}

	protected override void OnClickRestart()
	{
		if (!m_isWaitingRestart)
		{
			if (IsSurpriseCampaignExpired())
			{
				NetManager.ShowErrorCodeFlyMsg(10250);
				return;
			}
			m_isWaitingRestart = true;
			NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignRestart, null, OnRestartRespond);
		}
	}

	private void OnRestartRespond(int errorCode, object data)
	{
		m_isWaitingRestart = false;
		if (errorCode == 0)
		{
			SetCloseUI();
			UIManager.Close(name);
		}
	}

	private bool IsSurpriseCampaignExpired()
	{
		int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
		if (dungeonID <= 0)
		{
			return false;
		}
		uint entrustData = MultiTeamManager.GetEntrustData(dungeonID);
		if (entrustData == 0)
		{
			return false;
		}
		return (double)entrustData <= TimeUtility.NowServer;
	}

	protected override void LogBattleFailureClick(int commonJumpId)
	{
		int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
		JsonData jsonData = new JsonData();
		jsonData.set_Item("failure_type", (JsonData)m_configId);
		jsonData.set_Item("common_jump_id", (JsonData)commonJumpId);
		jsonData.set_Item("dungeonid", (JsonData)dungeonID);
		GameUtil.LogEvent("battle_failure_click", jsonData);
	}

	protected override void OnClickReportPlayer()
	{
		ReportStore store = ReportStore.GetStore();
		if (StoreManager.GetStore<TeamMatchStore>().Beh.IsCreateSTeamed())
		{
			store.TryOpenMultiBattleReportBox(GetSettlementTeamMembers());
		}
		else
		{
			store.TryOpenMultiBattleReportBox();
		}
	}

	private void OnMultiTeamCampaignQuit(EMultiTeamEvents eventType, VarList args)
	{
		UIManager.Close(name);
	}
}
