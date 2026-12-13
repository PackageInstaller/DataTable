using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024dBA;

	[CompilerGenerated]
	private bool _0024DBA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024eBA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024dBA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024DBA;
		}
		[CompilerGenerated]
		set
		{
			_0024DBA = value;
		}
	}

	public Dictionary<int, int> HisTopProps
	{
		[CompilerGenerated]
		get
		{
			return _0024eBA;
		}
	}

	public CTriditionalStyleLevelInfo(int _1)
	{
		_0024dBA = _1;
		_0024eBA = new Dictionary<int, int>();
	}
}
