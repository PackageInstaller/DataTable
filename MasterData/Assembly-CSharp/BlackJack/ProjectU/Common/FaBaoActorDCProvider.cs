namespace BlackJack.ProjectU.Common;

public class FaBaoActorDCProvider : IFaBaoActorDCProvider
{
	private readonly IFaBaoActorDataContainer _0024GZA;

	public FaBaoActorDCProvider(IFaBaoActorDataContainer _1)
	{
		_0024GZA = _1;
	}

	public ICommonActorFaBaoDataContainer _0024qpd()
	{
		return _0024GZA;
	}

	public IFaBaoActorBasicDataContainer _0024Qpd()
	{
		return _0024GZA;
	}

	public IFaBaoActorForgeDataContainer _0024rpd()
	{
		return _0024GZA;
	}

	public IFaBaoActorSoulDataContainer _0024Rpd()
	{
		return _0024GZA;
	}

	public IFaBaoActorEnchantDataContainer _0024spd()
	{
		return _0024GZA;
	}

	public IFaBaoActorDataContainer _0024Spd()
	{
		return _0024GZA;
	}
}
