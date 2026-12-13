using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ExchangeStoreDataContainerBase : IExchangeStoreDataContainerBase
{
	private ExchangeStoreDataSectionBase _0024Epb;

	public virtual void _0024kZd(ExchangeStoreDataSectionBase _1)
	{
		_0024Epb = _1;
	}

	public IEnumerable<ExchangeStore> _0024Vre()
	{
		return _0024Epb._0024FQc();
	}

	public ExchangeStore _0024wre(int _1)
	{
		return _0024Epb._0024gQc(_1);
	}

	public void _0024Wre(int _1)
	{
		_0024Epb._0024GQc(_1);
	}

	public void _0024xre(int _1)
	{
		_0024Epb._0024hQc(_1);
	}

	public void _0024Xre(int _1, int _1, int _1)
	{
		_0024Epb._0024HQc(_1, _1, _1);
	}
}
