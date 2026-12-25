using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class RankingListUIUtil
{
	public static string RankingListType2Str(RankingListType p1, int p2 = 0)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p1);
		if (configDataRankingListInfo != null)
		{
			string text = ConfigDataUtils._0024Shb(configDataRankingListInfo.LeadboardStrKey);
			if (p1 == RankingListType.RankingListType_OldRegionLevel)
			{
				int num = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Single)?.LevelList.IndexOf(p2) ?? (-1);
				text = string.Format(text, UIUtility.GetChineseNumbers(num + 1));
			}
			return text;
		}
		return "unkowntype";
	}

	public static string RankingListType2CharImageTxt(RankingListType p1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p1);
		if (configDataRankingListInfo != null)
		{
			return ConfigDataUtils._0024Shb(configDataRankingListInfo.RankCharImageStrKey);
		}
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_RankCharImage);
	}

	public static string RankingListType2CharNameTxt(RankingListType p1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p1);
		if (configDataRankingListInfo != null)
		{
			return ConfigDataUtils._0024Shb(configDataRankingListInfo.RankCharNameStrKey);
		}
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_RankCharName);
	}

	public static int GetSelfScore(RankingListType p1, int p2 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		return p1 switch
		{
			RankingListType.RankingListType_AllChar => projectUPlayerContext.GamePlayer._0024iND(), 
			RankingListType.RankingListType_TopFive => projectUPlayerContext.GamePlayer._0024IND(), 
			RankingListType.RankingListType_TopFifteen => projectUPlayerContext.GamePlayer._0024jND(), 
			RankingListType.RankingListType_ChampionChar => projectUPlayerContext.GamePlayer._0024kND(), 
			RankingListType.RankingListType_SingleChar => projectUPlayerContext.GamePlayer._0024snD(p2)?._0024AKC() ?? 0, 
			RankingListType.RankingListType_RiftAchievement => projectUPlayerContext.GamePlayer._0024vXD(), 
			RankingListType.RankingListType_RiftStar => projectUPlayerContext.GamePlayer._0024uXD(), 
			RankingListType.RankingListType_CampsitePlayerLevel => projectUPlayerContext.GamePlayer._0024wmD(), 
			RankingListType.RankingListType_GuildBattlePower => projectUPlayerContext.GamePlayer._0024oyd()?._0024ZCC().Fight ?? 0, 
			_ => 0, 
		};
	}

	public static void ModifyMyRank(RankingListInfo p1)
	{
		ProjectUPlayerContext ctx = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (ctx == null || p1 == null || ctx.GamePlayer == null)
		{
			return;
		}
		if (p1.RankingListType != RankingListType.RankingListType_GuildBattlePower)
		{
			RankingListPlayerInfo rankingListPlayerInfo = p1.PlayerList.Find((RankingListPlayerInfo rankingListPlayerInfo2) => rankingListPlayerInfo2.UserSummary != null && ctx != null && ctx.GamePlayer != null && rankingListPlayerInfo2.UserSummary.UserId == ctx.GamePlayer._0024qkD());
			if (rankingListPlayerInfo != null)
			{
				p1.CurrRank = p1.PlayerList.IndexOf(rankingListPlayerInfo) + 1;
			}
			return;
		}
		IGuild guild = ctx.GamePlayer._0024oyd();
		if (guild != null)
		{
			GuildSimpleInfo guildSimpleInfo = p1.GuildList.Find((GuildSimpleInfo guildSimpleInfo2) => guildSimpleInfo2.GuildId == guild._0024rBC());
			if (guildSimpleInfo != null)
			{
				p1.CurrRank = p1.GuildList.IndexOf(guildSimpleInfo) + 1;
			}
		}
	}

	public static RankingListInfo GetRankingInfo(RankingListType p1, int p2 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		string p3 = RankingListHelper._0024Elb(p1, p2);
		return projectUPlayerContext.GamePlayer._0024NaD(p3);
	}

	public static RankingListPlayerInfo GetPlayerInfo(RankingListType p1, int p2, int p3 = 0)
	{
		RankingListInfo rankingInfo = GetRankingInfo(p1, p3);
		if (rankingInfo == null || rankingInfo.PlayerList == null || p2 >= rankingInfo.PlayerList.Count || p2 < 0)
		{
			return null;
		}
		return rankingInfo.PlayerList.get_Item(p2);
	}

	public static RankingListPlayerInfo GetPlayerInfo(RankingListInfo p1, int p2)
	{
		if (p1 == null || p1.PlayerList == null || p2 >= p1.PlayerList.Count || p2 < 0)
		{
			return null;
		}
		return p1.PlayerList.get_Item(p2);
	}

	public static GuildSimpleInfo GetGuildInfo(RankingListInfo p1, int p2)
	{
		if (p1 == null || p1.GuildList == null || p2 >= p1.GuildList.Count || p2 < 0)
		{
			return null;
		}
		return p1.GuildList.get_Item(p2);
	}

	public static UserSummary GetPlayerSummaryInfo(RankingListType p1, int p2, int p3 = 0)
	{
		RankingListInfo rankingInfo = GetRankingInfo(p1, p3);
		if (rankingInfo == null || p2 < 0)
		{
			return null;
		}
		if (p1 == RankingListType.RankingListType_GuildBattlePower)
		{
			if (rankingInfo.GuildList == null || rankingInfo.GuildList.Count <= p2)
			{
				return null;
			}
			return rankingInfo.GuildList.get_Item(p2).Chairman;
		}
		if (rankingInfo.PlayerList == null || rankingInfo.PlayerList.Count <= p2)
		{
			return null;
		}
		return rankingInfo.PlayerList.get_Item(p2).UserSummary;
	}

	public static int GetRankingListCount(RankingListInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		if (p1.RankingListType == RankingListType.RankingListType_GuildBattlePower)
		{
			if (p1.GuildList == null)
			{
				return 0;
			}
			return p1.GuildList.Count;
		}
		if (p1.PlayerList == null)
		{
			return 0;
		}
		return p1.PlayerList.Count;
	}

	public static UserSummary GetBottomSummaryInfo(RankingListType p1)
	{
		if (p1 == RankingListType.RankingListType_GuildBattlePower)
		{
			return GuildUIUtil.GetChairmanSummaryInfo();
		}
		return null;
	}

	public static string GetBottomName(RankingListType p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return string.Empty;
		}
		if (p1 == RankingListType.RankingListType_GuildBattlePower)
		{
			IGuild guild = projectUPlayerContext.GamePlayer._0024oyd();
			if (guild == null)
			{
				return projectUPlayerContext.GamePlayer._0024vjD();
			}
			return guild._0024RBC();
		}
		return projectUPlayerContext.GamePlayer._0024vjD();
	}

	public static void SetBottomNameplate(RankingListType p1, RectTransform p2)
	{
		if (p1 == RankingListType.RankingListType_GuildBattlePower)
		{
			GameObjectUtility.DestroyChildren(p2.gameObject);
		}
		else
		{
			UIUtility.SetPlayerNameplate(p2, GameStaticVar.gamePlayer._0024izD().EquipTitleId);
		}
	}

	public static bool HaveRank(RankingListInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.RankingListType == RankingListType.RankingListType_GuildBattlePower)
		{
			return p1.GuildList.Count > 0;
		}
		return p1.PlayerList.Count > 0;
	}

	public static bool IsMeInRank(RankingListInfo p1)
	{
		if (p1 != null)
		{
			return p1.CurrRank != int.MaxValue;
		}
		return false;
	}

	public static bool IsMeFirstInRank(RankingListInfo p1)
	{
		if (p1 != null && p1.CurrRank != int.MaxValue)
		{
			return p1.LastRank == int.MaxValue;
		}
		return false;
	}
}
