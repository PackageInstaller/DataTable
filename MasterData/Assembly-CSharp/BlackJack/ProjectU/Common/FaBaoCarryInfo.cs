using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoCarryInfo
{
	[CompilerGenerated]
	private int _0024WEA;

	[CompilerGenerated]
	private List<int> _0024xEA;

	public int CarryId
	{
		[CompilerGenerated]
		get
		{
			return _0024WEA;
		}
		[CompilerGenerated]
		set
		{
			_0024WEA = value;
		}
	}

	public List<int> FaBaoIds
	{
		[CompilerGenerated]
		get
		{
			return _0024xEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xEA = value;
		}
	}

	public FaBaoCarryInfo()
	{
		FaBaoIds = new List<int>();
	}
}
