using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefencePlayerInfo
{
	[CompilerGenerated]
	private string _0024HpA;

	[CompilerGenerated]
	private bool _0024ipA;

	[CompilerGenerated]
	private int _0024IpA;

	[CompilerGenerated]
	private int _0024jpA;

	[CompilerGenerated]
	private int _0024JpA;

	[CompilerGenerated]
	private int _0024kpA;

	[CompilerGenerated]
	private int _0024KpA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024HpA;
		}
		[CompilerGenerated]
		set
		{
			_0024HpA = value;
		}
	}

	public bool IsRobot
	{
		[CompilerGenerated]
		get
		{
			return _0024ipA;
		}
		[CompilerGenerated]
		set
		{
			_0024ipA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024IpA;
		}
		[CompilerGenerated]
		set
		{
			_0024IpA = value;
		}
	}

	public int ChiefSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024jpA;
		}
		[CompilerGenerated]
		set
		{
			_0024jpA = value;
		}
	}

	public int HomeStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024JpA;
		}
		[CompilerGenerated]
		set
		{
			_0024JpA = value;
		}
	}

	public int PlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024kpA;
		}
		[CompilerGenerated]
		set
		{
			_0024kpA = value;
		}
	}

	public int Force
	{
		[CompilerGenerated]
		get
		{
			return _0024KpA;
		}
		[CompilerGenerated]
		set
		{
			_0024KpA = value;
		}
	}

	public SBSectDefencePlayerInfo _0024llb()
	{
		return new SBSectDefencePlayerInfo
		{
			UserId = UserId,
			IsRobot = IsRobot,
			ChiefId = ChiefId,
			ChiefSkinId = ChiefSkinId,
			HomeStyleId = HomeStyleId,
			PlaqueStyleId = PlaqueStyleId,
			Force = Force
		};
	}
}
