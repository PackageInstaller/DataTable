using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteCSSPlayerInfo
{
	[CompilerGenerated]
	private int _0024EuA;

	[CompilerGenerated]
	private string _0024fuA;

	public Dictionary<int, int> VoteItemInfos = new Dictionary<int, int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024EuA;
		}
		[CompilerGenerated]
		set
		{
			_0024EuA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024fuA;
		}
		[CompilerGenerated]
		set
		{
			_0024fuA = value;
		}
	}
}
