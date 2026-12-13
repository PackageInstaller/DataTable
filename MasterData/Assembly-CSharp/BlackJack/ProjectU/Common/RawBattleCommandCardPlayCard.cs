using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardPlayCard : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024OGA;

	[CompilerGenerated]
	private Grid2D _0024pGA;

	[CompilerGenerated]
	private Grid2D _0024PGA;

	[CompilerGenerated]
	private int _0024qGA;

	[CompilerGenerated]
	private int _0024QGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024OGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OGA = value;
		}
	}

	public Grid2D Pos1
	{
		[CompilerGenerated]
		get
		{
			return _0024pGA;
		}
		[CompilerGenerated]
		set
		{
			_0024pGA = value;
		}
	}

	public Grid2D Pos2
	{
		[CompilerGenerated]
		get
		{
			return _0024PGA;
		}
		[CompilerGenerated]
		set
		{
			_0024PGA = value;
		}
	}

	public int CardInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024qGA;
		}
		[CompilerGenerated]
		set
		{
			_0024qGA = value;
		}
	}

	public int ExtraIntParam
	{
		[CompilerGenerated]
		get
		{
			return _0024QGA;
		}
		[CompilerGenerated]
		set
		{
			_0024QGA = value;
		}
	}

	public RawBattleCommandCardPlayCard(ControllerId _1, int _1, Grid2D _1, Grid2D _1, int _1, int _1)
		: base(_1, BattleCommandType.CardPlayCard)
	{
		FightStep = _1;
		Pos1 = _1;
		Pos2 = _1;
		CardInstanceId = _1;
		ExtraIntParam = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} Pos1:{Pos1.ToString()} Pos2:{Pos2.ToString()}, CardInstanceId:{CardInstanceId} ExtraIntParam:{ExtraIntParam}";
	}
}
