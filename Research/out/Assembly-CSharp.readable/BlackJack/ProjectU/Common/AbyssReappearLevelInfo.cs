using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssReappearLevelInfo
{
	[CompilerGenerated]
	private int _0024uX;

	[CompilerGenerated]
	private int _0024UX;

	[CompilerGenerated]
	private int _0024vX;

	[CompilerGenerated]
	private int _0024VX;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024uX;
		}
		[CompilerGenerated]
		set
		{
			_0024uX = value;
		}
	}

	public int TopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024UX;
		}
		[CompilerGenerated]
		set
		{
			_0024UX = value;
		}
	}

	public int RewardRelatedValue
	{
		[CompilerGenerated]
		get
		{
			return _0024vX;
		}
		[CompilerGenerated]
		set
		{
			_0024vX = value;
		}
	}

	public int ClaimedTopRewardIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024VX;
		}
		[CompilerGenerated]
		set
		{
			_0024VX = value;
		}
	}

	public AbyssReappearLevelInfo(int p1)
	{
		LevelId = p1;
		ClaimedTopRewardIndex = -1;
	}
}
