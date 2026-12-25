using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GiftStoreDataContainer : GiftStoreDataContainerBase, IGiftStoreDataContainer, IGiftStoreDataContainerBase
{
	private GiftStoreDataSection _0024Wgb;

	public override void _0024OFD(GiftStoreDataSectionBase p1)
	{
		base._0024OFD(p1);
		_0024Wgb = p1 as GiftStoreDataSection;
	}

	public IEnumerable<string> _0024nFD()
	{
		return _0024Wgb._0024xKB();
	}

	public void _0024NFD(string p1)
	{
		_0024Wgb._0024XKB(p1);
	}

	public void _0024oFD(string p1)
	{
		_0024Wgb._0024yKB(p1);
	}
}
