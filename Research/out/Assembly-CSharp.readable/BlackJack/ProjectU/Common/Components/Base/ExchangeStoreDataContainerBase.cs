using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ExchangeStoreDataContainerBase : IExchangeStoreDataContainerBase
{
	private ExchangeStoreDataSectionBase _0024Xsb;

	public virtual void _0024JFD(ExchangeStoreDataSectionBase p1)
	{
		_0024Xsb = p1;
	}

	public IEnumerable<ExchangeStore> _0024Eze()
	{
		return _0024Xsb._0024VVc();
	}

	public ExchangeStore _0024fze(int p1)
	{
		return _0024Xsb._0024wVc(p1);
	}

	public void _0024Fze(int p1)
	{
		_0024Xsb._0024WVc(p1);
	}

	public void _0024gze(int p1)
	{
		_0024Xsb._0024xVc(p1);
	}

	public void _0024Gze(int p1, int p2, int p3)
	{
		_0024Xsb._0024XVc(p1, p2, p3);
	}
}
