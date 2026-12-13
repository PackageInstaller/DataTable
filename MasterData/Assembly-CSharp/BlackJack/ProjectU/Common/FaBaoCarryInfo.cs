using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoCarryInfo
{
	[CompilerGenerated]
	private int _0024TEA;

	[CompilerGenerated]
	private List<int> _0024uEA;

	public int CarryId
	{
		[CompilerGenerated]
		get
		{
			return _0024TEA;
		}
		[CompilerGenerated]
		set
		{
			_0024TEA = value;
		}
	}

	public List<int> FaBaoIds
	{
		[CompilerGenerated]
		get
		{
			return _0024uEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uEA = value;
		}
	}

	public FaBaoCarryInfo()
	{
		FaBaoIds = new List<int>();
	}
}
