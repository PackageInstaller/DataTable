using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGMCmd : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024vGA;

	[CompilerGenerated]
	private string _0024VGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024vGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024vGA = value;
		}
	}

	public string StrCmd
	{
		[CompilerGenerated]
		get
		{
			return _0024VGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024VGA = value;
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
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} strCmd:{StrCmd}";
	}
}
