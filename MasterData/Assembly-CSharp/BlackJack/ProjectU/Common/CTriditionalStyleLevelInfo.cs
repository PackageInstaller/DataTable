using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024gBA;

	[CompilerGenerated]
	private bool _0024GBA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024hBA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024gBA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024GBA;
		}
		[CompilerGenerated]
		set
		{
			_0024GBA = value;
		}
	}

	public Dictionary<int, int> HisTopProps
	{
		[CompilerGenerated]
		get
		{
			return _0024hBA;
		}
	}

	public CTriditionalStyleLevelInfo(int _1)
	{
		_0024gBA = _1;
		_0024hBA = new Dictionary<int, int>();
	}
}
