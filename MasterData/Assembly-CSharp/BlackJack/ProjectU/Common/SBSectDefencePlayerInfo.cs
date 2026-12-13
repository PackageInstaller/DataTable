using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefencePlayerInfo
{
	[CompilerGenerated]
	private string _0024sPA;

	[CompilerGenerated]
	private bool _0024SPA;

	[CompilerGenerated]
	private int _0024tPA;

	[CompilerGenerated]
	private int _0024TPA;

	[CompilerGenerated]
	private int _0024uPA;

	[CompilerGenerated]
	private int _0024UPA;

	[CompilerGenerated]
	private int _0024vPA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024sPA;
		}
		[CompilerGenerated]
		set
		{
			_0024sPA = value;
		}
	}

	public bool IsRobot
	{
		[CompilerGenerated]
		get
		{
			return _0024SPA;
		}
		[CompilerGenerated]
		set
		{
			_0024SPA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024tPA;
		}
		[CompilerGenerated]
		set
		{
			_0024tPA = value;
		}
	}

	public int ChiefSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024TPA;
		}
		[CompilerGenerated]
		set
		{
			_0024TPA = value;
		}
	}

	public int HomeStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024uPA;
		}
		[CompilerGenerated]
		set
		{
			_0024uPA = value;
		}
	}

	public int PlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024UPA;
		}
		[CompilerGenerated]
		set
		{
			_0024UPA = value;
		}
	}

	public int Force
	{
		[CompilerGenerated]
		get
		{
			return _0024vPA;
		}
		[CompilerGenerated]
		set
		{
			_0024vPA = value;
		}
	}

	public SBSectDefencePlayerInfo _0024Olb()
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
