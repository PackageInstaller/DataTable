using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetTrusteeship : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024ChA;

	public bool IsTrusteeship
	{
		[CompilerGenerated]
		get
		{
			return _0024ChA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ChA = value;
		}
	}

	public RawBattleCommandSetTrusteeship(ControllerId p1, bool p2)
		: base(p1, BattleCommandType.SetTrusteeship)
	{
		IsTrusteeship = p2;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} IsTrusteeship:{IsTrusteeship}";
	}
}
