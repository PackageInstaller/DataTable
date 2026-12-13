namespace BlackJack.ProjectU.Common;

public class FaBaoActorDCProvider : IFaBaoActorDCProvider
{
	private readonly IFaBaoActorDataContainer _0024PXA;

	public FaBaoActorDCProvider(IFaBaoActorDataContainer _1)
	{
		_0024PXA = _1;
	}

	public ICommonActorFaBaoDataContainer _0024nKd()
	{
		return _0024PXA;
	}

	public IFaBaoActorBasicDataContainer _0024NKd()
	{
		return _0024PXA;
	}

	public IFaBaoActorForgeDataContainer _0024oKd()
	{
		return _0024PXA;
	}

	public IFaBaoActorSoulDataContainer _0024OKd()
	{
		return _0024PXA;
	}

	public IFaBaoActorEnchantDataContainer _0024pKd()
	{
		return _0024PXA;
	}

	public IFaBaoActorDataContainer _0024PKd()
	{
		return _0024PXA;
	}
}
