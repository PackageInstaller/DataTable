using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGMCmd : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024qhA;

	[CompilerGenerated]
	private string _0024QhA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024qhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024qhA = value;
		}
	}

	public string StrCmd
	{
		[CompilerGenerated]
		get
		{
			return _0024QhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024QhA = value;
		}
	}

	public RawBattleCommandGMCmd(ControllerId p1, int p2, string p3)
		: base(p1, BattleCommandType.GMCmd)
	{
		FightStep = p2;
		StrCmd = p3;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} strCmd:{StrCmd}";
	}
}
