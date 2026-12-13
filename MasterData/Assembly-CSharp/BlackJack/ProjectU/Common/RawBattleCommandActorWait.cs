using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorWait : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024iGA;

	[CompilerGenerated]
	private int _0024IGA;

	[CompilerGenerated]
	private Grid2D _0024jGA;

	[CompilerGenerated]
	private uint _0024JGA;

	[CompilerGenerated]
	private long _0024kGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024iGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024iGA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024IGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024IGA = value;
		}
	}

	public Grid2D MoveLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024jGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024jGA = value;
		}
	}

	public uint UsedPublicInputTimeOut
	{
		[CompilerGenerated]
		get
		{
			return _0024JGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024JGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kGA;
		}
		[CompilerGenerated]
		set
		{
			_0024kGA = value;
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
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} ActorId:{ActorId} MoveLocation:{MoveLocation} FightStep:{FightStep}";
	}

	public void _0024cIb(uint _1)
	{
		UsedPublicInputTimeOut = _1;
	}
}
