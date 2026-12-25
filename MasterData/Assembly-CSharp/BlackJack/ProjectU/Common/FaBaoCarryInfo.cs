using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoCarryInfo
{
	[CompilerGenerated]
	private int _0024OfA;

	[CompilerGenerated]
	private List<int> _0024pfA;

	public int CarryId
	{
		[CompilerGenerated]
		get
		{
			return _0024OfA;
		}
		[CompilerGenerated]
		set
		{
			_0024OfA = value;
		}
	}

	public List<int> FaBaoIds
	{
		[CompilerGenerated]
		get
		{
			return _0024pfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024pfA = value;
		}
	}

	public FaBaoCarryInfo()
	{
		FaBaoIds = new List<int>();
	}
}
