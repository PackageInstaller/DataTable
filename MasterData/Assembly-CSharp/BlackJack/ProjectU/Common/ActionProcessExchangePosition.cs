using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExchangePosition : ActionProcess
{
	[CompilerGenerated]
	private Grid2D _0024sw;

	[CompilerGenerated]
	private BattleActorChar _0024Sw;

	[CompilerGenerated]
	private Grid2D _0024tw;

	[CompilerGenerated]
	private bool _0024Tw;

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024sw;
		}
		[CompilerGenerated]
		set
		{
			_0024sw = value;
		}
	}

	public BattleActorChar TargetActor
	{
		[CompilerGenerated]
		get
		{
			return _0024Sw;
		}
		[CompilerGenerated]
		set
		{
			_0024Sw = value;
		}
	}

	public Grid2D TargetActorLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024tw;
		}
		[CompilerGenerated]
		set
		{
			_0024tw = value;
		}
	}

	public bool CanInteraction1
	{
		[CompilerGenerated]
		get
		{
			return _0024Tw;
		}
		[CompilerGenerated]
		set
		{
			_0024Tw = value;
		}
	}

	public ActionProcessExchangePosition(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ExchangePosition;
	}
}
