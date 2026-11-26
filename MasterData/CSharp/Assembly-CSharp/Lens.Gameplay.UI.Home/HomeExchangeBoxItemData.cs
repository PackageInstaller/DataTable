using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Accessory.Data;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public struct HomeExchangeBoxItemData
{
	public int exchangeItemId;

	public int num;

	public Lens.Gameplay.UI.Accessory.Data.Accessory accessory;

	public TDHomeExchangeItem exchangeTpl;

	public int guid
	{
		get
		{
			if (accessory != null)
			{
				return accessory.guid;
			}
			return 0;
		}
	}

	public void Populate(ExchangeObjInfo sData)
	{
		exchangeItemId = (int)sData.id;
		num = (int)sData.num;
		exchangeTpl = TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetData(exchangeItemId);
		if (sData.orname == null)
		{
			accessory = null;
			return;
		}
		if (accessory == null)
		{
			accessory = new Lens.Gameplay.UI.Accessory.Data.Accessory();
		}
		accessory.Populate(sData.orname);
	}
}
