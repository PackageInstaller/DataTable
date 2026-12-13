using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteCSSPlayerInfo
{
	[CompilerGenerated]
	private int _0024VVA;

	[CompilerGenerated]
	private string _0024wVA;

	public Dictionary<int, int> VoteItemInfos = new Dictionary<int, int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024VVA;
		}
		[CompilerGenerated]
		set
		{
			_0024VVA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024wVA;
		}
		[CompilerGenerated]
		set
		{
			_0024wVA = value;
		}
	}
}
