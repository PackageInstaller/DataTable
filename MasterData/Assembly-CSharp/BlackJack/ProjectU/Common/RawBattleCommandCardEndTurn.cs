using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardEndTurn : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024rGA;

	[CompilerGenerated]
	private int _0024RGA;

	[CompilerGenerated]
	private int _0024sGA;

	[CompilerGenerated]
	private long _0024SGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024rGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rGA = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024RGA;
		}
		[CompilerGenerated]
		set
		{
			_0024RGA = value;
		}
	}

	public int NextTurnInputTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024sGA;
		}
		[CompilerGenerated]
		set
		{
			_0024sGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024SGA;
		}
		[CompilerGenerated]
		set
		{
			_0024SGA = value;
		}
	}

	public RawBattleCommandCardEndTurn(ControllerId _1, int _1, int _1, int _1)
		: base(_1, BattleCommandType.CardEndTurn)
	{
		FightStep = _1;
		TeamId = _1;
		NextTurnInputTimeout = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} TeamId:{TeamId} NextTurnInputTimeout{NextTurnInputTimeout}";
	}
}
