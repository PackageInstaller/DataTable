using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024yBA;

	[CompilerGenerated]
	private bool _0024YBA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024zBA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024yBA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024YBA;
		}
		[CompilerGenerated]
		set
		{
			_0024YBA = value;
		}
	}

	public Dictionary<int, int> HisTopProps
	{
		[CompilerGenerated]
		get
		{
			return _0024zBA;
		}
	}

	public CTriditionalStyleLevelInfo(int p1)
	{
		_0024yBA = p1;
		_0024zBA = new Dictionary<int, int>();
	}
}
