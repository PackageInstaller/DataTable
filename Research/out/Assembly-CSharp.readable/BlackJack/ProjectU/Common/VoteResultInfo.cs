using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteResultInfo
{
	[CompilerGenerated]
	private int _0024twA;

	public Dictionary<int, int> Options = new Dictionary<int, int>();

	public int VoteId
	{
		[CompilerGenerated]
		get
		{
			return _0024twA;
		}
		[CompilerGenerated]
		set
		{
			_0024twA = value;
		}
	}
}
