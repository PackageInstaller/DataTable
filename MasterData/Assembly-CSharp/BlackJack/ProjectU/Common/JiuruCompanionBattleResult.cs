using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruCompanionBattleResult
{
	[CompilerGenerated]
	private int _0024dJA;

	[CompilerGenerated]
	private List<BagItem> _0024DJA;

	[CompilerGenerated]
	private List<int> _0024eJA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024dJA;
		}
		[CompilerGenerated]
		set
		{
			_0024dJA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024DJA;
		}
		[CompilerGenerated]
		set
		{
			_0024DJA = value;
		}
	}

	public List<int> RewardDifficulties
	{
		[CompilerGenerated]
		get
		{
			return _0024eJA;
		}
		[CompilerGenerated]
		set
		{
			_0024eJA = value;
		}
	}
}
