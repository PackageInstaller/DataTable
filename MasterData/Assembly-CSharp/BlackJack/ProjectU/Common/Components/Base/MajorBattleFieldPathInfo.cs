using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public sealed class MajorBattleFieldPathInfo
{
	[CompilerGenerated]
	private List<int> _0024BNb = new List<int>();

	[CompilerGenerated]
	private List<Grid2D> _0024cNb = new List<Grid2D>();

	[CompilerGenerated]
	private int _0024CNb;

	[CompilerGenerated]
	private int _0024dNb;

	[CompilerGenerated]
	private bool _0024DNb;

	public List<int> PathGridIds
	{
		[CompilerGenerated]
		get
		{
			return _0024BNb;
		}
		[CompilerGenerated]
		set
		{
			_0024BNb = value;
		}
	}

	public List<Grid2D> PathLocations
	{
		[CompilerGenerated]
		get
		{
			return _0024cNb;
		}
		[CompilerGenerated]
		set
		{
			_0024cNb = value;
		}
	}

	public int PathGridCount
	{
		[CompilerGenerated]
		get
		{
			return _0024CNb;
		}
		[CompilerGenerated]
		set
		{
			_0024CNb = value;
		}
	}

	public int PathCost
	{
		[CompilerGenerated]
		get
		{
			return _0024dNb;
		}
		[CompilerGenerated]
		set
		{
			_0024dNb = value;
		}
	}

	public bool RequiresBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024DNb;
		}
		[CompilerGenerated]
		set
		{
			_0024DNb = value;
		}
	}
}
