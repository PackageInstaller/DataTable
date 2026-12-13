namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBase : IGamePlayerComp
{
	private readonly IGamePlayerCompOwner _0024tjb;

	protected GamePlayerCompBase(IGamePlayerCompOwner _1)
	{
		_0024tjb = _1;
	}

	protected IGamePlayerCompOwner _0024fQB()
	{
		return _0024tjb;
	}

	protected void _0024FQB(string _1)
	{
		_0024tjb._0024zpD().LogDebug(_1);
	}

	protected void _0024gQB(string _1, params object[] _1)
	{
		_0024tjb._0024zpD().LogDebugFormatEx(_1, _1);
	}

	private string _0024GQB(string _1, string _1, int _1)
	{
		return $"[{GetName()}]{_1} [{_1}:{_1.ToString()}]";
	}

	protected void _0024hQB(string _1, params object[] _1)
	{
		_0024tjb._0024zpD().LogWarnFormatEx(_1, _1);
	}

	protected void _0024HQB(string _1, params object[] _1)
	{
		_0024tjb._0024zpD().LogErrorFormatEx(_1, _1);
	}

	public abstract string GetName();

	public virtual void _0024ZVd()
	{
	}

	public virtual bool Init()
	{
		return true;
	}

	public virtual bool _0024VSd()
	{
		return true;
	}

	public virtual bool _0024Kvd()
	{
		return true;
	}

	public virtual void _0024DUd(uint _1)
	{
	}
}
