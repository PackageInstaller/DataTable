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

	public static GuildTitle GetTitleByUserId(string _1)
	{
		return GetGuildMemeberInfoByUserId(_1)?.Title ?? GuildTitle.Oridinary;
	}

	public static string GetTitleName(GuildTitle _1)
	{
		return _1 switch
		{
			GuildTitle.Chairman => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildTitleChairman), 
			GuildTitle.ViceChairman => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildTitleViceChairman), 
			GuildTitle.Elite => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildTitleElite), 
			GuildTitle.Oridinary => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildTitleOrdinary), 
			_ => ConfigDataUtils._0024KGb(StringTableId.StringTableId_WhoIsIt), 
		};
	}

	public static GuildMemberInfo GetGuildMemeberInfoByUserId(string _1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		if (guild == null)
		{
			return null;
		}
		foreach (GuildMemberInfo item in guild._0024Fxc())
		{
			if (item != null && item.UserId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static bool IsMeChairOrVice()
	{
		GuildTitle guildTitle = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? GetTitleByUserId(projectUPlayerContext.GamePlayer._0024PeD()) : GuildTitle.Oridinary);
		if (guildTitle != GuildTitle.Chairman)
		{
			return guildTitle == GuildTitle.ViceChairman;
		}
		return true;
	}

	public static UserSummary GetChairmanSummaryInfo()
	{
		return (((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?._0024Hxc())?.Summary;
	}

	public static GuildMemberInfo GetMyGuildMemberInfo()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024HSd()._0024Jxc(projectUPlayerContext.GamePlayer._0024PeD());
	}

	public static string GetDemiseTargetId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return string.Empty;
		}
		IGuild guild = projectUPlayerContext.GamePlayer._0024HSd();
		if (!guild._0024cWc())
		{
			return string.Empty;
		}
		return guild._0024BWc();
	}

	public static bool GetIsInDemise()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024HSd()._0024cWc();
	}

	public static int GetAssistActorid(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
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

	public static bool TryGetAssistActorId(int _1, out int _1, out int _1)
	{
		_1 = GetAssistActorid(_1);
		_1 = -33;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (_1 > 0)
		{
			return projectUPlayerContext.GamePlayer._0024dtD(_1, _1, out _1);
		}
		_1 = 6109;
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024AhD())
		{
			if (projectUPlayerContext.GamePlayer._0024dtD(_1, item._0024QeC(), out _1))
			{
				_1 = item._0024QeC();
				return true;
			}
		}
		return false;
	}

	public static string GetTaskTimeCountdown(DateTime _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return string.Empty;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		if (currServerTime > _1)
		{
			return string.Empty;
		}
		return UIUtility.TimeSpanToString(_1 - currServerTime);
	}

	public static string GetCircleHeadPath(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return "";
		}
		return configDataCharacterInfo.GetCharacterShowInfo().CircleHead;
	}

	public static int NameCharacterLimit()
	{
		return UIUtility.GetInputFieldCharacterLimit(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildNameMaxLength));
	}

	public static int AnnounceCharacterLimit()
	{
		return UIUtility.GetInputFieldCharacterLimit(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildAnnounceMaxLength));
	}

	public static void SetCanvasGroupState(CanvasGroup _1, bool _1, bool _1 = true)
	{
		_1.alpha = (_1 ? 1 : 0);
		_1.blocksRaycasts = _1 & _1;
	}

	public static string GetGuildMemberStr(int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMemeberMax);
		if (_1 < configDataConfigableConstInt)
		{
			return $"{_1.ToString()}/{configDataConfigableConstInt.ToString()}";
		}
		return UIUtility.AddColorTag(_1.ToString(), Color.red) + "/" + configDataConfigableConstInt;
	}

	public static List<GuildMemberInfo> GetSortGuildMemberList(MemberListSortType _1, bool _1 = false)
	{
		IEnumerable<GuildMemberInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024HSd() != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?._0024Fxc();
		if (enumerable == null)
		{
			return null;
		}
		List<GuildMemberInfo> list = (_1 ? new List<GuildMemberInfo>(enumerable) : guildMemberList);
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
		switch (_1)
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

	private static int SortGuildListNormal(GuildMemberInfo _1, GuildMemberInfo _1)
	{
		if (_1 == null || _1 == null || _1 == _1 || _1.Summary == null || _1.Summary == null)
		{
			return 0;
		}
		int num = ((!_1.Summary.Online) ? 1 : 0);
		int num2 = ((!_1.Summary.Online) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (_1.ActivityPoint != _1.ActivityPoint)
		{
			return _1.ActivityPoint - _1.ActivityPoint;
		}
		if (_1.Title != _1.Title)
		{
			return _1.Title - _1.Title;
		}
		return _1.Summary.AllCharBattlePower - _1.Summary.AllCharBattlePower;
	}

	private static int SortGuildListBattle(GuildMemberInfo _1, GuildMemberInfo _1)
	{
		if (_1 == null || _1 == null || _1 == _1 || _1.Summary == null || _1.Summary == null)
		{
			return 0;
		}
		if (_1.Summary.AllCharBattlePower != _1.Summary.AllCharBattlePower)
		{
			return _1.Summary.AllCharBattlePower - _1.Summary.AllCharBattlePower;
		}
		int num = ((!_1.Summary.Online) ? 1 : 0);
		int num2 = ((!_1.Summary.Online) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (_1.Title != _1.Title)
		{
			return _1.Title - _1.Title;
		}
		return _1.ActivityPoint - _1.ActivityPoint;
	}

	private static int SortGuildListActivePoint(GuildMemberInfo _1, GuildMemberInfo _1)
	{
		if (_1 == null || _1 == null || _1 == _1 || _1.Summary == null || _1.Summary == null)
		{
			return 0;
		}
		if (_1.ActivityPoint != _1.ActivityPoint)
		{
			return _1.ActivityPoint - _1.ActivityPoint;
		}
		int num = ((!_1.Summary.Online) ? 1 : 0);
		int num2 = ((!_1.Summary.Online) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (_1.Title != _1.Title)
		{
			return _1.Title - _1.Title;
		}
		return _1.Summary.AllCharBattlePower - _1.Summary.AllCharBattlePower;
	}

	private static int SortGuildListExpidt(GuildMemberInfo _1, GuildMemberInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || _1 == null || _1 == _1 || _1.Summary == null || _1.Summary == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return 0;
		}
		int num = ((!GuildUIUtilExpedit.HaveFightLatestBoss(_1.UserId)) ? 1 : 0);
		int num2 = ((!GuildUIUtilExpedit.HaveFightLatestBoss(_1.UserId)) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (num == 0)
		{
			if (_1.Summary.Level != _1.Summary.Level)
			{
				return _1.Summary.Level - _1.Summary.Level;
			}
			return GuildUIUtilExpedit.GetFightLatestBossValue(_1.Summary.UserId) - GuildUIUtilExpedit.GetFightLatestBossValue(_1.Summary.UserId);
		}
		int num3 = ((!_1.Summary.Online && !(_1.UserId == projectUPlayerContext.GamePlayer._0024PeD())) ? 1 : 0);
		int num4 = ((!_1.Summary.Online && !(_1.UserId == projectUPlayerContext.GamePlayer._0024PeD())) ? 1 : 0);
		if (num3 != num4)
		{
			return num3 - num4;
		}
		if (_1.Summary.Level != _1.Summary.Level)
		{
			return _1.Summary.Level - _1.Summary.Level;
		}
		return _1.Summary.AllCharBattlePower - _1.Summary.AllCharBattlePower;
	}

	public static int SortRecommondGuildByMember(GuildSummaryInfo _1, GuildSummaryInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return 0;
		}
		return _1.MemberCount - _1.MemberCount;
	}
}
