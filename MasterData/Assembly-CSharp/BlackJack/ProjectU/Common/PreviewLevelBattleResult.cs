using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PreviewLevelBattleResult
{
	[CompilerGenerated]
	private int _0024FoA;

	[CompilerGenerated]
	private bool _0024goA;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> AchievementRewards = new List<BagItem>();

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024FoA;
		}
		[CompilerGenerated]
		set
		{
			_0024FoA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024goA;
		}
		[CompilerGenerated]
		set
		{
			_0024goA = value;
		}
	}
}
