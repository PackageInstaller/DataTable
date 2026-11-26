using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAllExchangeTipParams : UIOptions
{
	public class ExchangeItemData : UIOptions
	{
		public int itemId;

		public int itemType;

		public int itemNum;

		public int quality;

		public int slotId;

		public override void OnReset()
		{
			base.OnReset();
			itemId = 0;
			itemType = 0;
			itemNum = 0;
			quality = 0;
			slotId = 0;
		}
	}

	public List<ExchangeItemData> itemList;

	public string subDesc;

	public int totalPrice;

	public int currencyId;

	public Action<List<ExchangeItemData>> confirmCallback;

	public override void OnReset()
	{
		base.OnReset();
		itemList = null;
		subDesc = null;
		totalPrice = 0;
		currencyId = 0;
		confirmCallback = null;
	}
}
