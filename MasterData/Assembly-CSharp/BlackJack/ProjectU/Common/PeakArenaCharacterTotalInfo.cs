using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PeakArenaCharacterTotalInfo
{
	[CompilerGenerated]
	private int _0024jnA;

	public Dictionary<PACharStatisticTotalSaveType, int> EliteStatisticDatas = new Dictionary<PACharStatisticTotalSaveType, int>();

	public Dictionary<int, int> EliteTaskRewards = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024JnA;

	public int UnlockBloodTitleId;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024jnA;
		}
		[CompilerGenerated]
		set
		{
			_0024jnA = value;
		}
	}

	public int ElitePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024JnA;
		}
		[CompilerGenerated]
		set
		{
			_0024JnA = value;
		}
	}

	public PeakArenaCharCategoryType _0024akb()
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(CharId);
	}

	public int _0024Akb(PeakArenaCharEliteTaskType _1)
	{
		return PeakArenaBattleHelper._0024Hkb(_0024akb(), _1, EliteStatisticDatas);
	}
}
