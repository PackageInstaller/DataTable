using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CampBattleStatistics
{
	[CompilerGenerated]
	private int _0024ZZ;

	public Dictionary<int, int> GuardAttackTriggerTimesPerTurn = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024aaA;

	public Dictionary<int, int> BuffMaxLayerMap = new Dictionary<int, int>();

	public HashSet<int> PlacedFacilityActorIdSet = new HashSet<int>();

	[CompilerGenerated]
	private int _0024AaA;

	public int MaxSummonActorExistCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ZZ;
		}
		[CompilerGenerated]
		set
		{
			_0024ZZ = value;
		}
	}

	public int GuardTriggerTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024aaA;
		}
		[CompilerGenerated]
		set
		{
			_0024aaA = value;
		}
	}

	public int MillingCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024AaA;
		}
		[CompilerGenerated]
		set
		{
			_0024AaA = value;
		}
	}
}
