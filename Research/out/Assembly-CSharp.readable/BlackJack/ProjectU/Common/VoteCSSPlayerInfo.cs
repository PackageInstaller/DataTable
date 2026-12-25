using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteCSSPlayerInfo
{
	[CompilerGenerated]
	private int _0024rwA;

	[CompilerGenerated]
	private string _0024RwA;

	public Dictionary<int, int> VoteItemInfos = new Dictionary<int, int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024rwA;
		}
		[CompilerGenerated]
		set
		{
			_0024rwA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024RwA;
		}
		[CompilerGenerated]
		set
		{
			_0024RwA = value;
		}
	}
}
