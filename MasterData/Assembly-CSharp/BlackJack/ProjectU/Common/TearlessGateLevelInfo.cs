using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateLevelInfo
{
	[CompilerGenerated]
	private int _0024nSA;

	[CompilerGenerated]
	private int _0024NSA;

	public TearlessGateGridInfo[,] GridInfos;

	[CompilerGenerated]
	private bool _0024oSA;

	public List<int> BufIds = new List<int>();

	public int LevelConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024nSA;
		}
		[CompilerGenerated]
		set
		{
			_0024nSA = value;
		}
	}

	public int GenConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024NSA;
		}
		[CompilerGenerated]
		set
		{
			_0024NSA = value;
		}
	}

	public bool IsTriggerPerfectExplorationEvent
	{
		[CompilerGenerated]
		get
		{
			return _0024oSA;
		}
		[CompilerGenerated]
		set
		{
			_0024oSA = value;
		}
	}

	public TearlessGateLevelInfo(int _1, int _1, int _1, int _1)
	{
		LevelConfId = _1;
		GenConfId = _1;
		GridInfos = new TearlessGateGridInfo[_1, _1];
	}
}
