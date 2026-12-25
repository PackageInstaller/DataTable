namespace BlackJack.ProjectU.Common;

public abstract class BattleCompBase : IBattleCompBase
{
	protected IBattleCompOwner m_owner;

	protected BattleCompBasicCtx m_compBasicCtx;

	protected DelayExecHelper m_compDelayExec;

	private IBattleCompEventPipe _0024CV;

	protected BattleCompBase(IBattleCompOwner p1)
	{
		m_owner = p1;
	}

	public virtual bool _0024WeC()
	{
		m_compBasicCtx = (BattleCompBasicCtx)m_owner._0024rDd();
		_0024CV = m_owner._0024vDd();
		return true;
	}

	public virtual void _0024JVC()
	{
	}

	public virtual bool _0024IVC()
	{
		return true;
	}

	public virtual void _0024xeC()
	{
	}

	public virtual void _0024XeC(uint p1)
	{
	}

	public virtual void _0024gwC()
	{
	}

	public void _0024aYA(BattleEvent p1)
	{
		_0024CV._0024pzC(p1);
	}
}
