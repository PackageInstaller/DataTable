using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class NoviceSpeedInfo
{
	[CompilerGenerated]
	private NoviceSpeedBuffInfo _0024ilA;

	public List<int> HistoryBuffIds = new List<int>();

	public NoviceSpeedBuffInfo CurrBuffInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ilA;
		}
		[CompilerGenerated]
		set
		{
			_0024ilA = value;
		}
	}
}
