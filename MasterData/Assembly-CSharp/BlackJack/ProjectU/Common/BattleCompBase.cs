namespace BlackJack.ProjectU.Common;

public abstract class BattleCompBase : IBattleCompBase
{
	protected IBattleCompOwner m_owner;

	protected BattleCompBasicCtx m_compBasicCtx;

	protected DelayExecHelper m_compDelayExec;

	private IBattleCompEventPipe _0024Nv;

	protected BattleCompBase(IBattleCompOwner _1)
	{
		m_owner = _1;
	}

	public virtual bool _0024Fzc()
	{
		m_compBasicCtx = (BattleCompBasicCtx)m_owner._0024nyC();
		_0024Nv = m_owner._0024ryC();
		return true;
	}

	public virtual void _0024GqC()
	{
	}

	public virtual bool _0024FqC()
	{
		return true;
	}

	public virtual void _0024gzc()
	{
	}

	public virtual void _0024Gzc(uint _1)
	{
	}

	public virtual void _0024dQC()
	{
	}

	public void _0024EyA(BattleEvent _1)
	{
		_0024Nv._0024mTC(_1);
	}
}
