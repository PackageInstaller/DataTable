using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class GuildUIUtil
{
	public enum MemberListSortType
	{
		Normal,
		Battle,
		ActivePoint,
		Expedit,
		None
	}

	private static List<GuildMemberInfo> guildMemberList = new List<GuildMemberInfo>();

	public static GuildTitle GetTitleByUserId(string p1)
	{
		return GetGuildMemeberInfoByUserId(p1)?.Title ?? GuildTitle.Oridinary;
	}

	public static string GetTitleName(GuildTitle p1)
	{
		return p1 switch
		{
			GuildTitle.Chairman => ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildTitleChairman), 
			GuildTitle.ViceChairman => ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildTitleViceChairman), 
			GuildTitle.Elite => ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildTitleElite), 
			GuildTitle.Oridinary => ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildTitleOrdinary), 
			_ => ConfigDataUtils._0024thb(StringTableId.StringTableId_WhoIsIt), 
		};
	}

	public static GuildMemberInfo GetGuildMemeberInfoByUserId(string p1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
		if (guild == null)
		{
			return null;
		}
		foreach (GuildMemberInfo item in guild._0024WcC())
		{
			if (item != null && item.UserId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public static bool IsMeChairOrVice()
	{
		GuildTitle guildTitle = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? GetTitleByUserId(projectUPlayerContext.GamePlayer._0024qkD()) : GuildTitle.Oridinary);
		if (guildTitle != GuildTitle.Chairman)
		{
			return guildTitle == GuildTitle.ViceChairman;
		}
		return true;
	}

	public static UserSummary GetChairmanSummaryInfo()
	{
		return (((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?._0024YcC())?.Summary;
	}

	public static GuildMemberInfo GetMyGuildMemberInfo()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024oyd()._0024ACC(projectUPlayerContext.GamePlayer._0024qkD());
	}

	public static string GetDemiseTargetId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return string.Empty;
		}
		IGuild guild = projectUPlayerContext.GamePlayer._0024oyd();
		if (!guild._0024tBC())
		{
			return string.Empty;
		}
		return guild._0024SBC();
	}

	public static bool GetIsInDemise()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024oyd()._0024tBC();
	}

	public static int GetAssistActorid(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null || configDataDelegateMissionInfo.AssistCondList == null)
		{
			return 0;
		}
		foreach (DelegateAcceptCondInfo assistCond in configDataDelegateMissionInfo.AssistCondList)
		{
			if (assistCond.Type == DelegateCondType.DelegateCondType_ParticularCharacter)
			{
				return assistCond.P1;
			}
		}
		return 0;
	}

	public static bool TryGetAssistActorId(int p1, out int p2, out int p3)
	{
		p2 = GetAssistActorid(p1);
		p3 = -33;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (p2 > 0)
		{
			return projectUPlayerContext.GamePlayer._0024WzD(p1, p2, out p3);
		}
		p3 = 6109;
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024SnD())
		{
			if (projectUPlayerContext.GamePlayer._0024WzD(p1, item._0024IJC(), out p3))
			{
				p2 = item._0024IJC();
				return true;
			}
		}
		return false;
	}

	public static string GetTaskTimeCountdown(DateTime p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return string.Empty;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		if (currServerTime > p1)
		{
			return string.Empty;
		}
		return UIUtility.TimeSpanToString(p1 - currServerTime);
	}

	public static string GetCircleHeadPath(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return "";
		}
		return configDataCharacterInfo.GetCharacterShowInfo().CircleHead;
	}

	public static int NameCharacterLimit()
	{
		return UIUtility.GetInputFieldCharacterLimit(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildNameMaxLength));
	}

	public static int AnnounceCharacterLimit()
	{
		return UIUtility.GetInputFieldCharacterLimit(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildAnnounceMaxLength));
	}

	public static void SetCanvasGroupState(CanvasGroup p1, bool p2, bool p3 = true)
	{
		p1.alpha = (p2 ? 1 : 0);
		p1.blocksRaycasts = p2 & p3;
	}

	public static string GetGuildMemberStr(int p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMemeberMax);
		if (p1 < configDataConfigableConstInt)
		{
			return $"{p1.ToString()}/{configDataConfigableConstInt.ToString()}";
		}
		return UIUtility.AddColorTag(p1.ToString(), Color.red) + "/" + configDataConfigableConstInt;
	}

	public static List<GuildMemberInfo> GetSortGuildMemberList(MemberListSortType p1, bool p2 = false)
	{
		IEnumerable<GuildMemberInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024oyd() != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?._0024WcC();
		if (enumerable == null)
		{
			return null;
		}
		List<GuildMemberInfo> list = (p2 ? new List<GuildMemberInfo>(enumerable) : guildMemberList);
		if (list == null)
		{
			list = new List<GuildMemberInfo>(enumerable);
		}
		else
		{
			list.Clear();
			list.AddRange(enumerable);
		}
		Comparison<GuildMemberInfo> comparison = null;
		switch (p1)
		{
		case MemberListSortType.Normal:
			comparison = SortGuildListNormal;
			break;
		case MemberListSortType.Battle:
			comparison = SortGuildListBattle;
			break;
		case MemberListSortType.ActivePoint:
			comparison = SortGuildListActivePoint;
			break;
		case MemberListSortType.Expedit:
			comparison = SortGuildListExpidt;
			break;
		}
		if (comparison != null)
		{
			list.Sort(comparison);
		}
		return list;
	}

	private static int SortGuildListNormal(GuildMemberInfo p1, GuildMemberInfo p2)
	{
		if (p1 == null || p2 == null || p1 == p2 || p1.Summary == null || p2.Summary == null)
		{
			return 0;
		}
		int num = ((!p1.Summary.Online) ? 1 : 0);
		int num2 = ((!p2.Summary.Online) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (p1.ActivityPoint != p2.ActivityPoint)
		{
			return p2.ActivityPoint - p1.ActivityPoint;
		}
		if (p1.Title != p2.Title)
		{
			return p2.Title - p1.Title;
		}
		return p2.Summary.AllCharBattlePower - p1.Summary.AllCharBattlePower;
	}

	private static int SortGuildListBattle(GuildMemberInfo p1, GuildMemberInfo p2)
	{
		if (p1 == null || p2 == null || p1 == p2 || p1.Summary == null || p2.Summary == null)
		{
			return 0;
		}
		if (p2.Summary.AllCharBattlePower != p1.Summary.AllCharBattlePower)
		{
			return p2.Summary.AllCharBattlePower - p1.Summary.AllCharBattlePower;
		}
		int num = ((!p1.Summary.Online) ? 1 : 0);
		int num2 = ((!p2.Summary.Online) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (p1.Title != p2.Title)
		{
			return p2.Title - p1.Title;
		}
		return p2.ActivityPoint - p1.ActivityPoint;
	}

	private static int SortGuildListActivePoint(GuildMemberInfo p1, GuildMemberInfo p2)
	{
		if (p1 == null || p2 == null || p1 == p2 || p1.Summary == null || p2.Summary == null)
		{
			return 0;
		}
		if (p1.ActivityPoint != p2.ActivityPoint)
		{
			return p2.ActivityPoint - p1.ActivityPoint;
		}
		int num = ((!p1.Summary.Online) ? 1 : 0);
		int num2 = ((!p2.Summary.Online) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (p1.Title != p2.Title)
		{
			return p2.Title - p1.Title;
		}
		return p2.Summary.AllCharBattlePower - p1.Summary.AllCharBattlePower;
	}

	private static int SortGuildListExpidt(GuildMemberInfo p1, GuildMemberInfo p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || p2 == null || p1 == p2 || p1.Summary == null || p2.Summary == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return 0;
		}
		int num = ((!GuildUIUtilExpedit.HaveFightLatestBoss(p1.UserId)) ? 1 : 0);
		int num2 = ((!GuildUIUtilExpedit.HaveFightLatestBoss(p2.UserId)) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (num == 0)
		{
			if (p1.Summary.Level != p2.Summary.Level)
			{
				return p2.Summary.Level - p1.Summary.Level;
			}
			return GuildUIUtilExpedit.GetFightLatestBossValue(p2.Summary.UserId) - GuildUIUtilExpedit.GetFightLatestBossValue(p1.Summary.UserId);
		}
		int num3 = ((!p1.Summary.Online && !(p1.UserId == projectUPlayerContext.GamePlayer._0024qkD())) ? 1 : 0);
		int num4 = ((!p2.Summary.Online && !(p2.UserId == projectUPlayerContext.GamePlayer._0024qkD())) ? 1 : 0);
		if (num3 != num4)
		{
			return num3 - num4;
		}
		if (p1.Summary.Level != p2.Summary.Level)
		{
			return p2.Summary.Level - p1.Summary.Level;
		}
		return p2.Summary.AllCharBattlePower - p1.Summary.AllCharBattlePower;
	}

	public static int SortRecommondGuildByMember(GuildSummaryInfo p1, GuildSummaryInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			return 0;
		}
		return p2.MemberCount - p1.MemberCount;
	}
}
