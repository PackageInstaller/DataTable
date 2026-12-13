namespace BlackJack.ProjectU.Common;

public abstract class BattleCompBase : IBattleCompBase
{
	protected IBattleCompOwner m_owner;

	protected BattleCompBasicCtx m_compBasicCtx;

	protected DelayExecHelper m_compDelayExec;

	private IBattleCompEventPipe _0024rv;

	protected BattleCompBase(IBattleCompOwner _1)
	{
		m_owner = _1;
	}

	public virtual bool _0024BDC()
	{
		m_compBasicCtx = (BattleCompBasicCtx)m_owner._0024pCd();
		_0024rv = m_owner._0024tCd();
		return true;
	}

	public virtual void _0024jUC()
	{
	}

	public virtual bool _0024iUC()
	{
		return true;
	}

	public virtual void _0024cDC()
	{
	}

	public virtual void _0024CDC(uint _1)
	{
	}

	public virtual void _0024FvC()
	{
	}

	public void _0024gyA(BattleEvent _1)
	{
		_0024rv._0024OyC(_1);
	}
}
