using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruCompanionBattleResult
{
	[CompilerGenerated]
	private int _0024aJA;

	[CompilerGenerated]
	private List<BagItem> _0024AJA;

	[CompilerGenerated]
	private List<int> _0024bJA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024aJA;
		}
		[CompilerGenerated]
		set
		{
			_0024aJA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024AJA;
		}
		[CompilerGenerated]
		set
		{
			_0024AJA = value;
		}
	}

	public List<int> RewardDifficulties
	{
		[CompilerGenerated]
		get
		{
			return _0024bJA;
		}
		[CompilerGenerated]
		set
		{
			_0024bJA = value;
		}
	}
}
