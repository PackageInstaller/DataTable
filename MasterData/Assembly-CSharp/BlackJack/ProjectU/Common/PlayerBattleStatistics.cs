using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class PlayerBattleStatistics
{
	public List<CharacterBattleStatistics> ChacterBattleStatisticsInfos = new List<CharacterBattleStatistics>();

	public override bool Equals(object p1)
	{
		if (!(p1 is PlayerBattleStatistics playerBattleStatistics))
		{
			return false;
		}
		if (ChacterBattleStatisticsInfos.Count != playerBattleStatistics.ChacterBattleStatisticsInfos.Count)
		{
			DebugUtility._0024WDb("PlayerBattleStatistics length not match, src:{0} dest:{1}", ChacterBattleStatisticsInfos.Count, playerBattleStatistics.ChacterBattleStatisticsInfos.Count);
			foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in ChacterBattleStatisticsInfos)
			{
				DebugUtility._0024WDb("src char info:{0}", JsonConvert.SerializeObject(chacterBattleStatisticsInfo));
			}
			foreach (CharacterBattleStatistics chacterBattleStatisticsInfo2 in playerBattleStatistics.ChacterBattleStatisticsInfos)
			{
				DebugUtility._0024WDb("dest char info:{0}", JsonConvert.SerializeObject(chacterBattleStatisticsInfo2));
			}
			return false;
		}
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo3 in ChacterBattleStatisticsInfos)
		{
			int charId = chacterBattleStatisticsInfo3.CharId;
			int masterCharId = chacterBattleStatisticsInfo3.MasterCharId;
			CharacterBattleStatistics characterBattleStatistics = playerBattleStatistics.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == charId && characterBattleStatistics2.MasterCharId == masterCharId);
			if (characterBattleStatistics == null)
			{
				DebugUtility._0024WDb("PlayerBattleStatistics not contain charId, charId={0}, masterCharId={1}", charId, masterCharId);
				return false;
			}
			if (!chacterBattleStatisticsInfo3.Equals(characterBattleStatistics))
			{
				DebugUtility._0024WDb("src char info:{0}", JsonConvert.SerializeObject(chacterBattleStatisticsInfo3));
				DebugUtility._0024WDb("dest char info:{0}", JsonConvert.SerializeObject(characterBattleStatistics));
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(ChacterBattleStatisticsInfos, Formatting.Indented);
	}
}
