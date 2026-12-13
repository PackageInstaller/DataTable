using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GameSessionFinishBattleResult
{
	[CompilerGenerated]
	private int _0024ghA;

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> DailyRewards = new List<BagItem>();

	public List<BagItem> TeamPlusRewards = new List<BagItem>();

	public List<BagItem> NoviceSpeedRewards = new List<BagItem>();

	public int ErrorCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ghA;
		}
		[CompilerGenerated]
		set
		{
			_0024ghA = value;
		}
	}
}
