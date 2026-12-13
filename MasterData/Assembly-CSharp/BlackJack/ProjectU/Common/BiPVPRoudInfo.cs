using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BiPVPRoudInfo
{
	[CompilerGenerated]
	private int _0024Mz;

	[CompilerGenerated]
	private int _0024nz;

	[CompilerGenerated]
	private int _0024Nz;

	[CompilerGenerated]
	private int _0024oz;

	[CompilerGenerated]
	private bool _0024Oz;

	[CompilerGenerated]
	private int _0024pz;

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024Mz;
		}
		[CompilerGenerated]
		set
		{
			_0024Mz = value;
		}
	}

	public int RoundTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nz;
		}
		[CompilerGenerated]
		set
		{
			_0024nz = value;
		}
	}

	public int RoundHurt
	{
		[CompilerGenerated]
		get
		{
			return _0024Nz;
		}
		[CompilerGenerated]
		set
		{
			_0024Nz = value;
		}
	}

	public int RoundDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024oz;
		}
		[CompilerGenerated]
		set
		{
			_0024oz = value;
		}
	}

	public bool AutoFight
	{
		[CompilerGenerated]
		get
		{
			return _0024Oz;
		}
		[CompilerGenerated]
		set
		{
			_0024Oz = value;
		}
	}

	public int AutoTime
	{
		[CompilerGenerated]
		get
		{
			return _0024pz;
		}
		[CompilerGenerated]
		set
		{
			_0024pz = value;
		}
	}

	public Dictionary<string, object> _0024HEb()
	{
		return new Dictionary<string, object>
		{
			["round"] = Round,
			["roundtime"] = RoundTime,
			["roundhurt"] = RoundHurt,
			["rounddamage"] = RoundDamage,
			["autofight"] = (AutoFight ? 1 : 2),
			["autotime"] = AutoTime
		};
	}
}
