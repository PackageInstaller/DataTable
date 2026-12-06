using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AMCStageBuySeniorAwardItemCtrl : HotBehaviour
{
	public RawImage ResIcon;

	public Text Name;

	public Text Count;

	public Image RarityLine;

	public Button Btn;

	private int _resId;

	public static AMCStageBuySeniorAwardItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/AdvMonthCard/AMCStageBuySeniorAwardItem", -1, string.Empty).GetHotComponent<AMCStageBuySeniorAwardItemCtrl>();
	}

	public void Show(string resStr)
	{
		string[] array = resStr.Split('-');
		_resId = int.Parse(array[1]);
		string text = array[2];
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png");
		Name.text = readOnlyDictionary.get_Item("name");
		Count.text = "x" + text;
		string rarity = readOnlyDictionary.get_Item("rarity");
		LogicUtils.RefreshRarityLineColor(RarityLine, rarity);
		Btn.onClick.AddListener(OnClick);
	}

	public void OnClick()
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_resId, isJump: true);
	}
}
