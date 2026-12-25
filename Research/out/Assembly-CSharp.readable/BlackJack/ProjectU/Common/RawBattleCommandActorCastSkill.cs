using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorCastSkill : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024wGA;

	[CompilerGenerated]
	private int _0024WGA;

	[CompilerGenerated]
	private int _0024xGA;

	[CompilerGenerated]
	private Grid2D _0024XGA;

	[CompilerGenerated]
	private Grid2D _0024yGA;

	[CompilerGenerated]
	private Grid2D _0024YGA;

	[CompilerGenerated]
	private uint _0024zGA;

	[CompilerGenerated]
	private long _0024ZGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024wGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wGA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024WGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024xGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xGA = value;
		}
	}

	public Grid2D MoveLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024XGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XGA = value;
		}
	}

	public Grid2D CastLocation1
	{
		[CompilerGenerated]
		get
		{
			return _0024yGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024yGA = value;
		}
	}

	public Grid2D CastLocation2
	{
		[CompilerGenerated]
		get
		{
			return _0024YGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YGA = value;
		}
	}

	public uint UsedPublicInputTimeOut
	{
		[CompilerGenerated]
		get
		{
			return _0024zGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ZGA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZGA = value;
		}
	}

	public RawBattleCommandActorCastSkill(ControllerId p1, int p2, int p3, int p4, Grid2D p5, Grid2D p6, Grid2D p7, uint p8)
		: base(p1, BattleCommandType.CastSkill)
	{
		FightStep = p2;
		ActorId = p3;
		SkillId = p4;
		MoveLocation = p5;
		CastLocation1 = p6;
		CastLocation2 = p7;
		UsedPublicInputTimeOut = p8;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} ActorId:{ActorId} SkillId:{SkillId} MoveLocation:{MoveLocation} CastLocation1:{CastLocation1} CastLocation2:{CastLocation2} FightStep:{FightStep}";
	}

	public void _0024Hjb(uint p1)
	{
		UsedPublicInputTimeOut = p1;
	}
}
