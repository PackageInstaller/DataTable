using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CampBattleStatistics
{
	[CompilerGenerated]
	private int _0024WZ;

	public Dictionary<int, int> GuardAttackTriggerTimesPerTurn = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024xZ;

	public Dictionary<int, int> BuffMaxLayerMap = new Dictionary<int, int>();

	public HashSet<int> PlacedFacilityActorIdSet = new HashSet<int>();

	[CompilerGenerated]
	private int _0024XZ;

	public int MaxSummonActorExistCount
	{
		[CompilerGenerated]
		get
		{
			return _0024WZ;
		}
		[CompilerGenerated]
		set
		{
			_0024WZ = value;
		}
	}

	public int GuardTriggerTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024xZ;
		}
		[CompilerGenerated]
		set
		{
			_0024xZ = value;
		}
	}

	public int MillingCardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024XZ;
		}
		[CompilerGenerated]
		set
		{
			_0024XZ = value;
		}
	}
}
