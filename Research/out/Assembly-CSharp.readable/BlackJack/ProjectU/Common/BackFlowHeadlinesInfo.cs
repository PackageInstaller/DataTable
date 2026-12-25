using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BackFlowHeadlinesInfo
{
	[CompilerGenerated]
	private int _0024Nz;

	public List<int> ItemIds = new List<int>();

	public List<int> ReceivedRewardItemIds = new List<int>();

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024Nz;
		}
		[CompilerGenerated]
		set
		{
			_0024Nz = value;
		}
	}
}
