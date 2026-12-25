using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CampBattleStatistics
{
	[CompilerGenerated]
	private int _0024RaA;

	public Dictionary<int, int> GuardAttackTriggerTimesPerTurn = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024saA;

	public Dictionary<int, int> BuffMaxLayerMap = new Dictionary<int, int>();

	public HashSet<int> PlacedFacilityActorIdSet = new HashSet<int>();

	[CompilerGenerated]
	private int _0024SaA;

	public int MaxSummonActorExistCount
	{
		[CompilerGenerated]
		get
		{
			return _0024RaA;
		}
		[CompilerGenerated]
		set
		{
			_0024RaA = value;
		}
	}

	public int GuardTriggerTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024saA;
		}
		[CompilerGenerated]
		set
		{
			_0024saA = value;
		}
	}

	public int MillingCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024SaA;
		}
		[CompilerGenerated]
		set
		{
			_0024SaA = value;
		}
	}
}
