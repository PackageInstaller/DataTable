namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateBufTriggerable : TearlessGateBufBase, ITearlessGateBufTriggerAble
{
	protected bool m_isLock;

	protected TearlessGateBufTriggerable(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024Ppe()
	{
		if (!_0024XMc())
		{
			return false;
		}
		_0024yMc();
		_0024cpe();
		_0024AMc();
		_0024YMc();
		return true;
	}

	public bool _0024XMc()
	{
		if (_0024zMc())
		{
			return false;
		}
		if (!_0024epe())
		{
			return false;
		}
		return true;
	}

	protected abstract void _0024cpe();

	protected void _0024yMc()
	{
		m_isLock = true;
	}

	protected void _0024YMc()
	{
		m_isLock = false;
	}

	protected bool _0024zMc()
	{
		return m_isLock;
	}
}
