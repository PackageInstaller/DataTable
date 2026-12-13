using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExchangePosition : ActionProcess
{
	[CompilerGenerated]
	private Grid2D _0024vw;

	[CompilerGenerated]
	private BattleActorChar _0024Vw;

	[CompilerGenerated]
	private Grid2D _0024ww;

	[CompilerGenerated]
	private bool _0024Ww;

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024vw;
		}
		[CompilerGenerated]
		set
		{
			_0024vw = value;
		}
	}

	public BattleActorChar TargetActor
	{
		[CompilerGenerated]
		get
		{
			return _0024Vw;
		}
		[CompilerGenerated]
		set
		{
			_0024Vw = value;
		}
	}

	public Grid2D TargetActorLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024ww;
		}
		[CompilerGenerated]
		set
		{
			_0024ww = value;
		}
	}

	public bool CanInteraction1
	{
		[CompilerGenerated]
		get
		{
			return _0024Ww;
		}
		[CompilerGenerated]
		set
		{
			_0024Ww = value;
		}
	}

	public ActionProcessExchangePosition(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ExchangePosition;
	}
}
