using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class NpcBattleStatistics
{
	public List<CharacterBattleStatistics> CharacterBattleStatisticsInfos = new List<CharacterBattleStatistics>();

	public override bool Equals(object _1)
	{
		if (!(_1 is NpcBattleStatistics npcBattleStatistics))
		{
			return false;
		}
		if (CharacterBattleStatisticsInfos.Count != npcBattleStatistics.CharacterBattleStatisticsInfos.Count)
		{
			DebugUtility._0024rdb("NpcBattleStatistics length not match, src:{0} dest:{1}", CharacterBattleStatisticsInfos.Count, npcBattleStatistics.CharacterBattleStatisticsInfos.Count);
			foreach (CharacterBattleStatistics characterBattleStatisticsInfo in CharacterBattleStatisticsInfos)
			{
				DebugUtility._0024rdb("src char info:{0}", JsonConvert.SerializeObject(characterBattleStatisticsInfo));
			}
			foreach (CharacterBattleStatistics characterBattleStatisticsInfo2 in npcBattleStatistics.CharacterBattleStatisticsInfos)
			{
				DebugUtility._0024rdb("dest char info:{0}", JsonConvert.SerializeObject(characterBattleStatisticsInfo2));
			}
			return false;
		}
		foreach (CharacterBattleStatistics characterBattleStatisticsInfo3 in CharacterBattleStatisticsInfos)
		{
			int charId = characterBattleStatisticsInfo3.CharId;
			int actorId = characterBattleStatisticsInfo3.ActorId;
			CharacterBattleStatistics characterBattleStatistics = npcBattleStatistics.CharacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == charId && characterBattleStatistics2.ActorId == actorId);
			if (characterBattleStatistics == null)
			{
				DebugUtility._0024rdb("NpcBattleStatistics not match, charId={0} actorId={1}", characterBattleStatisticsInfo3.CharId, actorId);
				return false;
			}
			if (!characterBattleStatisticsInfo3.Equals(characterBattleStatistics))
			{
				DebugUtility._0024rdb("src char info:{0}", JsonConvert.SerializeObject(characterBattleStatisticsInfo3));
				DebugUtility._0024rdb("dest char info:{0}", JsonConvert.SerializeObject(characterBattleStatistics));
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
		return JsonConvert.SerializeObject(CharacterBattleStatisticsInfos, Formatting.Indented);
	}
}
