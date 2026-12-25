using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class FestivalStaticVar
{
	public static List<UserSummary> m_receiveWordUsers = new List<UserSummary>();

	public static void AddReceiveWordUsers(List<UserSummary> p1)
	{
		m_receiveWordUsers.Clear();
		m_receiveWordUsers.AddRange(p1);
	}

	public static UserSummary GetUserById(string p1)
	{
		return m_receiveWordUsers.Find((UserSummary userSummary) => userSummary.UserId == p1);
	}
}
