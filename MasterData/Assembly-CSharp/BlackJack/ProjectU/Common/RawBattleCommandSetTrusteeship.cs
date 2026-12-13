using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetTrusteeship : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024KGA;

	public bool IsTrusteeship
	{
		[CompilerGenerated]
		get
		{
			return _0024KGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024KGA = value;
		}
	}

	public RawBattleCommandSetTrusteeship(ControllerId _1, bool _1)
		: base(_1, BattleCommandType.SetTrusteeship)
	{
		IsTrusteeship = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} IsTrusteeship:{IsTrusteeship}";
	}
}
