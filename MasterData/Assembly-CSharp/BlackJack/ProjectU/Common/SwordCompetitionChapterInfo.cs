using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SwordCompetitionChapterInfo
{
	[CompilerGenerated]
	private int _0024qtA;

	public List<int> FinishedPointIds = new List<int>();

	public int ChapterId
	{
		[CompilerGenerated]
		get
		{
			return _0024qtA;
		}
		[CompilerGenerated]
		set
		{
			_0024qtA = value;
		}
	}

	public bool _0024xMb()
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(ChapterId);
		return configDataSwordCompetitionChapterInfo.SwordCompetitionPointIds.Intersect(FinishedPointIds).Count() == configDataSwordCompetitionChapterInfo.SwordCompetitionPointIds.Count;
	}
}
