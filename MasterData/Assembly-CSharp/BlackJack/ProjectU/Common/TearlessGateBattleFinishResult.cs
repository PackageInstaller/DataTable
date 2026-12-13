using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleFinishResult
{
	[CompilerGenerated]
	private int _0024ztA;

	[CompilerGenerated]
	private bool _0024ZtA;

	public List<int> AchievementIds = new List<int>();

	public List<BagItem> RewardItems = new List<BagItem>();

	[CompilerGenerated]
	private int _0024aTA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ztA;
		}
		[CompilerGenerated]
		set
		{
			_0024ztA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024ZtA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZtA = value;
		}
	}

	public int CostFatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024aTA;
		}
		[CompilerGenerated]
		set
		{
			_0024aTA = value;
		}
	}
}
