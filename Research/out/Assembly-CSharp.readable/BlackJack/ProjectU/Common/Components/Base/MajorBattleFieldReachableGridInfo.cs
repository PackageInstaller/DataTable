using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public sealed class MajorBattleFieldReachableGridInfo
{
	[CompilerGenerated]
	private int _0024eNb;

	[CompilerGenerated]
	private Grid2D _0024ENb;

	[CompilerGenerated]
	private int _0024fNb;

	[CompilerGenerated]
	private int _0024FNb;

	[CompilerGenerated]
	private bool _0024gNb;

	public int GridId
	{
		[CompilerGenerated]
		get
		{
			return _0024eNb;
		}
		[CompilerGenerated]
		set
		{
			_0024eNb = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024ENb;
		}
		[CompilerGenerated]
		set
		{
			_0024ENb = value;
		}
	}

	public int PathGridCount
	{
		[CompilerGenerated]
		get
		{
			return _0024fNb;
		}
		[CompilerGenerated]
		set
		{
			_0024fNb = value;
		}
	}

	public int PathCost
	{
		[CompilerGenerated]
		get
		{
			return _0024FNb;
		}
		[CompilerGenerated]
		set
		{
			_0024FNb = value;
		}
	}

	public bool RequiresBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024gNb;
		}
		[CompilerGenerated]
		set
		{
			_0024gNb = value;
		}
	}
}
