using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanClientData
{
	[CompilerGenerated]
	private int _0024ZxA;

	[CompilerGenerated]
	private int _0024aXA;

	public List<int> TeamMemberList = new List<int>();

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ZxA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZxA = value;
		}
	}

	public int TeamExp
	{
		[CompilerGenerated]
		get
		{
			return _0024aXA;
		}
		[CompilerGenerated]
		set
		{
			_0024aXA = value;
		}
	}
}
