using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardCastMonsterRefinerSpell : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024wGA;

	[CompilerGenerated]
	private Grid2D _0024WGA;

	[CompilerGenerated]
	private Grid2D _0024xGA;

	[CompilerGenerated]
	private int _0024XGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024wGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wGA = value;
		}
	}

	public Grid2D Pos1
	{
		[CompilerGenerated]
		get
		{
			return _0024WGA;
		}
		[CompilerGenerated]
		set
		{
			_0024WGA = value;
		}
	}

	public Grid2D Pos2
	{
		[CompilerGenerated]
		get
		{
			return _0024xGA;
		}
		[CompilerGenerated]
		set
		{
			_0024xGA = value;
		}
	}

	public int ExtraIntParam
	{
		[CompilerGenerated]
		get
		{
			return _0024XGA;
		}
		[CompilerGenerated]
		set
		{
			_0024XGA = value;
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
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} Pos1:{Pos1.ToString()} Pos2:{Pos2.ToString()} ExtraIntParam={ExtraIntParam}";
	}
}
