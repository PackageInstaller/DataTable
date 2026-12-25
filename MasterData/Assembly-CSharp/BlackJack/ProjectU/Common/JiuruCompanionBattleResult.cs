using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruCompanionBattleResult
{
	[CompilerGenerated]
	private int _0024vJA;

	[CompilerGenerated]
	private List<BagItem> _0024VJA;

	[CompilerGenerated]
	private List<int> _0024wJA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024vJA;
		}
		[CompilerGenerated]
		set
		{
			_0024vJA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024VJA;
		}
		[CompilerGenerated]
		set
		{
			_0024VJA = value;
		}
	}

	public List<int> RewardDifficulties
	{
		[CompilerGenerated]
		get
		{
			return _0024wJA;
		}
		[CompilerGenerated]
		set
		{
			_0024wJA = value;
		}
	}
}
