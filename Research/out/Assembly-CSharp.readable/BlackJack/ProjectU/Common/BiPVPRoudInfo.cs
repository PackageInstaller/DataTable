using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BiPVPRoudInfo
{
	[CompilerGenerated]
	private int _0024EZ;

	[CompilerGenerated]
	private int _0024fZ;

	[CompilerGenerated]
	private int _0024FZ;

	[CompilerGenerated]
	private int _0024gZ;

	[CompilerGenerated]
	private bool _0024GZ;

	[CompilerGenerated]
	private int _0024hZ;

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024EZ;
		}
		[CompilerGenerated]
		set
		{
			_0024EZ = value;
		}
	}

	public int RoundTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fZ;
		}
		[CompilerGenerated]
		set
		{
			_0024fZ = value;
		}
	}

	public int RoundHurt
	{
		[CompilerGenerated]
		get
		{
			return _0024FZ;
		}
		[CompilerGenerated]
		set
		{
			_0024FZ = value;
		}
	}

	public int RoundDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024gZ;
		}
		[CompilerGenerated]
		set
		{
			_0024gZ = value;
		}
	}

	public bool AutoFight
	{
		[CompilerGenerated]
		get
		{
			return _0024GZ;
		}
		[CompilerGenerated]
		set
		{
			_0024GZ = value;
		}
	}

	public int AutoTime
	{
		[CompilerGenerated]
		get
		{
			return _0024hZ;
		}
		[CompilerGenerated]
		set
		{
			_0024hZ = value;
		}
	}

	public Dictionary<string, object> _0024Nfb()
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
