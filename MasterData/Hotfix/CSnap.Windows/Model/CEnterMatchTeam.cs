using ProtoCsmsg;

namespace Model;

public struct CEnterMatchTeam(SC_EnterMatchTeam team)
{
	public CGameBattleTeamData battleTeam = new CGameBattleTeamData(team.Team);
}
