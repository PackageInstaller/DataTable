namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateBufTriggerable : TearlessGateBufBase, ITearlessGateBufTriggerAble
{
	protected bool m_isLock;

	protected TearlessGateBufTriggerable(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public bool _0024EQe()
	{
		if (!_0024LNc())
		{
			return false;
		}
		_0024mNc();
		_0024rqe();
		_0024Onc();
		_0024MNc();
		return true;
	}

	public bool _0024LNc()
	{
		if (_0024nNc())
		{
			return false;
		}
		if (!_0024tqe())
		{
			return false;
		}
		return true;
	}

	protected abstract void _0024rqe();

	protected void _0024mNc()
	{
		m_isLock = true;
	}

	protected void _0024MNc()
	{
		m_isLock = false;
	}

	protected bool _0024nNc()
	{
		return m_isLock;
	}
}
