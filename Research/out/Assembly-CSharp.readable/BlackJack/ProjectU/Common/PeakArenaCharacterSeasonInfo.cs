using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PeakArenaCharacterSeasonInfo
{
	[CompilerGenerated]
	private int _0024aNA;

	public Dictionary<PACharStatisticSeasonSaveType, int> StatisticDatas = new Dictionary<PACharStatisticSeasonSaveType, int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024aNA;
		}
		[CompilerGenerated]
		set
		{
			_0024aNA = value;
		}
	}

	public PeakArenaCharCategoryType _0024fKb()
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(CharId);
	}

	public int _0024FKb(PeakArenaStaticsQueryType p1)
	{
		return PeakArenaBattleHelper._0024MKb(_0024fKb(), p1, StatisticDatas);
	}
}
