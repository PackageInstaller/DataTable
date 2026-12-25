using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateLevelInfo
{
	[CompilerGenerated]
	private int _0024QTA;

	[CompilerGenerated]
	private int _0024rTA;

	public TearlessGateGridInfo[,] GridInfos;

	[CompilerGenerated]
	private bool _0024RTA;

	public List<int> BufIds = new List<int>();

	public int LevelConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024QTA;
		}
		[CompilerGenerated]
		set
		{
			_0024QTA = value;
		}
	}

	public int GenConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024rTA;
		}
		[CompilerGenerated]
		set
		{
			_0024rTA = value;
		}
	}

	public bool IsTriggerPerfectExplorationEvent
	{
		[CompilerGenerated]
		get
		{
			return _0024RTA;
		}
		[CompilerGenerated]
		set
		{
			_0024RTA = value;
		}
	}

	public TearlessGateLevelInfo(int p1, int p2, int p3, int p4)
	{
		LevelConfId = p1;
		GenConfId = p2;
		GridInfos = new TearlessGateGridInfo[p3, p4];
	}
}
