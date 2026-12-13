using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GiftStoreDataSection : GiftStoreDataSectionBase, IClientDataSection, IDataSection
{
	private List<string> _0024Ugb = new List<string>();

	public void InitFromPB(object _1)
	{
		ClearInitedData();
		GiftStoreDataSectionNtf giftStoreDataSectionNtf = _1 as GiftStoreDataSectionNtf;
		_0024Kcb((ushort)giftStoreDataSectionNtf.Version, (ushort)giftStoreDataSectionNtf.Version);
		foreach (ProGiftStoreItem boughtItem in giftStoreDataSectionNtf.BoughtItems)
		{
			_0024pvc(PBTransformer._0024LaB(boughtItem));
		}
		foreach (string pendingPullOrderId in giftStoreDataSectionNtf.PendingPullOrderIds)
		{
			_0024Ugb.Add(pendingPullOrderId);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024Ugb.Clear();
	}

	public IEnumerable<string> _0024OkB()
	{
		return _0024Ugb;
	}

	public void _0024pkB(string _1)
	{
		_0024Ugb.Add(_1);
	}

	public void _0024PkB(string _1)
	{
		_0024Ugb.Remove(_1);
	}
}
