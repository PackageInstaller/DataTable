using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorWait : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024ahA;

	[CompilerGenerated]
	private int _0024AhA;

	[CompilerGenerated]
	private Grid2D _0024bhA;

	[CompilerGenerated]
	private uint _0024BhA;

	[CompilerGenerated]
	private long _0024chA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024ahA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ahA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024AhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024AhA = value;
		}
	}

	public Grid2D MoveLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024bhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bhA = value;
		}
	}

	public uint UsedPublicInputTimeOut
	{
		[CompilerGenerated]
		get
		{
			return _0024BhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BhA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024chA;
		}
		[CompilerGenerated]
		set
		{
			_0024chA = value;
		}
	}

	public RawBattleCommandActorWait(ControllerId p1, int p2, int p3, Grid2D p4, uint p5)
		: base(p1, BattleCommandType.Wait)
	{
		FightStep = p2;
		ActorId = p3;
		MoveLocation = p4;
		UsedPublicInputTimeOut = p5;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} ActorId:{ActorId} MoveLocation:{MoveLocation} FightStep:{FightStep}";
	}

	public void _0024ijb(uint p1)
	{
		UsedPublicInputTimeOut = p1;
	}
}
