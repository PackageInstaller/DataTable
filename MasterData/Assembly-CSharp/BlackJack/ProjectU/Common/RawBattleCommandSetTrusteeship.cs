using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetTrusteeship : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024HGA;

	public bool IsTrusteeship
	{
		[CompilerGenerated]
		get
		{
			return _0024HGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024HGA = value;
		}
	}

	public RawBattleCommandSetTrusteeship(ControllerId _1, bool _1)
		: base(_1, BattleCommandType.SetTrusteeship)
	{
		IsTrusteeship = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} IsTrusteeship:{IsTrusteeship}";
	}
}
