using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardEndTurn : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024mhA;

	[CompilerGenerated]
	private int _0024MhA;

	[CompilerGenerated]
	private int _0024nhA;

	[CompilerGenerated]
	private long _0024NhA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024mhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024mhA = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024MhA;
		}
		[CompilerGenerated]
		set
		{
			_0024MhA = value;
		}
	}

	public int NextTurnInputTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024nhA;
		}
		[CompilerGenerated]
		set
		{
			_0024nhA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024NhA;
		}
		[CompilerGenerated]
		set
		{
			_0024NhA = value;
		}
	}

	public RawBattleCommandCardEndTurn(ControllerId p1, int p2, int p3, int p4)
		: base(p1, BattleCommandType.CardEndTurn)
	{
		FightStep = p2;
		TeamId = p3;
		NextTurnInputTimeout = p4;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} TeamId:{TeamId} NextTurnInputTimeout{NextTurnInputTimeout}";
	}
}
