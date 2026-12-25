using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PeakArenaCharacterTotalInfo
{
	[CompilerGenerated]
	private int _0024cNA;

	public Dictionary<PACharStatisticTotalSaveType, int> EliteStatisticDatas = new Dictionary<PACharStatisticTotalSaveType, int>();

	public Dictionary<int, int> EliteTaskRewards = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024CNA;

	public int UnlockBloodTitleId;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024cNA;
		}
		[CompilerGenerated]
		set
		{
			_0024cNA = value;
		}
	}

	public int ElitePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024CNA;
		}
		[CompilerGenerated]
		set
		{
			_0024CNA = value;
		}
	}

	public PeakArenaCharCategoryType _0024gKb()
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(CharId);
	}

	public int _0024GKb(PeakArenaCharEliteTaskType p1)
	{
		return PeakArenaBattleHelper._0024NKb(_0024gKb(), p1, EliteStatisticDatas);
	}
}
