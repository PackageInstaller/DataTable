using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PeakArenaCharacterSeasonInfo
{
	[CompilerGenerated]
	private int _0024hnA;

	public Dictionary<PACharStatisticSeasonSaveType, int> StatisticDatas = new Dictionary<PACharStatisticSeasonSaveType, int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024hnA;
		}
		[CompilerGenerated]
		set
		{
			_0024hnA = value;
		}
	}

	public PeakArenaCharCategoryType _0024zJb()
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(CharId);
	}

	public int _0024ZJb(PeakArenaStaticsQueryType _1)
	{
		return PeakArenaBattleHelper._0024Gkb(_0024zJb(), _1, StatisticDatas);
	}
}
