using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class PlayerSouShenCardStatistics
{
	[CompilerGenerated]
	private int _0024FaA;

	[CompilerGenerated]
	private int _0024gaA;

	[CompilerGenerated]
	private int _0024GaA;

	[CompilerGenerated]
	private int _0024haA;

	[CompilerGenerated]
	private List<SouShenCardStat> _0024HaA;

	public Dictionary<int, int> TeammateAccBuffTotalLayerMap = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024iaA;

	[CompilerGenerated]
	private int _0024IaA;

	public DamageSourceInfo MonsterRefinerKillSourceInfo = new DamageSourceInfo();

	public Dictionary<int, int> SkillId2Damage = new Dictionary<int, int>();

	[CompilerGenerated]
	private ulong _0024jaA;

	[CompilerGenerated]
	private ulong _0024JaA;

	[CompilerGenerated]
	private int _0024kaA;

	[CompilerGenerated]
	private int _0024KaA;

	[CompilerGenerated]
	private int _0024laA;

	[CompilerGenerated]
	private int _0024LaA;

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024FaA;
		}
		[CompilerGenerated]
		set
		{
			_0024FaA = value;
		}
	}

	public int MonsterRefinerCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024gaA;
		}
		[CompilerGenerated]
		set
		{
			_0024gaA = value;
		}
	}

	public int MonsterRefinerHpPercent
	{
		[CompilerGenerated]
		get
		{
			return _0024GaA;
		}
		[CompilerGenerated]
		set
		{
			_0024GaA = value;
		}
	}

	public int RemainLibCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024haA;
		}
		[CompilerGenerated]
		set
		{
			_0024haA = value;
		}
	}

	public List<SouShenCardStat> CardStats
	{
		[CompilerGenerated]
		get
		{
			return _0024HaA;
		}
		[CompilerGenerated]
		set
		{
			_0024HaA = value;
		}
	}

	public int MaxSummonActorExistCount
	{
		[CompilerGenerated]
		get
		{
			return _0024iaA;
		}
		[CompilerGenerated]
		set
		{
			_0024iaA = value;
		}
	}

	public int PlaceFacilityCount
	{
		[CompilerGenerated]
		get
		{
			return _0024IaA;
		}
		[CompilerGenerated]
		set
		{
			_0024IaA = value;
		}
	}

	public ulong TotalAbsoluteDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024jaA;
		}
		[CompilerGenerated]
		set
		{
			_0024jaA = value;
		}
	}

	public ulong TotalHeal
	{
		[CompilerGenerated]
		get
		{
			return _0024JaA;
		}
		[CompilerGenerated]
		set
		{
			_0024JaA = value;
		}
	}

	public int GuardAttackTriggerTimesOneTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024kaA;
		}
		[CompilerGenerated]
		set
		{
			_0024kaA = value;
		}
	}

	public int CoDefendTriggerTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024KaA;
		}
		[CompilerGenerated]
		set
		{
			_0024KaA = value;
		}
	}

	public int MonsterRefinerSpellUseCount
	{
		[CompilerGenerated]
		get
		{
			return _0024laA;
		}
		[CompilerGenerated]
		set
		{
			_0024laA = value;
		}
	}

	public int MillingCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024LaA;
		}
		[CompilerGenerated]
		set
		{
			_0024LaA = value;
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is PlayerSouShenCardStatistics playerSouShenCardStatistics))
		{
			return false;
		}
		if (MonsterRefinerCharId != playerSouShenCardStatistics.MonsterRefinerCharId)
		{
			return false;
		}
		if (MonsterRefinerHpPercent != playerSouShenCardStatistics.MonsterRefinerHpPercent)
		{
			return false;
		}
		if (RemainLibCardCount != playerSouShenCardStatistics.RemainLibCardCount)
		{
			return false;
		}
		if (MonsterRefinerId != playerSouShenCardStatistics.MonsterRefinerId)
		{
			return false;
		}
		if (MaxSummonActorExistCount != playerSouShenCardStatistics.MaxSummonActorExistCount)
		{
			return false;
		}
		if (PlaceFacilityCount != playerSouShenCardStatistics.PlaceFacilityCount)
		{
			return false;
		}
		if (TotalAbsoluteDamage != playerSouShenCardStatistics.TotalAbsoluteDamage)
		{
			return false;
		}
		if (TotalHeal != playerSouShenCardStatistics.TotalHeal)
		{
			return false;
		}
		if (GuardAttackTriggerTimesOneTurn != playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn)
		{
			return false;
		}
		if (CoDefendTriggerTimes != playerSouShenCardStatistics.CoDefendTriggerTimes)
		{
			return false;
		}
		if (MonsterRefinerSpellUseCount != playerSouShenCardStatistics.MonsterRefinerSpellUseCount)
		{
			return false;
		}
		if (MillingCardCount != playerSouShenCardStatistics.MillingCardCount)
		{
			return false;
		}
		if (CardStats.Count != playerSouShenCardStatistics.CardStats.Count)
		{
			DebugUtility._0024WDb("CardStats length not match, src:{0} dest:{1}", CardStats.Count, playerSouShenCardStatistics.CardStats.Count);
			foreach (SouShenCardStat cardStat in CardStats)
			{
				DebugUtility._0024WDb("src char info:{0}", JsonConvert.SerializeObject(cardStat));
			}
			foreach (SouShenCardStat cardStat2 in playerSouShenCardStatistics.CardStats)
			{
				DebugUtility._0024WDb("dest char info:{0}", JsonConvert.SerializeObject(cardStat2));
			}
			return false;
		}
		foreach (SouShenCardStat cardStat3 in CardStats)
		{
			int cardInstanceId = cardStat3.CardInstanceId;
			SouShenCardStat souShenCardStat = playerSouShenCardStatistics.CardStats.Find((SouShenCardStat souShenCardStat2) => souShenCardStat2.CardInstanceId == cardInstanceId);
			if (souShenCardStat == null)
			{
				DebugUtility._0024WDb("CardStats not match, cardInstanceId={0}", cardInstanceId);
				return false;
			}
			if (!cardStat3.Equals(souShenCardStat))
			{
				DebugUtility._0024WDb("src card info:{0}", JsonConvert.SerializeObject(cardStat3));
				DebugUtility._0024WDb("dest card info:{0}", JsonConvert.SerializeObject(souShenCardStat));
				return false;
			}
		}
		if (!BattleHepler._0024xEb(SkillId2Damage, playerSouShenCardStatistics.SkillId2Damage))
		{
			DebugUtility._0024wDb("SkillId2Damage not match");
			return false;
		}
		if (!BattleHepler._0024xEb(TeammateAccBuffTotalLayerMap, playerSouShenCardStatistics.TeammateAccBuffTotalLayerMap))
		{
			DebugUtility._0024wDb("TeammateAccBuffTotalLayerMap not match");
			return false;
		}
		if (MonsterRefinerKillSourceInfo == null)
		{
			if (playerSouShenCardStatistics.MonsterRefinerKillSourceInfo != null)
			{
				DebugUtility._0024wDb("MonsterRefinerKillSourceInfo not match");
				return false;
			}
		}
		else if (!MonsterRefinerKillSourceInfo.Equals(playerSouShenCardStatistics.MonsterRefinerKillSourceInfo))
		{
			DebugUtility._0024wDb("MonsterRefinerKillSourceInfo not match");
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	public PlayerSouShenCardStatistics()
	{
		CardStats = new List<SouShenCardStat>();
	}
}
