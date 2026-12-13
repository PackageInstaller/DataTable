using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PreviewLevelBattleResult
{
	[CompilerGenerated]
	private int _0024vnA;

	[CompilerGenerated]
	private bool _0024VnA;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> AchievementRewards = new List<BagItem>();

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024vnA;
		}
		[CompilerGenerated]
		set
		{
			_0024vnA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024VnA;
		}
		[CompilerGenerated]
		set
		{
			_0024VnA = value;
		}
	}
}
