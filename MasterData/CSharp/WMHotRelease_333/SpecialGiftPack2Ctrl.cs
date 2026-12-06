using System.Collections.Generic;
using UnityEngine.UI;

public class SpecialGiftPack2Ctrl : RecommendGoodsContentBase
{
	public RawImage Bg;

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(Bg, "Textures/ShopScene/ui-lb.png");
	}

	public void OnClickBuy()
	{
		Dictionary<ShopType, ShopTabCtrl> itemDic = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<ShopMainSceneCtrl>()._itemDic;
		if (itemDic.ContainsKey(ShopType.GiftBag))
		{
			itemDic.get_Item(ShopType.GiftBag).GetComponent<Toggle>().isOn = true;
		}
	}
}
