using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardCastMonsterRefinerSpell : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024tGA;

	[CompilerGenerated]
	private Grid2D _0024TGA;

	[CompilerGenerated]
	private Grid2D _0024uGA;

	[CompilerGenerated]
	private int _0024UGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024tGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024tGA = value;
		}
	}

	public Grid2D Pos1
	{
		[CompilerGenerated]
		get
		{
			return _0024TGA;
		}
		[CompilerGenerated]
		set
		{
			_0024TGA = value;
		}
	}

	public Grid2D Pos2
	{
		[CompilerGenerated]
		get
		{
			return _0024uGA;
		}
		[CompilerGenerated]
		set
		{
			_0024uGA = value;
		}
	}

	public int ExtraIntParam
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

	public RawBattleCommandCardCastMonsterRefinerSpell(ControllerId _1, int _1, Grid2D _1, Grid2D _1, int _1)
		: base(_1, BattleCommandType.CardCastMonsterRefinerSpell)
	{
		FightStep = _1;
		Pos1 = _1;
		Pos2 = _1;
		ExtraIntParam = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} Pos1:{Pos1.ToString()} Pos2:{Pos2.ToString()} ExtraIntParam={ExtraIntParam}";
	}
}
