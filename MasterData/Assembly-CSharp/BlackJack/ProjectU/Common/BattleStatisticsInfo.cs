using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleStatisticsInfo
{
	public Dictionary<string, PlayerBattleStatistics> PlayerStatisticsInfos = new Dictionary<string, PlayerBattleStatistics>();

	[CompilerGenerated]
	private int _0024dZ;

	[CompilerGenerated]
	private int _0024DZ;

	public Dictionary<int, NpcBattleStatistics> NpcStatisticsInfos = new Dictionary<int, NpcBattleStatistics>();

	public Dictionary<string, PlayerSouShenCardStatistics> SouShenCardStats = new Dictionary<string, PlayerSouShenCardStatistics>();

	public Dictionary<int, BattleActorSnapshotStatistics> ActorSnapshotInfos = new Dictionary<int, BattleActorSnapshotStatistics>();

	public CTriditionalStyleStatisticsInfo CTriditionalStyleStatisticsInfo;

	public int BattleTurnCount
	{
		[CompilerGenerated]
		get
		{
			return _0024dZ;
		}
		[CompilerGenerated]
		set
		{
			_0024dZ = value;
		}
	}

	public int MajorBattleFieldRemainingSupply
	{
		[CompilerGenerated]
		get
		{
			return _0024DZ;
		}
		[CompilerGenerated]
		set
		{
			_0024DZ = value;
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is BattleStatisticsInfo battleStatisticsInfo))
		{
			return false;
		}
		if (battleStatisticsInfo.BattleTurnCount != BattleTurnCount)
		{
			DebugUtility._0024WDb("BattleTurnCount not match, src={0} dest={1}", BattleTurnCount, battleStatisticsInfo.BattleTurnCount);
			return false;
		}
		if (PlayerStatisticsInfos.Count != battleStatisticsInfo.PlayerStatisticsInfos.Count)
		{
			DebugUtility._0024WDb("PlayerStatisticsInfos Length not match, src={0} dest={1}", PlayerStatisticsInfos.Count, battleStatisticsInfo.PlayerStatisticsInfos.Count);
			return false;
		}
		foreach (KeyValuePair<string, PlayerBattleStatistics> playerStatisticsInfo in PlayerStatisticsInfos)
		{
			string key = playerStatisticsInfo.Key;
			if (!battleStatisticsInfo.PlayerStatisticsInfos.TryGetValue(key, out var value))
			{
				DebugUtility._0024WDb("PlayerStatisticsInfos not contain, ctxKey={0}", key);
				return false;
			}
			if (!playerStatisticsInfo.Value.Equals(value))
			{
				DebugUtility._0024WDb("PlayerStatisticsInfos not match, ctxKey={0}", key);
				return false;
			}
		}
		if (NpcStatisticsInfos.Count != battleStatisticsInfo.NpcStatisticsInfos.Count)
		{
			DebugUtility._0024WDb("NpcStatisticsInfos Length not match, src={0} dest={1}", NpcStatisticsInfos.Count, battleStatisticsInfo.NpcStatisticsInfos.Count);
			return false;
		}
		foreach (KeyValuePair<int, NpcBattleStatistics> npcStatisticsInfo in NpcStatisticsInfos)
		{
			int key2 = npcStatisticsInfo.Key;
			if (!battleStatisticsInfo.NpcStatisticsInfos.TryGetValue(key2, out var value2))
			{
				DebugUtility._0024WDb("NpcStatisticsInfos not contain, ctxKey={0}", key2);
				return false;
			}
			if (!npcStatisticsInfo.Value.Equals(value2))
			{
				DebugUtility._0024WDb("NpcStatisticsInfos not match, ctxKey={0}", key2);
				return false;
			}
		}
		if (SouShenCardStats.Count != battleStatisticsInfo.SouShenCardStats.Count)
		{
			DebugUtility._0024WDb("SouShenCardStats Length not match, src={0} dest={1}", SouShenCardStats.Count, battleStatisticsInfo.SouShenCardStats.Count);
			return false;
		}
		foreach (KeyValuePair<string, PlayerSouShenCardStatistics> souShenCardStat in SouShenCardStats)
		{
			string key3 = souShenCardStat.Key;
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(key3, out var value3))
			{
				DebugUtility._0024WDb("SouShenCardStats not contain, ctxKey={0}", key3);
				return false;
			}
			if (!souShenCardStat.Value.Equals(value3))
			{
				DebugUtility._0024WDb("SouShenCardStats not match, ctxKey={0}", key3);
				return false;
			}
		}
		if ((CTriditionalStyleStatisticsInfo == null && battleStatisticsInfo.CTriditionalStyleStatisticsInfo != null) || (CTriditionalStyleStatisticsInfo != null && battleStatisticsInfo.CTriditionalStyleStatisticsInfo == null))
		{
			DebugUtility._0024WDb("CTriditionalStyleStatisticsInfo not match");
			return false;
		}
		if (CTriditionalStyleStatisticsInfo != null && battleStatisticsInfo.CTriditionalStyleStatisticsInfo != null && !CTriditionalStyleStatisticsInfo.Equals(battleStatisticsInfo.CTriditionalStyleStatisticsInfo))
		{
			DebugUtility._0024WDb("CTriditionalStyleStatisticsInfo not match, {0} != {1}", CTriditionalStyleStatisticsInfo.ToString(), battleStatisticsInfo.CTriditionalStyleStatisticsInfo.ToString());
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public bool _0024afb(BattleStatisticsInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (ActorSnapshotInfos.Count != p1.ActorSnapshotInfos.Count)
		{
			DebugUtility._0024WDb("ActorSnapshotInfos Length not match, src={0} dest={1}", ActorSnapshotInfos.Count, p1.ActorSnapshotInfos.Count);
			return false;
		}
		foreach (KeyValuePair<int, BattleActorSnapshotStatistics> actorSnapshotInfo in ActorSnapshotInfos)
		{
			int key = actorSnapshotInfo.Key;
			if (!p1.ActorSnapshotInfos.TryGetValue(key, out var value))
			{
				DebugUtility._0024WDb("ActorSnapshotInfos not contain, ctxKey={0}", key);
				return false;
			}
			if (!actorSnapshotInfo.Value.Equals(value))
			{
				DebugUtility._0024WDb("ActorSnapshotInfos not match, ctxKey={0}", key);
				return false;
			}
		}
		DebugUtility._0024VDb("EqualsForBattleActorSnapshotStatistics is match");
		return true;
	}

	public PlayerBattleStatistics _0024Afb(string p1)
	{
		PlayerStatisticsInfos.TryGetValue(p1, out var value);
		return value;
	}

	public CharacterBattleStatistics _0024bfb(string p1, int p2)
	{
		if (PlayerStatisticsInfos.TryGetValue(p1, out var value))
		{
			CharacterBattleStatistics characterBattleStatistics = value.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == p2 && characterBattleStatistics2.MasterCharId == 0);
			if (characterBattleStatistics != null)
			{
				return characterBattleStatistics;
			}
		}
		return new CharacterBattleStatistics
		{
			CharId = p2
		};
	}

	public IEnumerable<CharacterBattleStatistics> _0024Bfb(CareerType p1)
	{
		List<CharacterBattleStatistics> list = new List<CharacterBattleStatistics>();
		foreach (KeyValuePair<int, NpcBattleStatistics> npcStatisticsInfo in NpcStatisticsInfos)
		{
			foreach (CharacterBattleStatistics characterBattleStatisticsInfo in npcStatisticsInfo.Value.CharacterBattleStatisticsInfos)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterBattleStatisticsInfo.CharId);
				if (configDataCharacterInfo != null && configDataCharacterInfo.Career == p1)
				{
					list.Add(characterBattleStatisticsInfo);
				}
			}
		}
		return list;
	}
}
