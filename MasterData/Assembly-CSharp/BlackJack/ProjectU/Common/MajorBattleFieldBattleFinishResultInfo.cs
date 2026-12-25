using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldBattleFinishResultInfo
{
	[CompilerGenerated]
	private int _0024PKA;

	[CompilerGenerated]
	private int _0024qKA;

	[CompilerGenerated]
	private MajorBattleFieldOperationResultInfo _0024QKA;

	[CompilerGenerated]
	private List<int> _0024rKA = new List<int>();

	[CompilerGenerated]
	private int _0024RKA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024nnb = new Dictionary<int, int>();

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024PKA;
		}
		[CompilerGenerated]
		set
		{
			_0024PKA = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024qKA;
		}
		[CompilerGenerated]
		set
		{
			_0024qKA = value;
		}
	}

	public MajorBattleFieldOperationResultInfo Changes
	{
		[CompilerGenerated]
		get
		{
			return _0024QKA;
		}
		[CompilerGenerated]
		set
		{
			_0024QKA = value;
		}
	}

	public List<int> CompletedAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024rKA;
		}
		[CompilerGenerated]
		set
		{
			_0024rKA = value;
		}
	}

	public int BattleSupplyDelta
	{
		[CompilerGenerated]
		get
		{
			return _0024RKA;
		}
		[CompilerGenerated]
		set
		{
			_0024RKA = value;
		}
	}

	public Dictionary<int, int> CharHpRemainPercent
	{
		[CompilerGenerated]
		get
		{
			return _0024nnb;
		}
		[CompilerGenerated]
		set
		{
			_0024nnb = value;
		}
	}
}
