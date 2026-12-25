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
	public static bool IsExpeditBigBoss(int p1)
	{
		ConfigDataGuildBossGroupInfo currentGroupInfo = GetCurrentGroupInfo();
		if (currentGroupInfo == null)
		{
			return false;
		}
		return currentGroupInfo.BossList.get_Item(currentGroupInfo.BossList.Count - 1) == p1;
	}

	public static int GetExpeditBossIndex(int p1)
	{
		ConfigDataGuildBossGroupInfo currentGroupInfo = GetCurrentGroupInfo();
		if (currentGroupInfo == null)
		{
			return -1;
		}
		for (int i = 0; i < currentGroupInfo.BossList.Count; i++)
		{
			if (currentGroupInfo.BossList.get_Item(i) == p1)
			{
				return i;
			}
		}
		return -1;
	}

	public static ConfigDataGuildBossGroupInfo GetCurrentGroupInfo()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return null;
		}
		int p = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC()?._0024WbC() ?? (-1);
		return ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(p);
	}

	public static GuildExpeditBossState GetExpeditBossState(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return GuildExpeditBossState.unlock;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC();
		ConfigDataGuildExpeditionInfo configDataGuildExpeditionInfo = iLBGuildExpeditionActivityBase?._0024YbC();
		if (iLBGuildExpeditionActivityBase == null || configDataGuildExpeditionInfo == null)
		{
			return GuildExpeditBossState.unlock;
		}
		int p2 = iLBGuildExpeditionActivityBase._0024WbC();
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(p2);
		List<ILBExpeditionBossBase> list = iLBGuildExpeditionActivityBase._0024vbC();
		DateTime dateTime = DateTime.MinValue;
		int item = 0;
		GuildExpeditBossState guildExpeditBossState = GuildExpeditBossState.unlock;
		GuildExpeditBossState guildExpeditBossState2 = GuildExpeditBossState.unlock;
		for (int i = 0; i < list.Count; i++)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = list.get_Item(i);
			GuildExpeditBossState expeditBossState = GetExpeditBossState(iLBExpeditionBossBase);
			if (iLBExpeditionBossBase._0024NbC() == p1)
			{
				guildExpeditBossState2 = expeditBossState;
				break;
			}
			if (iLBExpeditionBossBase._0024qbC() > dateTime)
			{
				item = iLBExpeditionBossBase._0024NbC();
				dateTime = iLBExpeditionBossBase._0024qbC();
				guildExpeditBossState = expeditBossState;
			}
		}
		int num = configDataGuildBossGroupInfo.BossList.IndexOf(item);
		int num2 = configDataGuildBossGroupInfo.BossList.IndexOf(p1);
		if ((((guildExpeditBossState == GuildExpeditBossState.fighted || guildExpeditBossState == GuildExpeditBossState.rewarding || guildExpeditBossState == GuildExpeditBossState.rewarded || guildExpeditBossState == GuildExpeditBossState.lastRewarding) && num + 1 == num2) || num2 == 0) && guildExpeditBossState2 == GuildExpeditBossState.unlock)
		{
			return GuildExpeditBossState.nextFight;
		}
		return guildExpeditBossState2;
	}

	public static GuildExpeditBossState GetExpeditBossState(ILBExpeditionBossBase p1)
	{
		if (p1 == null)
		{
			return GuildExpeditBossState.unlock;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return GuildExpeditBossState.unlock;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			return GuildExpeditBossState.unlock;
		}
		if (p1._0024RbC(projectUPlayerContext.GetCurrServerTime()))
		{
			return GuildExpeditBossState.waitFight;
		}
		if (p1._0024QbC() <= projectUPlayerContext.GetCurrServerTime() && projectUPlayerContext.GetCurrServerTime() < p1._0024rbC())
		{
			return GuildExpeditBossState.fighting;
		}
		int p2 = 0;
		if (!IsTodayProcessBoss(p1._0024NbC()))
		{
			if (!projectUPlayerContext.GamePlayer._0024oyd()._0024JBC(projectUPlayerContext.GamePlayer._0024qkD(), iLBGuildExpeditionActivityBase._0024FBC(), p1._0024NbC(), out p2))
			{
				return GuildExpeditBossState.fighted;
			}
			return GuildExpeditBossState.lastRewarding;
		}
		if (p1._0024rbC() < projectUPlayerContext.GetCurrServerTime())
		{
			if (p1._0024sbC(projectUPlayerContext.GamePlayer._0024qkD()))
			{
				if (!p1._0024ObC())
				{
					return GuildExpeditBossState.nextFight;
				}
				return GuildExpeditBossState.rewarded;
			}
			if (!projectUPlayerContext.GamePlayer._0024oyd()._0024JBC(projectUPlayerContext.GamePlayer._0024qkD(), iLBGuildExpeditionActivityBase._0024FBC(), p1._0024NbC(), out p2))
			{
				if (!p1._0024ObC())
				{
					return GuildExpeditBossState.nextFight;
				}
				return GuildExpeditBossState.fighted;
			}
			return GuildExpeditBossState.rewarding;
		}
		return GuildExpeditBossState.unlock;
	}

	public static bool IsTodayProcessBoss(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC();
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase?._0024VbC(p1);
		if (iLBGuildExpeditionActivityBase == null || iLBExpeditionBossBase == null)
		{
			return false;
		}
		if (projectUPlayerContext.GetCurrServerTime().DayOfYear > iLBExpeditionBossBase._0024qbC().DayOfYear + 1)
		{
			return false;
		}
		if (projectUPlayerContext.GetCurrServerTime().DayOfYear > iLBExpeditionBossBase._0024qbC().DayOfYear && projectUPlayerContext.GetCurrServerTime() > iLBGuildExpeditionActivityBase._0024zbC(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		return true;
	}

	public static string GetState(int p1)
	{
		GuildExpeditBossState expeditBossState = GetExpeditBossState(p1);
		bool flag = IsExpeditBigBoss(p1);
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

	public static float GetScale(int p1)
	{
		GuildExpeditBossState expeditBossState = GetExpeditBossState(p1);
		if ((uint)(expeditBossState - 1) <= 2u)
		{
			return 1.25f;
		}
		return 1f;
	}

	public static bool HaveFightLatestBoss(string p1)
	{
		return ((((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024oyd() != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?._0024mBC())?._0024wbC())?._0024SbC(p1) ?? false;
	}

	public static int GetFightLatestBossValue(string p1)
	{
		ILBExpeditionBossBase iLBExpeditionBossBase = (((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024oyd() != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?._0024mBC())?._0024wbC();
		if (iLBExpeditionBossBase == null)
		{
			return 0;
		}
		return iLBExpeditionBossBase._0024tbC().Find((GuildExpeditionFightInfo guildExpeditionFightInfo) => guildExpeditionFightInfo.UserId == p1)?.Fight ?? 0;
	}
}
