using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefencePlayerInfo
{
	[CompilerGenerated]
	private string _0024lqA;

	[CompilerGenerated]
	private bool _0024LqA;

	[CompilerGenerated]
	private int _0024mqA;

	[CompilerGenerated]
	private int _0024MqA;

	[CompilerGenerated]
	private int _0024nqA;

	[CompilerGenerated]
	private int _0024NqA;

	[CompilerGenerated]
	private int _0024oqA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024lqA;
		}
		[CompilerGenerated]
		set
		{
			_0024lqA = value;
		}
	}

	public bool IsRobot
	{
		[CompilerGenerated]
		get
		{
			return _0024LqA;
		}
		[CompilerGenerated]
		set
		{
			_0024LqA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024mqA;
		}
		[CompilerGenerated]
		set
		{
			_0024mqA = value;
		}
	}

	public int ChiefSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024MqA;
		}
		[CompilerGenerated]
		set
		{
			_0024MqA = value;
		}
	}

	public int HomeStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024nqA;
		}
		[CompilerGenerated]
		set
		{
			_0024nqA = value;
		}
	}

	public int PlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024NqA;
		}
		[CompilerGenerated]
		set
		{
			_0024NqA = value;
		}
	}

	public int Force
	{
		[CompilerGenerated]
		get
		{
			return _0024oqA;
		}
		[CompilerGenerated]
		set
		{
			_0024oqA = value;
		}
	}

	public SBSectDefencePlayerInfo _0024ULb()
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
