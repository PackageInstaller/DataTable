using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.PathFinding;

namespace _0024b;

internal sealed class _0024f
{
	[CompilerGenerated]
	private Dictionary<int, int> _0024Znb = new Dictionary<int, int>();

	[CompilerGenerated]
	private int[] _0024aNb = new int[0];

	[CompilerGenerated]
	private int _0024ANb;

	[CompilerGenerated]
	private Dijkstra _0024bNb;

	public Dictionary<int, int> GridIdToNodeId
	{
		[CompilerGenerated]
		get
		{
			return _0024Znb;
		}
		[CompilerGenerated]
		set
		{
			_0024Znb = value;
		}
	}

	public int[] NodeIdToGridId
	{
		[CompilerGenerated]
		get
		{
			return _0024aNb;
		}
		[CompilerGenerated]
		set
		{
			_0024aNb = value;
		}
	}

	public int StartGridId
	{
		[CompilerGenerated]
		get
		{
			return _0024ANb;
		}
		[CompilerGenerated]
		set
		{
			_0024ANb = value;
		}
	}

	public Dijkstra Pathfinder
	{
		[CompilerGenerated]
		get
		{
			return _0024bNb;
		}
		[CompilerGenerated]
		set
		{
			_0024bNb = value;
		}
	}
}
