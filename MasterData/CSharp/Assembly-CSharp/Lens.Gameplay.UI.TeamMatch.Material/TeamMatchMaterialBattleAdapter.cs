using System.Collections.Generic;

namespace Lens.Gameplay.UI.TeamMatch.Material;

public class TeamMatchMaterialBattleAdapter : ITeamMatchBattleAdapter
{
	private TeamMatchStore m_store;

	public void Init()
	{
		m_store = StoreManager.GetStore<TeamMatchStore>();
	}

	public MatchType GetMatchType()
	{
		return MatchType.TeamMatch;
	}

	public void GetDataList(List<MultTeamNumData> temp_number)
	{
		m_store.Beh.BattleData.GetTeamAllData(ref temp_number);
	}

	public MultTeamNumData GetTeamData(int slot)
	{
		return m_store.Beh.BattleData.GetTeamData(slot + 1);
	}

	public MultTeamNumData GetTeamDataInPlayerId(long playerId)
	{
		return m_store.Beh.BattleData.TryGetTeamDatByPlayerId(playerId);
	}

	public int GetTeamCount()
	{
		return m_store.Beh.BattleData.GetPlayerCount();
	}
}
