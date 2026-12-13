using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class GuildUIRedPoint
{
	private static bool m_haveRegistNtf;

	public static event Action<int> EventOnDynamicRedPointUpdate;

	public static void UpdateRedPoint()
	{
		RegistGuildNewRedPointListener();
		UpdateGuildMission();
		UpdateExpedit();
		UpdateDynamic();
		UpdateApplyListRedMark();
		UpdateGuildStoreRedMark();
		UpdateInvite();
		UpdateGuildBattleRedMark();
	}

	private static bool IsInvalidGuild()
	{
		bool num = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024YSD();
		bool flag = GuildUITask.CanOpenGuildPage(GuildPipelineMask.UpdateLayer, _1: false);
		if (num)
		{
			return !flag;
		}
		return true;
	}

	private static void UpdateInvite()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024YSD();
		if (!GuildUITask.CanOpenGuildPage(GuildPipelineMask.UpdateLayer, _1: false) | flag)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_INVITE, 0);
		}
		else if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_INVITE, (projectUPlayerContext.GamePlayer._0024HtD().Count() > 0) ? 1 : 0);
		}
	}

	private static void UpdateGuildMission()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null || IsInvalidGuild())
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_MISSION, 0);
			return;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024CtD() == DateTime.MinValue;
		List<ILBGuildProcessingMissionBase> list = projectUPlayerContext.GamePlayer._0024HSd()._0024Txc();
		int num = 0;
		int  = 0;
		foreach (ILBGuildProcessingMissionBase item in list)
		{
			num += (projectUPlayerContext.GamePlayer._0024HSd()._0024uxc(projectUPlayerContext.GamePlayer._0024PeD(), item._0024yxc(), flag, out ) ? 1 : 0);
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_MISSION, (num > 0) ? 1 : 0);
	}

	public static void UpdateExpedit()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?._0024vwc();
		ConfigDataGuildExpeditionInfo configDataGuildExpeditionInfo = iLBGuildExpeditionActivityBase?._0024Hwc();
		if (configDataGuildExpeditionInfo == null || IsInvalidGuild())
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_EXPEDIT, 0);
			return;
		}
		int num = 0;
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(iLBGuildExpeditionActivityBase._0024Fwc());
		if (configDataGuildBossGroupInfo == null)
		{
			return;
		}
		foreach (int boss in configDataGuildBossGroupInfo.BossList)
		{
			GuildExpeditBossState expeditBossState = GuildUIUtilExpedit.GetExpeditBossState(boss);
			ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024Ewc(boss);
			bool flag = iLBExpeditionBossBase?._0024Bwc(projectUPlayerContext.GamePlayer._0024PeD()) ?? false;
			if ((expeditBossState == GuildExpeditBossState.rewarding || expeditBossState == GuildExpeditBossState.lastRewarding) & flag)
			{
				num++;
			}
			if (expeditBossState == GuildExpeditBossState.waitFight && iLBExpeditionBossBase != null && !flag)
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_EXPEDIT, (num > 0) ? 1 : 0);
	}

	public static void UpdateDynamic()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		if (guild == null || IsInvalidGuild())
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEWDYNAMIC, 0);
			return;
		}
		IEnumerable<GuildMomentInfo> enumerable = guild._0024dXc();
		int num = 0;
		foreach (GuildMomentInfo item in enumerable)
		{
			if (item == null || string.IsNullOrEmpty(item.UserId) || GuildUIUtil.GetGuildMemeberInfoByUserId(item.UserId) == null || item.MomentType == GuildMomentType.ArenaBattleShared || item.MomentType == GuildMomentType.SystemLog || item.MomentType == GuildMomentType.PeakArenaBattleShared || item.MomentType == GuildMomentType.CommonBattleReportShared || string.Compare(item.UserId, projectUPlayerContext.GamePlayer._0024PeD()) == 0)
			{
				continue;
			}
			if (item.MomentType == GuildMomentType.AssistDelegateMission)
			{
				if (item is MomentOfAssistDelegateMission momentOfAssistDelegateMission && momentOfAssistDelegateMission.AssistMembers.Contains(projectUPlayerContext.GamePlayer._0024PeD()))
				{
					continue;
				}
				int  = 0;
				if (!projectUPlayerContext.GamePlayer._0024ftD(out ) || IsReputationGotMax())
				{
					continue;
				}
			}
			if (item.MomentType == GuildMomentType.CooperateDelegateMission)
			{
				if (!(item is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission))
				{
					continue;
				}
				int _2 = 0;
				if (!GuildUIUtil.TryGetAssistActorId(momentOfCooperateDelegateMission.DelegateMissionId, out var _, out _2))
				{
					continue;
				}
			}
			num++;
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEWDYNAMIC, num);
		if (EventOnDynamicRedPointUpdate != null)
		{
			EventOnDynamicRedPointUpdate(num);
		}
	}

	public static bool HaveApplyListRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null || IsInvalidGuild())
		{
			return false;
		}
		IGuild guild = projectUPlayerContext.GamePlayer._0024HSd();
		GuildMemberInfo guildMemberInfo = guild._0024Jxc(projectUPlayerContext.GamePlayer._0024PeD());
		bool num = guildMemberInfo != null && guildMemberInfo.Title == GuildTitle.Chairman;
		bool flag = guildMemberInfo != null && guildMemberInfo.Title == GuildTitle.ViceChairman;
		if (num | flag)
		{
			if (guild._0024Gxc() != null)
			{
				return guild._0024Gxc().Count() > 0;
			}
			return false;
		}
		return false;
	}

	private static void UpdateApplyListRedMark()
	{
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_APPLY, HaveApplyListRedMark() ? 1 : 0);
	}

	public static bool HaveGuildStoreRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null || IsInvalidGuild())
		{
			return false;
		}
		return StoreUITask.HasNewGood(StoreId.StoreId_OldWorldClassic);
	}

	public static bool IsReputationGotMax()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		return projectUPlayerContext.GamePlayer._0024GDD(CurrencyType.CurrencyType_OldWorldCoin2) <= 0;
	}

	private static void UpdateGuildStoreRedMark()
	{
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_STORE, HaveGuildStoreRedMark() ? 1 : 0);
	}

	private static void UpdateGuildBattleRedMark()
	{
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW_GUILDBATTLE, HaveGuildBattleRedMark() ? 1 : 0);
	}

	private static bool HaveGuildBattleRedMark()
	{
		if (!GuildBattleMainUIUtil.IsGuildBattleValid(_1: false))
		{
			return false;
		}
		if (GuildBattleUtil.CanOpenGradeSettle(_1: false))
		{
			return true;
		}
		if (GuildBattleMainUIUtil.GetLastGuildBattleRedPointOpenUIDayOfYear() == GuildBattleMainUIUtil.GetServerDayOfYear())
		{
			return false;
		}
		if (!GuildBattleMainUIUtil.isAfterMatch())
		{
			return false;
		}
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		int num = guild?._0024VWc() ?? 0;
		for (int i = 0; i < num; i++)
		{
			GuildExpeditionTeamInfo expeditionTeam = guild.GetExpeditionTeam(i);
			if (expeditionTeam == null || !expeditionTeam.ColdState)
			{
				return true;
			}
		}
		return false;
	}

	private static void RegistGuildNewRedPointListener()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && !m_haveRegistNtf)
		{
			m_haveRegistNtf = true;
			projectUPlayerContext.EventOnGuildNewRedPointNtf += OnGuildNewRedPointNtf;
		}
	}

	private static void OnGuildNewRedPointNtf(GuildDataSectionId _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || IsInvalidGuild() || !CampMapTask.IsActive || WorldMapUITask.Instance == null || WorldMapUITask.Instance.State != Task.TaskState.Running)
		{
			return;
		}
		if (projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			GuildNetworkUtil.UpdateGuildInfo(null, delegate
			{
				GuildNewRedPointNtfImp(_1);
			});
		}
		else
		{
			GuildNewRedPointNtfImp(_1);
		}
	}

	private static void GuildNewRedPointNtfImp(GuildDataSectionId _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }) || IsInvalidGuild())
		{
			return;
		}
		GuildNetworkUtil.UpdateGuildInfo(_1, (bool flag) =>
		{
			if (flag)
			{
				UpdateRedPoint();
			}
		});
	}
}
