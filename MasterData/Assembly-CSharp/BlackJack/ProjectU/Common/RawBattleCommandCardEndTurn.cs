using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardEndTurn : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024uGA;

	[CompilerGenerated]
	private int _0024UGA;

	[CompilerGenerated]
	private int _0024vGA;

	[CompilerGenerated]
	private long _0024VGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024uGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uGA = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024UGA;
		}
		[CompilerGenerated]
		set
		{
			_0024UGA = value;
		}
	}

	public int NextTurnInputTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024vGA;
		}
		[CompilerGenerated]
		set
		{
			_0024vGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024VGA;
		}
		[CompilerGenerated]
		set
		{
			_0024VGA = value;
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
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} TeamId:{TeamId} NextTurnInputTimeout{NextTurnInputTimeout}";
	}
}
