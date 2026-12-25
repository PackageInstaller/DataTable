using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardPlayCard : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024JhA;

	[CompilerGenerated]
	private Grid2D _0024khA;

	[CompilerGenerated]
	private Grid2D _0024KhA;

	[CompilerGenerated]
	private int _0024lhA;

	[CompilerGenerated]
	private int _0024LhA;

	public int FightStep
	{
		[CompilerGenerated]
		get
		{
			return _0024JhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024JhA = value;
		}
	}

	public Grid2D Pos1
	{
		[CompilerGenerated]
		get
		{
			return _0024khA;
		}
		[CompilerGenerated]
		set
		{
			_0024khA = value;
		}
	}

	public Grid2D Pos2
	{
		[CompilerGenerated]
		get
		{
			return _0024KhA;
		}
		[CompilerGenerated]
		set
		{
			_0024KhA = value;
		}
	}

	public int CardInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024lhA;
		}
		[CompilerGenerated]
		set
		{
			_0024lhA = value;
		}
	}

	public int ExtraIntParam
	{
		[CompilerGenerated]
		get
		{
			return _0024LhA;
		}
		[CompilerGenerated]
		set
		{
			_0024LhA = value;
		}
	}

	public RawBattleCommandCardPlayCard(ControllerId p1, int p2, Grid2D p3, Grid2D p4, int p5, int p6)
		: base(p1, BattleCommandType.CardPlayCard)
	{
		FightStep = p2;
		Pos1 = p3;
		Pos2 = p4;
		CardInstanceId = p5;
		ExtraIntParam = p6;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} Pos1:{Pos1.ToString()} Pos2:{Pos2.ToString()}, CardInstanceId:{CardInstanceId} ExtraIntParam:{ExtraIntParam}";
	}
}
