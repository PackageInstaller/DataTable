namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBase : IGamePlayerComp
{
	private readonly IGamePlayerCompOwner _0024QJb;

	protected GamePlayerCompBase(IGamePlayerCompOwner p1)
	{
		_0024QJb = p1;
	}

	protected IGamePlayerCompOwner _0024NrB()
	{
		return _0024QJb;
	}

	protected void _0024orB(string p1)
	{
		_0024QJb._0024bQD().LogDebug(p1);
	}

	protected void _0024OrB(string p1, params object[] p2)
	{
		_0024QJb._0024bQD().LogDebugFormatEx(p1, p2);
	}

	private string _0024prB(string p1, string p2, int p3)
	{
		return $"[{GetName()}]{p1} [{p2}:{p3.ToString()}]";
	}

	protected void _0024PrB(string p1, params object[] p2)
	{
		_0024QJb._0024bQD().LogWarnFormatEx(p1, p2);
	}

	protected void _0024qrB(string p1, params object[] p2)
	{
		_0024QJb._0024bQD().LogErrorFormatEx(p1, p2);
	}

	public abstract string GetName();

	public virtual void _0024Bxd()
	{
	}

	public virtual bool Init()
	{
		return true;
	}

	public virtual bool _0024XTd()
	{
		return true;
	}

	public virtual bool _0024Mwd()
	{
		return true;
	}

	public virtual void _0024FVd(uint p1)
	{
	}
}
