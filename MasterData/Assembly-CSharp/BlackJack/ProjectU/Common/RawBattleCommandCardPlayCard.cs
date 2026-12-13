using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardPlayCard : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024RGA;

	[CompilerGenerated]
	private Grid2D _0024sGA;

	[CompilerGenerated]
	private Grid2D _0024SGA;

	[CompilerGenerated]
	private int _0024tGA;

	[CompilerGenerated]
	private int _0024TGA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024RGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RGA = value;
		}
	}

	public Grid2D Pos1
	{
		[CompilerGenerated]
		get
		{
			return _0024sGA;
		}
		[CompilerGenerated]
		set
		{
			_0024sGA = value;
		}
	}

	public Grid2D Pos2
	{
		[CompilerGenerated]
		get
		{
			return _0024SGA;
		}
		[CompilerGenerated]
		set
		{
			_0024SGA = value;
		}
	}

	public int CardInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024tGA;
		}
		[CompilerGenerated]
		set
		{
			_0024tGA = value;
		}
	}

	public int ExtraIntParam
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
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} Pos1:{Pos1.ToString()} Pos2:{Pos2.ToString()}, CardInstanceId:{CardInstanceId} ExtraIntParam:{ExtraIntParam}";
	}
}
