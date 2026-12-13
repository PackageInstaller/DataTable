using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PeakArenaCharacterSeasonInfo
{
	[CompilerGenerated]
	private int _0024WmA;

	public Dictionary<PACharStatisticSeasonSaveType, int> StatisticDatas = new Dictionary<PACharStatisticSeasonSaveType, int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024WmA;
		}
		[CompilerGenerated]
		set
		{
			_0024WmA = value;
		}
	}

	public PeakArenaCharCategoryType _0024VJb()
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(CharId);
	}

	public int _0024wJb(PeakArenaStaticsQueryType _1)
	{
		return PeakArenaBattleHelper._0024dkb(_0024VJb(), _1, StatisticDatas);
	}
}
