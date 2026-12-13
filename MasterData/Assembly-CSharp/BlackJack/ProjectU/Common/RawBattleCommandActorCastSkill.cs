using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorCastSkill : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024bGA;

	[CompilerGenerated]
	private int _0024BGA;

	[CompilerGenerated]
	private int _0024cGA;

	[CompilerGenerated]
	private Grid2D _0024CGA;

	[CompilerGenerated]
	private Grid2D _0024dGA;

	[CompilerGenerated]
	private Grid2D _0024DGA;

	[CompilerGenerated]
	private uint _0024eGA;

	[CompilerGenerated]
	private long _0024EGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024bGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bGA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024BGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024cGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024cGA = value;
		}
	}

	public Grid2D MoveLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024CGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CGA = value;
		}
	}

	public Grid2D CastLocation1
	{
		[CompilerGenerated]
		get
		{
			return _0024dGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024dGA = value;
		}
	}

	public Grid2D CastLocation2
	{
		[CompilerGenerated]
		get
		{
			return _0024DGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DGA = value;
		}
	}

	public uint UsedPublicInputTimeOut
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

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024EGA;
		}
		[CompilerGenerated]
		set
		{
			_0024EGA = value;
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
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} ActorId:{ActorId} SkillId:{SkillId} MoveLocation:{MoveLocation} CastLocation1:{CastLocation1} CastLocation2:{CastLocation2} FightStep:{FightStep}";
	}

	public void _0024zib(uint _1)
	{
		UsedPublicInputTimeOut = _1;
	}
}
