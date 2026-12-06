using System.Collections.Generic;
using UnityEngine.UI;

public class SpecialGiftPack5Ctrl : SpecialGiftPack4Ctrl
{
	public Image TitlePartImg;

	protected override void Show()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicShopsTabsConfig.get_Item(_tabId.ToString());
		string[] array = readOnlyDictionary.get_Item("goods").Split(';');
		for (int i = 0; i < 3; i++)
		{
			AllGoodsArr[i].Init(array[i]);
		}
		string[] array2 = readOnlyDictionary.get_Item("custom_param").Split(';');
		string[] array3 = readOnlyDictionary.get_Item("open_time").Split('-', ' ', ':');
		string text = string.Format(HotBehaviour.LANG("2012"), array3[1], array3[2]);
		string[] array4 = readOnlyDictionary.get_Item("close_time").Split('-', ' ', ':');
		string text2 = string.Format(HotBehaviour.LANG("2012"), array4[1], array4[2]);
		SellTime.text = text + "-" + text2;
		SellTitle.text = string.Format("【{0}】", HotBehaviour.LANG("2017"));
		WMClientLanguage.SetLanguageSprite(TitlePartImg, "ShopScene", array2[1]);
	}
}
