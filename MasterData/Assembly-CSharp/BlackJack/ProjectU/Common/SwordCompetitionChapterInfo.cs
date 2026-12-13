using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SwordCompetitionChapterInfo
{
	[CompilerGenerated]
	private int _0024xSA;

	public List<int> FinishedPointIds = new List<int>();

	public int ChapterId
	{
		[CompilerGenerated]
		get
		{
			return _0024xSA;
		}
		[CompilerGenerated]
		set
		{
			_0024xSA = value;
		}
	}

	public bool _0024rmb()
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(ChapterId);
		return configDataSwordCompetitionChapterInfo.SwordCompetitionPointIds.Intersect(FinishedPointIds).Count() == configDataSwordCompetitionChapterInfo.SwordCompetitionPointIds.Count;
	}
}
