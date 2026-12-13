using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateLevelInfo
{
	[CompilerGenerated]
	private int _0024XtA;

	[CompilerGenerated]
	private int _0024ytA;

	public TearlessGateGridInfo[,] GridInfos;

	[CompilerGenerated]
	private bool _0024YtA;

	public List<int> BufIds = new List<int>();

	public int LevelConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024XtA;
		}
		[CompilerGenerated]
		set
		{
			_0024XtA = value;
		}
	}

	public int GenConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024ytA;
		}
		[CompilerGenerated]
		set
		{
			_0024ytA = value;
		}
	}

	public bool IsTriggerPerfectExplorationEvent
	{
		[CompilerGenerated]
		get
		{
			return _0024YtA;
		}
		[CompilerGenerated]
		set
		{
			_0024YtA = value;
		}
	}

	public TearlessGateLevelInfo(int _1, int _1, int _1, int _1)
	{
		LevelConfId = _1;
		GenConfId = _1;
		GridInfos = new TearlessGateGridInfo[_1, _1];
	}
}
