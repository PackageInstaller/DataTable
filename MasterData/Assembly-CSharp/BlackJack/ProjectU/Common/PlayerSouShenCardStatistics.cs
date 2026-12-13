using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class PlayerSouShenCardStatistics
{
	[CompilerGenerated]
	private int _0024KZ;

	[CompilerGenerated]
	private int _0024lZ;

	[CompilerGenerated]
	private int _0024LZ;

	[CompilerGenerated]
	private int _0024mZ;

	[CompilerGenerated]
	private List<SouShenCardStat> _0024MZ;

	public Dictionary<int, int> TeammateAccBuffTotalLayerMap = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024nZ;

	[CompilerGenerated]
	private int _0024NZ;

	public DamageSourceInfo MonsterRefinerKillSourceInfo = new DamageSourceInfo();

	public Dictionary<int, int> SkillId2Damage = new Dictionary<int, int>();

	[CompilerGenerated]
	private ulong _0024oZ;

	[CompilerGenerated]
	private ulong _0024OZ;

	[CompilerGenerated]
	private int _0024pZ;

	[CompilerGenerated]
	private int _0024PZ;

	[CompilerGenerated]
	private int _0024qZ;

	[CompilerGenerated]
	private int _0024QZ;

	public int MonsterRefinerId
	{
		[CompilerGenerated]
		get
		{
			return _0024KZ;
		}
		[CompilerGenerated]
		set
		{
			_0024KZ = value;
		}
	}

	public int MonsterRefinerCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024lZ;
		}
		[CompilerGenerated]
		set
		{
			_0024lZ = value;
		}
	}

	public int MonsterRefinerHpPercent
	{
		[CompilerGenerated]
		get
		{
			return _0024LZ;
		}
		[CompilerGenerated]
		set
		{
			_0024LZ = value;
		}
	}

	public int RemainLibCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024mZ;
		}
		[CompilerGenerated]
		set
		{
			_0024mZ = value;
		}
	}

	public List<SouShenCardStat> CardStats
	{
		[CompilerGenerated]
		get
		{
			return _0024MZ;
		}
		[CompilerGenerated]
		set
		{
			_0024MZ = value;
		}
	}

	public int MaxSummonActorExistCount
	{
		[CompilerGenerated]
		get
		{
			return _0024nZ;
		}
		[CompilerGenerated]
		set
		{
			_0024nZ = value;
		}
	}

	public int PlaceFacilityCount
	{
		[CompilerGenerated]
		get
		{
			return _0024NZ;
		}
		[CompilerGenerated]
		set
		{
			_0024NZ = value;
		}
	}

	public ulong TotalAbsoluteDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024oZ;
		}
		[CompilerGenerated]
		set
		{
			_0024oZ = value;
		}
	}

	public ulong TotalHeal
	{
		[CompilerGenerated]
		get
		{
			return _0024OZ;
		}
		[CompilerGenerated]
		set
		{
			_0024OZ = value;
		}
	}

	public int GuardAttackTriggerTimesOneTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024pZ;
		}
		[CompilerGenerated]
		set
		{
			_0024pZ = value;
		}
	}

	public int CoDefendTriggerTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024PZ;
		}
		[CompilerGenerated]
		set
		{
			_0024PZ = value;
		}
	}

	public int MonsterRefinerSpellUseCount
	{
		[CompilerGenerated]
		get
		{
			return _0024qZ;
		}
		[CompilerGenerated]
		set
		{
			_0024qZ = value;
		}
	}

	public int MillingCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024QZ;
		}
		[CompilerGenerated]
		set
		{
			_0024QZ = value;
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is PlayerSouShenCardStatistics playerSouShenCardStatistics))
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
			DebugUtility._0024Pdb("CardStats length not match, src:{0} dest:{1}", CardStats.Count, playerSouShenCardStatistics.CardStats.Count);
			foreach (SouShenCardStat cardStat in CardStats)
			{
				DebugUtility._0024Pdb("src char info:{0}", JsonConvert.SerializeObject(cardStat));
			}
			foreach (SouShenCardStat cardStat2 in playerSouShenCardStatistics.CardStats)
			{
				DebugUtility._0024Pdb("dest char info:{0}", JsonConvert.SerializeObject(cardStat2));
			}
			return false;
		}
		foreach (SouShenCardStat cardStat3 in CardStats)
		{
			int cardInstanceId = cardStat3.CardInstanceId;
			SouShenCardStat souShenCardStat = playerSouShenCardStatistics.CardStats.Find((SouShenCardStat souShenCardStat2) => souShenCardStat2.CardInstanceId == cardInstanceId);
			if (souShenCardStat == null)
			{
				DebugUtility._0024Pdb("CardStats not match, cardInstanceId={0}", cardInstanceId);
				return false;
			}
			if (!cardStat3.Equals(souShenCardStat))
			{
				DebugUtility._0024Pdb("src card info:{0}", JsonConvert.SerializeObject(cardStat3));
				DebugUtility._0024Pdb("dest card info:{0}", JsonConvert.SerializeObject(souShenCardStat));
				return false;
			}
		}
		if (!BattleHepler._0024Peb(SkillId2Damage, playerSouShenCardStatistics.SkillId2Damage))
		{
			DebugUtility._0024pdb("SkillId2Damage not match");
			return false;
		}
		if (!BattleHepler._0024Peb(TeammateAccBuffTotalLayerMap, playerSouShenCardStatistics.TeammateAccBuffTotalLayerMap))
		{
			DebugUtility._0024pdb("TeammateAccBuffTotalLayerMap not match");
			return false;
		}
		if (MonsterRefinerKillSourceInfo == null)
		{
			if (playerSouShenCardStatistics.MonsterRefinerKillSourceInfo != null)
			{
				DebugUtility._0024pdb("MonsterRefinerKillSourceInfo not match");
				return false;
			}
		}
		else if (!MonsterRefinerKillSourceInfo.Equals(playerSouShenCardStatistics.MonsterRefinerKillSourceInfo))
		{
			DebugUtility._0024pdb("MonsterRefinerKillSourceInfo not match");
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
