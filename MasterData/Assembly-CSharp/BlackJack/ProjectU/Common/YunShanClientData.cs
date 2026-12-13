using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanClientData
{
	[CompilerGenerated]
	private int _0024exA;

	[CompilerGenerated]
	private int _0024ExA;

	public List<int> TeamMemberList = new List<int>();

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024exA;
		}
		[CompilerGenerated]
		set
		{
			_0024exA = value;
		}
	}

	public int TeamExp
	{
		[CompilerGenerated]
		get
		{
			return _0024ExA;
		}
		[CompilerGenerated]
		set
		{
			_0024ExA = value;
		}
	}
}
