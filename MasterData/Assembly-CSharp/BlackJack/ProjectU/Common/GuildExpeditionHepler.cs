using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class GuildExpeditionHepler
{
	public static DateTime _0024kIb(DateTime _1)
	{
		KeyValuePair<int, ConfigDataGuildActivityScheduleInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataGuildActivityScheduleInfo().FirstOrDefault((KeyValuePair<int, ConfigDataGuildActivityScheduleInfo> keyValuePair2) => keyValuePair2.Value.ActivityType == GuildActivityType.GuildActivityType_ExpeditionFight);
		DateTime dateTime = keyValuePair.Value._0024IIb(_1);
		DateTime dateTime2 = keyValuePair.Value._0024jIb(_1);
		int activityId = keyValuePair.Value.ActivityId;
		ConfigDataGuildExpeditionInfo configDataGuildExpeditionInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionInfo(activityId);
		DateTime dateTime3;
		if (_1 < dateTime)
		{
			dateTime3 = dateTime;
		}
		else if (_1 >= dateTime2)
		{
			dateTime3 = dateTime.AddDays(7.0);
		}
		else
		{
			dateTime3 = ((!(_1 >= configDataGuildExpeditionInfo._0024hIb(_1))) ? _1 : _1.AddDays(1.0));
		}
		return configDataGuildExpeditionInfo._0024hIb(dateTime3);
	}
}
