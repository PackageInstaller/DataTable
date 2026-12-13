namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateBufTriggerable : TearlessGateBufBase, ITearlessGateBufTriggerAble
{
	protected bool m_isLock;

	protected TearlessGateBufTriggerable(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024Dje()
	{
		if (!_0024ykc())
		{
			return false;
		}
		_0024Ykc();
		_0024qIe();
		_0024bkc();
		_0024zkc();
		return true;
	}

	public bool _0024ykc()
	{
		if (_0024Zkc())
		{
			return false;
		}
		if (!_0024sIe())
		{
			return false;
		}
		return true;
	}

	protected abstract void _0024qIe();

	protected void _0024Ykc()
	{
		m_isLock = true;
	}

	protected void _0024zkc()
	{
		m_isLock = false;
	}

	protected bool _0024Zkc()
	{
		return m_isLock;
	}
}
