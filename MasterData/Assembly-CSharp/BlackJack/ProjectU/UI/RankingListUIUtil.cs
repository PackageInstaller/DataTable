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
	public static string RankingListType2Str(RankingListType _1, int _1 = 0)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		if (configDataRankingListInfo != null)
		{
			string text = ConfigDataUtils._0024kGb(configDataRankingListInfo.LeadboardStrKey);
			if (_1 == RankingListType.RankingListType_OldRegionLevel)
			{
				int num = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Single)?.LevelList.IndexOf(_1) ?? (-1);
				text = string.Format(text, UIUtility.GetChineseNumbers(num + 1));
			}
			return text;
		}
		return "unkowntype";
	}

	public static string RankingListType2CharImageTxt(RankingListType _1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		if (configDataRankingListInfo != null)
		{
			return ConfigDataUtils._0024kGb(configDataRankingListInfo.RankCharImageStrKey);
		}
		return ConfigDataUtils._0024KGb(StringTableId.StringTableId_RankCharImage);
	}

	public static string RankingListType2CharNameTxt(RankingListType _1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		if (configDataRankingListInfo != null)
		{
			return ConfigDataUtils._0024kGb(configDataRankingListInfo.RankCharNameStrKey);
		}
		return ConfigDataUtils._0024KGb(StringTableId.StringTableId_RankCharName);
	}

	public static int GetSelfScore(RankingListType _1, int _1 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		return _1 switch
		{
			RankingListType.RankingListType_AllChar => projectUPlayerContext.GamePlayer._0024qhD(), 
			RankingListType.RankingListType_TopFive => projectUPlayerContext.GamePlayer._0024QhD(), 
			RankingListType.RankingListType_TopFifteen => projectUPlayerContext.GamePlayer._0024rhD(), 
			RankingListType.RankingListType_ChampionChar => projectUPlayerContext.GamePlayer._0024shD(), 
			RankingListType.RankingListType_SingleChar => projectUPlayerContext.GamePlayer._0024ahD(_1)?._0024GfC() ?? 0, 
			RankingListType.RankingListType_RiftAchievement => projectUPlayerContext.GamePlayer._0024BRD(), 
			RankingListType.RankingListType_RiftStar => projectUPlayerContext.GamePlayer._0024ARD(), 
			RankingListType.RankingListType_CampsitePlayerLevel => projectUPlayerContext.GamePlayer._0024VgD(), 
			RankingListType.RankingListType_GuildBattlePower => projectUPlayerContext.GamePlayer._0024HSd()?._0024IXc().Fight ?? 0, 
			_ => 0, 
		};
	}

	public static void ModifyMyRank(RankingListInfo _1)
	{
		ProjectUPlayerContext ctx = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (ctx == null || _1 == null || ctx.GamePlayer == null)
		{
			return;
		}
		if (_1.RankingListType != RankingListType.RankingListType_GuildBattlePower)
		{
			RankingListPlayerInfo rankingListPlayerInfo = _1.PlayerList.Find((RankingListPlayerInfo rankingListPlayerInfo2) => rankingListPlayerInfo2.UserSummary != null && ctx != null && ctx.GamePlayer != null && rankingListPlayerInfo2.UserSummary.UserId == ctx.GamePlayer._0024PeD());
			if (rankingListPlayerInfo != null)
			{
				_1.CurrRank = _1.PlayerList.IndexOf(rankingListPlayerInfo) + 1;
			}
			return;
		}
		IGuild guild = ctx.GamePlayer._0024HSd();
		if (guild != null)
		{
			GuildSimpleInfo guildSimpleInfo = _1.GuildList.Find((GuildSimpleInfo guildSimpleInfo2) => guildSimpleInfo2.GuildId == guild._0024aWc());
			if (guildSimpleInfo != null)
			{
				_1.CurrRank = _1.GuildList.IndexOf(guildSimpleInfo) + 1;
			}
		}
	}

	public static RankingListInfo GetRankingInfo(RankingListType _1, int _1 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		string text = RankingListHelper._0024vkb(_1, _1);
		return projectUPlayerContext.GamePlayer._0024BUd(text);
	}

	public static RankingListPlayerInfo GetPlayerInfo(RankingListType _1, int _1, int _1 = 0)
	{
		RankingListInfo rankingInfo = GetRankingInfo(_1, _1);
		if (rankingInfo == null || rankingInfo.PlayerList == null || _1 >= rankingInfo.PlayerList.Count || _1 < 0)
		{
			return null;
		}
		return rankingInfo.PlayerList.get_Item(_1);
	}

	public static RankingListPlayerInfo GetPlayerInfo(RankingListInfo _1, int _1)
	{
		if (_1 == null || _1.PlayerList == null || _1 >= _1.PlayerList.Count || _1 < 0)
		{
			return null;
		}
		return _1.PlayerList.get_Item(_1);
	}

	public static GuildSimpleInfo GetGuildInfo(RankingListInfo _1, int _1)
	{
		if (_1 == null || _1.GuildList == null || _1 >= _1.GuildList.Count || _1 < 0)
		{
			return null;
		}
		return _1.GuildList.get_Item(_1);
	}

	public static UserSummary GetPlayerSummaryInfo(RankingListType _1, int _1, int _1 = 0)
	{
		RankingListInfo rankingInfo = GetRankingInfo(_1, _1);
		if (rankingInfo == null || _1 < 0)
		{
			return null;
		}
		if (_1 == RankingListType.RankingListType_GuildBattlePower)
		{
			if (rankingInfo.GuildList == null || rankingInfo.GuildList.Count <= _1)
			{
				return null;
			}
			return rankingInfo.GuildList.get_Item(_1).Chairman;
		}
		if (rankingInfo.PlayerList == null || rankingInfo.PlayerList.Count <= _1)
		{
			return null;
		}
		return rankingInfo.PlayerList.get_Item(_1).UserSummary;
	}

	public static int GetRankingListCount(RankingListInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		if (_1.RankingListType == RankingListType.RankingListType_GuildBattlePower)
		{
			if (_1.GuildList == null)
			{
				return 0;
			}
			return _1.GuildList.Count;
		}
		if (_1.PlayerList == null)
		{
			return 0;
		}
		return _1.PlayerList.Count;
	}

	public static UserSummary GetBottomSummaryInfo(RankingListType _1)
	{
		if (_1 == RankingListType.RankingListType_GuildBattlePower)
		{
			return GuildUIUtil.GetChairmanSummaryInfo();
		}
		return null;
	}

	public static string GetBottomName(RankingListType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return string.Empty;
		}
		if (_1 == RankingListType.RankingListType_GuildBattlePower)
		{
			IGuild guild = projectUPlayerContext.GamePlayer._0024HSd();
			if (guild == null)
			{
				return projectUPlayerContext.GamePlayer._0024UdD();
			}
			return guild._0024AWc();
		}
		return projectUPlayerContext.GamePlayer._0024UdD();
	}

	public static void SetBottomNameplate(RankingListType _1, RectTransform _1)
	{
		if (_1 == RankingListType.RankingListType_GuildBattlePower)
		{
			GameObjectUtility.DestroyChildren(_1.gameObject);
		}
		else
		{
			UIUtility.SetPlayerNameplate(_1, GameStaticVar.gamePlayer._0024OSD().EquipTitleId);
		}
	}

	public static bool HaveRank(RankingListInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.RankingListType == RankingListType.RankingListType_GuildBattlePower)
		{
			return _1.GuildList.Count > 0;
		}
		return _1.PlayerList.Count > 0;
	}

	public static bool IsMeInRank(RankingListInfo _1)
	{
		if (_1 != null)
		{
			return _1.CurrRank != int.MaxValue;
		}
		return false;
	}

	public static bool IsMeFirstInRank(RankingListInfo _1)
	{
		if (_1 != null && _1.CurrRank != int.MaxValue)
		{
			return _1.LastRank == int.MaxValue;
		}
		return false;
	}
}
