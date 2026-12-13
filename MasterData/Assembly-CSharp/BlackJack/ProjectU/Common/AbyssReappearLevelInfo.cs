using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssReappearLevelInfo
{
	[CompilerGenerated]
	private int _0024DX;

	[CompilerGenerated]
	private int _0024eX;

	[CompilerGenerated]
	private int _0024EX;

	[CompilerGenerated]
	private int _0024fX;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024DX;
		}
		[CompilerGenerated]
		set
		{
			_0024DX = value;
		}
	}

	public int TopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024eX;
		}
		[CompilerGenerated]
		set
		{
			_0024eX = value;
		}
	}

	public int RewardRelatedValue
	{
		[CompilerGenerated]
		get
		{
			return _0024EX;
		}
		[CompilerGenerated]
		set
		{
			_0024EX = value;
		}
	}

	public int ClaimedTopRewardIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024fX;
		}
		[CompilerGenerated]
		set
		{
			_0024fX = value;
		}
	}

	public AbyssReappearLevelInfo(int _1)
	{
		LevelId = _1;
		ClaimedTopRewardIndex = -1;
	}
}
