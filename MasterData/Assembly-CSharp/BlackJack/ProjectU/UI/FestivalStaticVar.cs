using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class FestivalStaticVar
{
	public static List<UserSummary> m_receiveWordUsers = new List<UserSummary>();

	public static void AddReceiveWordUsers(List<UserSummary> _1)
	{
		m_receiveWordUsers.Clear();
		m_receiveWordUsers.AddRange(_1);
	}

	public static UserSummary GetUserById(string _1)
	{
		return m_receiveWordUsers.Find((UserSummary userSummary) => userSummary.UserId == _1);
	}
}
