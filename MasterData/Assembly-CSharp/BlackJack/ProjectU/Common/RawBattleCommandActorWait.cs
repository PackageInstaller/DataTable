using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorWait : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024fGA;

	[CompilerGenerated]
	private int _0024FGA;

	[CompilerGenerated]
	private Grid2D _0024gGA;

	[CompilerGenerated]
	private uint _0024GGA;

	[CompilerGenerated]
	private long _0024hGA;

	public int FightStep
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

	public int ActorId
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

	public Grid2D MoveLocation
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

	public uint UsedPublicInputTimeOut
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

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024hGA;
		}
		[CompilerGenerated]
		set
		{
			_0024hGA = value;
		}
	}

	public RawBattleCommandActorWait(ControllerId _1, int _1, int _1, Grid2D _1, uint _1)
		: base(_1, BattleCommandType.Wait)
	{
		FightStep = _1;
		ActorId = _1;
		MoveLocation = _1;
		UsedPublicInputTimeOut = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} ActorId:{ActorId} MoveLocation:{MoveLocation} FightStep:{FightStep}";
	}

	public void _0024Zib(uint _1)
	{
		UsedPublicInputTimeOut = _1;
	}
}
