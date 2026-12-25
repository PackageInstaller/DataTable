using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldOperationResultInfo
{
	[CompilerGenerated]
	private int _0024EKA;

	[CompilerGenerated]
	private int _0024fKA;

	[CompilerGenerated]
	private int _0024FKA;

	[CompilerGenerated]
	private List<MajorBattleFieldGridOwnerChangeInfo> _0024gKA = new List<MajorBattleFieldGridOwnerChangeInfo>();

	[CompilerGenerated]
	private List<MajorBattleFieldGridEffectChangeInfo> _0024GKA = new List<MajorBattleFieldGridEffectChangeInfo>();

	[CompilerGenerated]
	private List<int> _0024hKA = new List<int>();

	[CompilerGenerated]
	private List<MajorBattleFieldEnemyChangeInfo> _0024HKA = new List<MajorBattleFieldEnemyChangeInfo>();

	[CompilerGenerated]
	private List<MajorBattleFieldRouteChangeInfo> _0024Sjb = new List<MajorBattleFieldRouteChangeInfo>();

	public int SupplyBefore
	{
		[CompilerGenerated]
		get
		{
			return _0024EKA;
		}
		[CompilerGenerated]
		set
		{
			_0024EKA = value;
		}
	}

	public int SupplyAfter
	{
		[CompilerGenerated]
		get
		{
			return _0024fKA;
		}
		[CompilerGenerated]
		set
		{
			_0024fKA = value;
		}
	}

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024FKA;
		}
		[CompilerGenerated]
		set
		{
			_0024FKA = value;
		}
	}

	public List<MajorBattleFieldGridOwnerChangeInfo> GridOwnerChanges
	{
		[CompilerGenerated]
		get
		{
			return _0024gKA;
		}
		[CompilerGenerated]
		set
		{
			_0024gKA = value;
		}
	}

	public List<MajorBattleFieldGridEffectChangeInfo> GridEffectChanges
	{
		[CompilerGenerated]
		get
		{
			return _0024GKA;
		}
		[CompilerGenerated]
		set
		{
			_0024GKA = value;
		}
	}

	public List<int> TriggeredEventIds
	{
		[CompilerGenerated]
		get
		{
			return _0024hKA;
		}
		[CompilerGenerated]
		set
		{
			_0024hKA = value;
		}
	}

	public List<MajorBattleFieldEnemyChangeInfo> EnemyChanges
	{
		[CompilerGenerated]
		get
		{
			return _0024HKA;
		}
		[CompilerGenerated]
		set
		{
			_0024HKA = value;
		}
	}

	public List<MajorBattleFieldRouteChangeInfo> RouteChanges
	{
		[CompilerGenerated]
		get
		{
			return _0024Sjb;
		}
		[CompilerGenerated]
		set
		{
			_0024Sjb = value;
		}
	}
}
