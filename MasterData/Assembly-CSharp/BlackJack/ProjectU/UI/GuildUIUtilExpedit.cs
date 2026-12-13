using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class GuildUIUtilExpedit
{
	public static bool IsExpeditBigBoss(int _1)
	{
		ConfigDataGuildBossGroupInfo currentGroupInfo = GetCurrentGroupInfo();
		if (currentGroupInfo == null)
		{
			return false;
		}
		return currentGroupInfo.BossList.get_Item(currentGroupInfo.BossList.Count - 1) == _1;
	}

	public static int GetExpeditBossIndex(int _1)
	{
		ConfigDataGuildBossGroupInfo currentGroupInfo = GetCurrentGroupInfo();
		if (currentGroupInfo == null)
		{
			return -1;
		}
		for (int i = 0; i < currentGroupInfo.BossList.Count; i++)
		{
			if (currentGroupInfo.BossList.get_Item(i) == _1)
			{
				return i;
			}
		}
		return -1;
	}

	public static ConfigDataGuildBossGroupInfo GetCurrentGroupInfo()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return null;
		}
		int num = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc()?._0024Fwc() ?? (-1);
		return ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(num);
	}

	public static GuildExpeditBossState GetExpeditBossState(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return GuildExpeditBossState.unlock;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc();
		ConfigDataGuildExpeditionInfo configDataGuildExpeditionInfo = iLBGuildExpeditionActivityBase?._0024Hwc();
		if (iLBGuildExpeditionActivityBase == null || configDataGuildExpeditionInfo == null)
		{
			return GuildExpeditBossState.unlock;
		}
		int num = iLBGuildExpeditionActivityBase._0024Fwc();
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(num);
		List<ILBExpeditionBossBase> list = iLBGuildExpeditionActivityBase._0024ewc();
		DateTime dateTime = DateTime.MinValue;
		int item = 0;
		GuildExpeditBossState guildExpeditBossState = GuildExpeditBossState.unlock;
		GuildExpeditBossState guildExpeditBossState2 = GuildExpeditBossState.unlock;
		for (int i = 0; i < list.Count; i++)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = list.get_Item(i);
			GuildExpeditBossState expeditBossState = GetExpeditBossState(iLBExpeditionBossBase);
			if (iLBExpeditionBossBase._0024WVc() == _1)
			{
				guildExpeditBossState2 = expeditBossState;
				break;
			}
			if (iLBExpeditionBossBase._0024zVc() > dateTime)
			{
				item = iLBExpeditionBossBase._0024WVc();
				dateTime = iLBExpeditionBossBase._0024zVc();
				guildExpeditBossState = expeditBossState;
			}
		}
		int num2 = configDataGuildBossGroupInfo.BossList.IndexOf(item);
		int num3 = configDataGuildBossGroupInfo.BossList.IndexOf(_1);
		if ((((guildExpeditBossState == GuildExpeditBossState.fighted || guildExpeditBossState == GuildExpeditBossState.rewarding || guildExpeditBossState == GuildExpeditBossState.rewarded || guildExpeditBossState == GuildExpeditBossState.lastRewarding) && num2 + 1 == num3) || num3 == 0) && guildExpeditBossState2 == GuildExpeditBossState.unlock)
		{
			return GuildExpeditBossState.nextFight;
		}
		return guildExpeditBossState2;
	}

	public static GuildExpeditBossState GetExpeditBossState(ILBExpeditionBossBase _1)
	{
		if (_1 == null)
		{
			return GuildExpeditBossState.unlock;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return GuildExpeditBossState.unlock;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc();
		if (iLBGuildExpeditionActivityBase == null)
		{
			return GuildExpeditBossState.unlock;
		}
		if (_1._0024Awc(projectUPlayerContext.GetCurrServerTime()))
		{
			return GuildExpeditBossState.waitFight;
		}
		if (_1._0024ZVc() <= projectUPlayerContext.GetCurrServerTime() && projectUPlayerContext.GetCurrServerTime() < _1._0024awc())
		{
			return GuildExpeditBossState.fighting;
		}
		int _2 = 0;
		if (!IsTodayProcessBoss(_1._0024WVc()))
		{
			if (!projectUPlayerContext.GamePlayer._0024HSd()._0024Swc(projectUPlayerContext.GamePlayer._0024PeD(), iLBGuildExpeditionActivityBase._0024Owc(), _1._0024WVc(), out _2))
			{
				return GuildExpeditBossState.fighted;
			}
			return GuildExpeditBossState.lastRewarding;
		}
		if (_1._0024awc() < projectUPlayerContext.GetCurrServerTime())
		{
			if (_1._0024bwc(projectUPlayerContext.GamePlayer._0024PeD()))
			{
				if (!_1._0024XVc())
				{
					return GuildExpeditBossState.nextFight;
				}
				return GuildExpeditBossState.rewarded;
			}
			if (!projectUPlayerContext.GamePlayer._0024HSd()._0024Swc(projectUPlayerContext.GamePlayer._0024PeD(), iLBGuildExpeditionActivityBase._0024Owc(), _1._0024WVc(), out _2))
			{
				if (!_1._0024XVc())
				{
					return GuildExpeditBossState.nextFight;
				}
				return GuildExpeditBossState.fighted;
			}
			return GuildExpeditBossState.rewarding;
		}
		return GuildExpeditBossState.unlock;
	}

	public static bool IsTodayProcessBoss(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc();
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase?._0024Ewc(_1);
		if (iLBGuildExpeditionActivityBase == null || iLBExpeditionBossBase == null)
		{
			return false;
		}
		if (projectUPlayerContext.GetCurrServerTime().DayOfYear > iLBExpeditionBossBase._0024zVc().DayOfYear + 1)
		{
			return false;
		}
		if (projectUPlayerContext.GetCurrServerTime().DayOfYear > iLBExpeditionBossBase._0024zVc().DayOfYear && projectUPlayerContext.GetCurrServerTime() > iLBGuildExpeditionActivityBase._0024iwc(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		return true;
	}

	public static string GetState(int _1)
	{
		GuildExpeditBossState expeditBossState = GetExpeditBossState(_1);
		bool flag = IsExpeditBigBoss(_1);
		switch (expeditBossState)
		{
		case GuildExpeditBossState.waitFight:
			if (!flag)
			{
				return "Bigtime";
			}
			return "MainTime";
		case GuildExpeditBossState.fighting:
			if (!flag)
			{
				return "BigininCrusade";
			}
			return "Mainincrusade";
		case GuildExpeditBossState.lastRewarding:
		case GuildExpeditBossState.rewarding:
			if (!flag)
			{
				return "BigCrusaded";
			}
			return "Maincrusaded";
		case GuildExpeditBossState.fighted:
		case GuildExpeditBossState.rewarded:
			if (!flag)
			{
				return "Smallfork";
			}
			return "Mainfork";
		default:
			if (!flag)
			{
				return "Samlllock";
			}
			return "Mainlock";
		}
	}

	public static float GetScale(int _1)
	{
		GuildExpeditBossState expeditBossState = GetExpeditBossState(_1);
		if ((uint)(expeditBossState - 1) <= 2u)
		{
			return 1.25f;
		}
		return 1f;
	}

	public static bool HaveFightLatestBoss(string _1)
	{
		return ((((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024HSd() != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?._0024vwc())?._0024fwc())?._0024Bwc(_1) ?? false;
	}

	public static int GetFightLatestBossValue(string _1)
	{
		ILBExpeditionBossBase iLBExpeditionBossBase = (((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024HSd() != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?._0024vwc())?._0024fwc();
		if (iLBExpeditionBossBase == null)
		{
			return 0;
		}
		return iLBExpeditionBossBase._0024cwc().Find((GuildExpeditionFightInfo guildExpeditionFightInfo) => guildExpeditionFightInfo.UserId == _1)?.Fight ?? 0;
	}
}
