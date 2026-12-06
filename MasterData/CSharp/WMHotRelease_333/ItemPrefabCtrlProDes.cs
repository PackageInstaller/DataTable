using UnityEngine;
using UnityEngine.UI;

public class ItemPrefabCtrlProDes : WMBaseDialog
{
	public Image Stars;

	public Text Number;

	public GameObject Right;

	public static ItemPrefabCtrlProDes GetItem(GameObject parent, int index)
	{
		ItemPrefabCtrlProDes itemPrefabCtrlProDes = LogicUtils.AddChild<ItemPrefabCtrlProDes>(parent.transform, "ScenePrefabs/DrawCard/Item.prefab", -1, $"Item_{index}", isSetSizeZero: false);
		RectTransform component = itemPrefabCtrlProDes.GetComponent<RectTransform>();
		component.offsetMax = new Vector2(0f, 0f);
		component.offsetMin = new Vector2(0f, 1190f);
		return itemPrefabCtrlProDes;
	}

	public void ShowItem(int index, double number)
	{
		string arg = index.ToString();
		if (index == 1)
		{
			arg = "x";
		}
		string spriteName = $"UI-ck-{arg}x";
		WMResourcesHelper.LoadSpriteToImage(Stars, "ProbabilityExplainDialog", spriteName);
		Stars.SetNativeSize();
		Number.text = number + "%";
	}
}
