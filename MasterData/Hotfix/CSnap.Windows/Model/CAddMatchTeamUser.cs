using ProtoCsmsg;

namespace Model;

public struct CAddMatchTeamUser(SC_AddMatchTeamUser userData)
{
	public int index = userData.Index;

	public CUserMatchBattleInfo user = new CUserMatchBattleInfo(userData.User, userData.Index);
}
