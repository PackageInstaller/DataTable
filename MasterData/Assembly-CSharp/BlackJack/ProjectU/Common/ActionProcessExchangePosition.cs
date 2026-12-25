using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExchangePosition : ActionProcess
{
	[CompilerGenerated]
	private Grid2D _0024LW;

	[CompilerGenerated]
	private BattleActorChar _0024mW;

	[CompilerGenerated]
	private Grid2D _0024MW;

	[CompilerGenerated]
	private bool _0024nW;

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024LW;
		}
		[CompilerGenerated]
		set
		{
			_0024LW = value;
		}
	}

	public BattleActorChar TargetActor
	{
		[CompilerGenerated]
		get
		{
			return _0024mW;
		}
		[CompilerGenerated]
		set
		{
			_0024mW = value;
		}
	}

	public Grid2D TargetActorLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024MW;
		}
		[CompilerGenerated]
		set
		{
			_0024MW = value;
		}
	}

	public bool CanInteraction1
	{
		[CompilerGenerated]
		get
		{
			return _0024nW;
		}
		[CompilerGenerated]
		set
		{
			_0024nW = value;
		}
	}

	public ActionProcessExchangePosition(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ExchangePosition;
	}
}
