using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GiftStoreDataContainer : GiftStoreDataContainerBase, IGiftStoreDataContainer, IGiftStoreDataContainerBase
{
	private GiftStoreDataSection _0024beb;

	public override void _0024pZd(GiftStoreDataSectionBase _1)
	{
		base._0024pZd(_1);
		_0024beb = _1 as GiftStoreDataSection;
	}

	public IEnumerable<string> _0024NZd()
	{
		return _0024beb._0024PjB();
	}

	public void _0024oZd(string _1)
	{
		_0024beb._0024qjB(_1);
	}

	public void _0024OZd(string _1)
	{
		_0024beb._0024QjB(_1);
	}
}
