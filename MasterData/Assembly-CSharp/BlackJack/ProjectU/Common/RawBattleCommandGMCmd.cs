using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGMCmd : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024yGA;

	[CompilerGenerated]
	private string _0024YGA;

	public int FightStep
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

	public string StrCmd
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

	public RawBattleCommandGMCmd(ControllerId _1, int _1, string _1)
		: base(_1, BattleCommandType.GMCmd)
	{
		FightStep = _1;
		StrCmd = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} strCmd:{StrCmd}";
	}
}
