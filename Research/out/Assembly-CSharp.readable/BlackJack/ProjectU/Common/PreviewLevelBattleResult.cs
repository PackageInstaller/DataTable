using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PreviewLevelBattleResult
{
	[CompilerGenerated]
	private int _0024YoA;

	[CompilerGenerated]
	private bool _0024zoA;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> AchievementRewards = new List<BagItem>();

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024YoA;
		}
		[CompilerGenerated]
		set
		{
			_0024YoA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024zoA;
		}
		[CompilerGenerated]
		set
		{
			_0024zoA = value;
		}
	}
}
