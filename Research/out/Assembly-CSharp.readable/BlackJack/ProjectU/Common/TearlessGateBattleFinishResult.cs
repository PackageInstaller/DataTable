using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleFinishResult
{
	[CompilerGenerated]
	private int _0024sTA;

	[CompilerGenerated]
	private bool _0024STA;

	public List<int> AchievementIds = new List<int>();

	public List<BagItem> RewardItems = new List<BagItem>();

	[CompilerGenerated]
	private int _0024tTA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024sTA;
		}
		[CompilerGenerated]
		set
		{
			_0024sTA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024STA;
		}
		[CompilerGenerated]
		set
		{
			_0024STA = value;
		}
	}

	public int CostFatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024tTA;
		}
		[CompilerGenerated]
		set
		{
			_0024tTA = value;
		}
	}
}
