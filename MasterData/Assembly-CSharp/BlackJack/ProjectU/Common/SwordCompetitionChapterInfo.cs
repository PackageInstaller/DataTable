using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SwordCompetitionChapterInfo
{
	[CompilerGenerated]
	private int _0024MsA;

	public List<int> FinishedPointIds = new List<int>();

	public int ChapterId
	{
		[CompilerGenerated]
		get
		{
			return _0024MsA;
		}
		[CompilerGenerated]
		set
		{
			_0024MsA = value;
		}
	}

	public bool _0024Nmb()
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(ChapterId);
		return configDataSwordCompetitionChapterInfo.SwordCompetitionPointIds.Intersect(FinishedPointIds).Count() == configDataSwordCompetitionChapterInfo.SwordCompetitionPointIds.Count;
	}
}
