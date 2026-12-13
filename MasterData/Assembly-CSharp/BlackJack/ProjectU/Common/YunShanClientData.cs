using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanClientData
{
	[CompilerGenerated]
	private int _0024nvA;

	[CompilerGenerated]
	private int _0024NvA;

	public List<int> TeamMemberList = new List<int>();

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024nvA;
		}
		[CompilerGenerated]
		set
		{
			_0024nvA = value;
		}
	}

	public int TeamExp
	{
		[CompilerGenerated]
		get
		{
			return _0024NvA;
		}
		[CompilerGenerated]
		set
		{
			_0024NvA = value;
		}
	}
}
