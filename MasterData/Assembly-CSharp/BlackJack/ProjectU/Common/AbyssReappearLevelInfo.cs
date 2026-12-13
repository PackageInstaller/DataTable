using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssReappearLevelInfo
{
	[CompilerGenerated]
	private int _0024AX;

	[CompilerGenerated]
	private int _0024bX;

	[CompilerGenerated]
	private int _0024BX;

	[CompilerGenerated]
	private int _0024cX;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024AX;
		}
		[CompilerGenerated]
		set
		{
			_0024AX = value;
		}
	}

	public int TopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024bX;
		}
		[CompilerGenerated]
		set
		{
			_0024bX = value;
		}
	}

	public int RewardRelatedValue
	{
		[CompilerGenerated]
		get
		{
			return _0024BX;
		}
		[CompilerGenerated]
		set
		{
			_0024BX = value;
		}
	}

	public int ClaimedTopRewardIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024cX;
		}
		[CompilerGenerated]
		set
		{
			_0024cX = value;
		}
	}

	public AbyssReappearLevelInfo(int _1)
	{
		LevelId = _1;
		ClaimedTopRewardIndex = -1;
	}
}
