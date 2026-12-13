using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ExchangeStoreDataContainerBase : IExchangeStoreDataContainerBase
{
	private ExchangeStoreDataSectionBase _0024bsb;

	public virtual void _0024HED(ExchangeStoreDataSectionBase _1)
	{
		_0024bsb = _1;
	}

	public IEnumerable<ExchangeStore> _0024PXe()
	{
		return _0024bsb._0024Avc();
	}

	public ExchangeStore _0024qXe(int _1)
	{
		return _0024bsb._0024bvc(_1);
	}

	public void _0024QXe(int _1)
	{
		_0024bsb._0024Bvc(_1);
	}

	public void _0024rXe(int _1)
	{
		_0024bsb._0024cvc(_1);
	}

	public void _0024RXe(int _1, int _1, int _1)
	{
		_0024bsb._0024Cvc(_1, _1, _1);
	}
}
