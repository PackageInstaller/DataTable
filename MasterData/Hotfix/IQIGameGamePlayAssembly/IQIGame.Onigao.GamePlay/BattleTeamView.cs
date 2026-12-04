using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class BattleTeamView
{
	public int teamIndex = -1;

	public List<UnitView> units = new List<UnitView>();

	public BattleTeamView Initialize(int nTeamIndex)
	{
		teamIndex = nTeamIndex;
		return this;
	}
}
