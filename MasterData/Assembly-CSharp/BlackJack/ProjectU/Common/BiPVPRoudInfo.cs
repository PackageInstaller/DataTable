using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BiPVPRoudInfo
{
	[CompilerGenerated]
	private int _0024Jz;

	[CompilerGenerated]
	private int _0024kz;

	[CompilerGenerated]
	private int _0024Kz;

	[CompilerGenerated]
	private int _0024lz;

	[CompilerGenerated]
	private bool _0024Lz;

	[CompilerGenerated]
	private int _0024mz;

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024Jz;
		}
		[CompilerGenerated]
		set
		{
			_0024Jz = value;
		}
	}

	public int RoundTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kz;
		}
		[CompilerGenerated]
		set
		{
			_0024kz = value;
		}
	}

	public int RoundHurt
	{
		[CompilerGenerated]
		get
		{
			return _0024Kz;
		}
		[CompilerGenerated]
		set
		{
			_0024Kz = value;
		}
	}

	public int RoundDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024lz;
		}
		[CompilerGenerated]
		set
		{
			_0024lz = value;
		}
	}

	public bool AutoFight
	{
		[CompilerGenerated]
		get
		{
			return _0024Lz;
		}
		[CompilerGenerated]
		set
		{
			_0024Lz = value;
		}
	}

	public int AutoTime
	{
		[CompilerGenerated]
		get
		{
			return _0024mz;
		}
		[CompilerGenerated]
		set
		{
			_0024mz = value;
		}
	}

	public Dictionary<string, object> _0024gEb()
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
