using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GiftStoreDataContainerBase : IGiftStoreDataContainerBase
{
	private GiftStoreDataSectionBase _0024Qpb;

	public virtual void _0024pZd(GiftStoreDataSectionBase _1)
	{
		_0024Qpb = _1;
	}

	public void _0024Ste(GiftStoreItem _1)
	{
		_0024Qpb._0024TQc(_1);
	}

	public GiftStoreItem _0024tte(int _1)
	{
		return _0024Qpb._0024RQc(_1);
	}

	public IEnumerable<GiftStoreItem> _0024ste()
	{
		return _0024Qpb._0024sQc();
	}

	public void _0024Tte(int _1, DateTime _1)
	{
		_0024Qpb._0024SQc(_1, _1);
	}

	public void _0024ute(IEnumerable<int> _1)
	{
		_0024Qpb._0024tQc(_1);
	}

	public void _0024Ute(GiftStoreItem _1)
	{
		_0024Qpb._0024UQc(_1);
	}
}
