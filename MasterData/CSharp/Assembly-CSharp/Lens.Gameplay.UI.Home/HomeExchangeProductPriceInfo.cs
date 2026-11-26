using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public struct HomeExchangeProductPriceInfo
{
	public int objId;

	public int priceChangePercent;

	public TDHomeExchangeItem config => TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetData(objId);

	public void Populate(ObjChangePerchent sData)
	{
		objId = (int)sData.objid;
		priceChangePercent = (int)(sData.isupper ? sData.percent : (0 - sData.percent));
	}
}
