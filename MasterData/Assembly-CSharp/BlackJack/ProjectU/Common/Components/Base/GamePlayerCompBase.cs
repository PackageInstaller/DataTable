namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBase : IGamePlayerComp
{
	private readonly IGamePlayerCompOwner _0024thb;

	protected GamePlayerCompBase(IGamePlayerCompOwner _1)
	{
		_0024thb = _1;
	}

	protected IGamePlayerCompOwner _0024kPB()
	{
		return _0024thb;
	}

	protected void _0024KPB(string _1)
	{
		_0024thb._0024jkD().LogDebug(_1);
	}

	protected void _0024lPB(string _1, params object[] _1)
	{
		_0024thb._0024jkD().LogDebugFormatEx(_1, _1);
	}

	private string _0024LPB(string _1, string _1, int _1)
	{
		return $"[{GetName()}]{_1} [{_1}:{_1.ToString()}]";
	}

	protected void _0024mPB(string _1, params object[] _1)
	{
		_0024thb._0024jkD().LogWarnFormatEx(_1, _1);
	}

	protected void _0024MPB(string _1, params object[] _1)
	{
		_0024thb._0024jkD().LogErrorFormatEx(_1, _1);
	}

	public abstract string GetName();

	public virtual void _0024Vrd()
	{
	}

	public virtual bool Init()
	{
		return true;
	}

	public virtual bool _0024Rod()
	{
		return true;
	}

	public virtual bool _0024GQd()
	{
		return true;
	}

	public virtual void _0024ZPd(uint _1)
	{
	}
}
