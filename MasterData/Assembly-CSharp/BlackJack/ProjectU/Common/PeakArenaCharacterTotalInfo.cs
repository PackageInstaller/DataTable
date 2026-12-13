using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PeakArenaCharacterTotalInfo
{
	[CompilerGenerated]
	private int _0024YmA;

	public Dictionary<PACharStatisticTotalSaveType, int> EliteStatisticDatas = new Dictionary<PACharStatisticTotalSaveType, int>();

	public Dictionary<int, int> EliteTaskRewards = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024zmA;

	public int UnlockBloodTitleId;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024YmA;
		}
		[CompilerGenerated]
		set
		{
			_0024YmA = value;
		}
	}

	public int ElitePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024zmA;
		}
		[CompilerGenerated]
		set
		{
			_0024zmA = value;
		}
	}

	public PeakArenaCharCategoryType _0024WJb()
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(CharId);
	}

	public int _0024xJb(PeakArenaCharEliteTaskType _1)
	{
		return PeakArenaBattleHelper._0024ekb(_0024WJb(), _1, EliteStatisticDatas);
	}
}
