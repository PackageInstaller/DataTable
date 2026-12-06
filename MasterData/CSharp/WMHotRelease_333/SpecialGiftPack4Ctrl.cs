using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SpecialGiftPack4Ctrl : RecommendGoodsContentBase
{
	public RawImage Bg;

	public RawImage Title;

	public Text SellTime;

	public Text SellTitle;

	public Pack3GoodsItemCtrl[] AllGoodsArr;

	public RectTransform[] BuyBaseButton;

	public Image[] SellOutButton;

	public override void Init(int tabId, IReadOnlyDictionary<string, string> tabConfig)
	{
		base.Init(tabId, tabConfig);
		Show();
	}

	protected virtual void Show()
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
		WMClientLanguage.SetLanguageTexture(Bg, "Textures/ShopScene/" + array2[1] + ".png");
		WMClientLanguage.SetLanguageTexture(Title, "Textures/ShopScene/" + array2[2] + ".png");
		string[] array5 = readOnlyDictionary.get_Item("position").Split(';');
		if (array5.Count() == 3)
		{
			for (int j = 0; j < 3; j++)
			{
				string[] array6 = array5[j].Split(':');
				BuyBaseButton[j].localPosition = new Vector2(float.Parse(array6[0]), float.Parse(array6[1]));
			}
		}
	}
}
