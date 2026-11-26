using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeExchangeInfoData
{
	public bool IsValid;

	public int NowEventId;

	public int NextEventId;

	public Dictionary<int, HomeExchangeProductPriceInfo> priceInfoDic = new Dictionary<int, HomeExchangeProductPriceInfo>();

	public List<HomeExchangeProductPriceInfo> priceInfos = new List<HomeExchangeProductPriceInfo>();

	public List<int> riseTags = new List<int>();

	public void Populate(HomeExchangeNewInfo sData)
	{
		if (sData == null || sData.nowEventId == 0)
		{
			return;
		}
		NowEventId = (int)sData.nowEventId;
		NextEventId = (int)sData.nextEventId;
		priceInfoDic.Clear();
		priceInfos.Clear();
		riseTags.Clear();
		foreach (ObjChangePerchent cinfo in sData.cinfoes)
		{
			if (!priceInfoDic.ContainsKey((int)cinfo.objid))
			{
				HomeExchangeProductPriceInfo homeExchangeProductPriceInfo = default;
				homeExchangeProductPriceInfo.Populate(cinfo);
				priceInfoDic.Add(homeExchangeProductPriceInfo.objId, homeExchangeProductPriceInfo);
				priceInfos.Add(homeExchangeProductPriceInfo);
			}
		}
		if (sData.tags != null)
		{
			uint[] tags = sData.tags;
			foreach (uint item in tags)
			{
				riseTags.Add((int)item);
			}
		}
		priceInfos.Sort((HomeExchangeProductPriceInfo a, HomeExchangeProductPriceInfo b) => b.priceChangePercent - a.priceChangePercent);
	}
}
