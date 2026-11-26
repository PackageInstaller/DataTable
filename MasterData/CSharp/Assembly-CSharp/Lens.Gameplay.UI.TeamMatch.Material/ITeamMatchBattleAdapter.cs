using System.Collections.Generic;

namespace Lens.Gameplay.UI.TeamMatch.Material;

public interface ITeamMatchBattleAdapter
{
	void Init();

	MatchType GetMatchType();

	int GetTeamCount();

	void GetDataList(List<MultTeamNumData> temp_number);

	MultTeamNumData GetTeamData(int slot);

	MultTeamNumData GetTeamDataInPlayerId(long playerId);
}
