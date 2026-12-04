using System.Collections.Generic;
using System.Linq;
using ProtoObject;

namespace Model;

public struct CUserStatisticData(UserStatisticData data)
{
	public long todayTotalOnLineTime = data.TodayTotalOnlineTime;

	public int cumulativeLoginDays = data.CumulativeLoginDays;

	public List<int> showAchievementMedalId = data.ShowAchievementMedalId.ToList();

	public long exp = data.Exp;

	public List<int> showRoles = data.ShowRoles.ToList();
}
