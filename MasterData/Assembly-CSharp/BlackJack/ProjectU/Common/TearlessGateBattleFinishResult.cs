using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleFinishResult
{
	[CompilerGenerated]
	private int _0024OSA;

	[CompilerGenerated]
	private bool _0024pSA;

	public List<int> AchievementIds = new List<int>();

	public List<BagItem> RewardItems = new List<BagItem>();

	[CompilerGenerated]
	private int _0024PSA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024OSA;
		}
		[CompilerGenerated]
		set
		{
			_0024OSA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024pSA;
		}
		[CompilerGenerated]
		set
		{
			_0024pSA = value;
		}
	}

	public int CostFatigueValue
	{
		[CompilerGenerated]
		get
		{
			return _0024PSA;
		}
		[CompilerGenerated]
		set
		{
			_0024PSA = value;
		}
	}
}
