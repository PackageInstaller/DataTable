using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardCastMonsterRefinerSpell : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024ohA;

	[CompilerGenerated]
	private Grid2D _0024OhA;

	[CompilerGenerated]
	private Grid2D _0024phA;

	[CompilerGenerated]
	private int _0024PhA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024ohA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ohA = value;
		}
	}

	public Grid2D Pos1
	{
		[CompilerGenerated]
		get
		{
			return _0024OhA;
		}
		[CompilerGenerated]
		set
		{
			_0024OhA = value;
		}
	}

	public Grid2D Pos2
	{
		[CompilerGenerated]
		get
		{
			return _0024phA;
		}
		[CompilerGenerated]
		set
		{
			_0024phA = value;
		}
	}

	public int ExtraIntParam
	{
		[CompilerGenerated]
		get
		{
			return _0024PhA;
		}
		[CompilerGenerated]
		set
		{
			_0024PhA = value;
		}
	}

	public RawBattleCommandCardCastMonsterRefinerSpell(ControllerId p1, int p2, Grid2D p3, Grid2D p4, int p5)
		: base(p1, BattleCommandType.CardCastMonsterRefinerSpell)
	{
		FightStep = p2;
		Pos1 = p3;
		Pos2 = p4;
		ExtraIntParam = p5;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} Pos1:{Pos1.ToString()} Pos2:{Pos2.ToString()} ExtraIntParam={ExtraIntParam}";
	}
}
