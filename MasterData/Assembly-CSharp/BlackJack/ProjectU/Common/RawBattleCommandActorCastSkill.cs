using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorCastSkill : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024eGA;

	[CompilerGenerated]
	private int _0024EGA;

	[CompilerGenerated]
	private int _0024fGA;

	[CompilerGenerated]
	private Grid2D _0024FGA;

	[CompilerGenerated]
	private Grid2D _0024gGA;

	[CompilerGenerated]
	private Grid2D _0024GGA;

	[CompilerGenerated]
	private uint _0024hGA;

	[CompilerGenerated]
	private long _0024HGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024eGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024eGA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024EGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024EGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024fGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024fGA = value;
		}
	}

	public Grid2D MoveLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024FGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024FGA = value;
		}
	}

	public Grid2D CastLocation1
	{
		[CompilerGenerated]
		get
		{
			return _0024gGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024gGA = value;
		}
	}

	public Grid2D CastLocation2
	{
		[CompilerGenerated]
		get
		{
			return _0024GGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024GGA = value;
		}
	}

	public uint UsedPublicInputTimeOut
	{
		[CompilerGenerated]
		get
		{
			return _0024hGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024hGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024HGA;
		}
		[CompilerGenerated]
		set
		{
			_0024HGA = value;
		}
	}

	public RawBattleCommandActorCastSkill(ControllerId _1, int _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, uint _1)
		: base(_1, BattleCommandType.CastSkill)
	{
		FightStep = _1;
		ActorId = _1;
		SkillId = _1;
		MoveLocation = _1;
		CastLocation1 = _1;
		CastLocation2 = _1;
		UsedPublicInputTimeOut = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} ActorId:{ActorId} SkillId:{SkillId} MoveLocation:{MoveLocation} CastLocation1:{CastLocation1} CastLocation2:{CastLocation2} FightStep:{FightStep}";
	}

	public void _0024BIb(uint _1)
	{
		UsedPublicInputTimeOut = _1;
	}
}
