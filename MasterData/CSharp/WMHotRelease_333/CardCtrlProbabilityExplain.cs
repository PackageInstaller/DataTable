using UnityEngine;
using UnityEngine.UI;

public class CardCtrlProbabilityExplain : HotBehaviour
{
	public Image BG;

	public Image Frame;

	public RawImage Icon;

	public Text cardText;

	public static CardCtrlProbabilityExplain GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/DrawCard/CardCtrlProbabilityExplain.prefab", -1, string.Empty).GetHotComponent<CardCtrlProbabilityExplain>();
	}

	public void ShowCard(int stars, int cardId)
	{
		transform.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
		WMResourcesHelper.LoadTextureToRawImage(Icon, $"CardFace/zqbd-tx/zqbd-tx-{cardId}_1.png");
		cardText.text = LogicCache.DicCardEliteConfig.get_Item(cardId).get_Item(0).get_Item("number_basic");
		string spriteName = $"UI-ck-txk-{stars}";
		WMResourcesHelper.LoadSpriteToImage(Frame, "ProbabilityExplainDialog", spriteName);
		Frame.SetNativeSize();
		string spriteName2 = $"UI-ck-txbj-{stars}";
		WMResourcesHelper.LoadSpriteToImage(BG, "ProbabilityExplainDialog", spriteName2);
		BG.SetNativeSize();
	}
}
