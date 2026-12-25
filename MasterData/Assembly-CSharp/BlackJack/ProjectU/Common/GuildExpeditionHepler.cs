using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class GuildExpeditionHepler
{
	public static DateTime _0024Sjb(DateTime p1)
	{
		KeyValuePair<int, ConfigDataGuildActivityScheduleInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataGuildActivityScheduleInfo().FirstOrDefault((KeyValuePair<int, ConfigDataGuildActivityScheduleInfo> keyValuePair2) => keyValuePair2.Value.ActivityType == GuildActivityType.GuildActivityType_ExpeditionFight);
		DateTime dateTime = keyValuePair.Value._0024rjb(p1);
		DateTime dateTime2 = keyValuePair.Value._0024Rjb(p1);
		int activityId = keyValuePair.Value.ActivityId;
		ConfigDataGuildExpeditionInfo configDataGuildExpeditionInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionInfo(activityId);
		DateTime p2;
		if (p1 < dateTime)
		{
			p2 = dateTime;
		}
		else if (p1 >= dateTime2)
		{
			p2 = dateTime.AddDays(7.0);
		}
		else
		{
			p2 = ((!(p1 >= configDataGuildExpeditionInfo._0024Pjb(p1))) ? p1 : p1.AddDays(1.0));
		}
		return configDataGuildExpeditionInfo._0024Pjb(p2);
	}
}
