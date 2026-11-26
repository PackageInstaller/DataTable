using System.Collections.Generic;

namespace Lens.Gameplay.UI.TeamMatch.Material;

internal class TeamMatchBattleBaseAdapter : ITeamMatchBattleAdapter
{
	private MultiTeamStore m_store;

	public void Init()
	{
		m_store = StoreManager.GetStore<MultiTeamStore>();
	}

	public MatchType GetMatchType()
	{
		return MatchType.None;
	}

	public void GetDataList(List<MultTeamNumData> temp_number)
	{
		m_store.GetAllTeamData(ref temp_number);
	}

	public MultTeamNumData GetTeamData(int slot)
	{
		m_store.TryGetTeamData(slot, out var data);
		return data;
	}

	public MultTeamNumData GetTeamDataInPlayerId(long playerId)
	{
		m_store.TryGetTeamDatByPlayerId((int)playerId, out var data);
		return data;
	}

	public int GetTeamCount()
	{
		return m_store.GetTeamCount();
	}
}
