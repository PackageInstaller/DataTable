using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GiftStoreDataSection : GiftStoreDataSectionBase, IClientDataSection, IDataSection
{
	private List<string> _0024web = new List<string>();

	public void InitFromPB(object _1)
	{
		ClearInitedData();
		GiftStoreDataSectionNtf giftStoreDataSectionNtf = _1 as GiftStoreDataSectionNtf;
		_0024jcb((ushort)giftStoreDataSectionNtf.Version, (ushort)giftStoreDataSectionNtf.Version);
		foreach (ProGiftStoreItem boughtItem in giftStoreDataSectionNtf.BoughtItems)
		{
			_0024uQc(PBTransformer._0024gaB(boughtItem));
		}
		foreach (string pendingPullOrderId in giftStoreDataSectionNtf.PendingPullOrderIds)
		{
			_0024web.Add(pendingPullOrderId);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024web.Clear();
	}

	public IEnumerable<string> _0024PjB()
	{
		return _0024web;
	}

	public void _0024qjB(string _1)
	{
		_0024web.Add(_1);
	}

	public void _0024QjB(string _1)
	{
		_0024web.Remove(_1);
	}
}
