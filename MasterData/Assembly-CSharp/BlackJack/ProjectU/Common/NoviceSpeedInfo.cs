using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class NoviceSpeedInfo
{
	[CompilerGenerated]
	private NoviceSpeedBuffInfo _0024EkA;

	public List<int> HistoryBuffIds = new List<int>();

	public NoviceSpeedBuffInfo CurrBuffInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024EkA;
		}
		[CompilerGenerated]
		set
		{
			_0024EkA = value;
		}
	}
}
