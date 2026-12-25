using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GiftStoreDataSection : GiftStoreDataSectionBase, IClientDataSection, IDataSection
{
	private List<string> _0024sGb = new List<string>();

	public void InitFromPB(object p1)
	{
		ClearInitedData();
		GiftStoreDataSectionNtf giftStoreDataSectionNtf = p1 as GiftStoreDataSectionNtf;
		_0024PCb((ushort)giftStoreDataSectionNtf.Version, (ushort)giftStoreDataSectionNtf.Version);
		foreach (ProGiftStoreItem boughtItem in giftStoreDataSectionNtf.BoughtItems)
		{
			_0024kwc(PBTransformer._0024tAB(boughtItem));
		}
		foreach (string pendingPullOrderId in giftStoreDataSectionNtf.PendingPullOrderIds)
		{
			_0024sGb.Add(pendingPullOrderId);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024sGb.Clear();
	}

	public IEnumerable<string> _0024xKB()
	{
		return _0024sGb;
	}

	public void _0024XKB(string p1)
	{
		_0024sGb.Add(p1);
	}

	public void _0024yKB(string p1)
	{
		_0024sGb.Remove(p1);
	}
}
