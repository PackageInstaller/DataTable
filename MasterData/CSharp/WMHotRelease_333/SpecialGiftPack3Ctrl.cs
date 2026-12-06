using System.Collections.Generic;
using UnityEngine.UI;

public class SpecialGiftPack3Ctrl : RecommendGoodsContentBase
{
	public RawImage Bg;

	public Text SellTime;

	public Text SellTitle;

	public Pack3GoodsItemCtrl[] AllGoodsArr;

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(Bg, "Textures/ShopScene/ui-eshy-lb.png");
	}

	public override void Init(int tabId, IReadOnlyDictionary<string, string> tabConfig)
	{
		base.Init(tabId, tabConfig);
		Show();
	}

	private void Show()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicShopsTabsConfig.get_Item(_tabId.ToString());
		string[] array = readOnlyDictionary.get_Item("goods").Split(';');
		for (int i = 0; i < 3; i++)
		{
			AllGoodsArr[i].Init(array[i]);
		}
		string[] array2 = readOnlyDictionary.get_Item("open_time").Split('-', ' ', ':');
		string text = string.Format(HotBehaviour.LANG("2012"), array2[1], array2[2]);
		string[] array3 = readOnlyDictionary.get_Item("close_time").Split('-', ' ', ':');
		string text2 = string.Format(HotBehaviour.LANG("2012"), array3[1], array3[2]);
		SellTime.text = text + "-" + text2;
		SellTitle.text = string.Format("【{0}】", HotBehaviour.LANG("2017"));
	}
}
