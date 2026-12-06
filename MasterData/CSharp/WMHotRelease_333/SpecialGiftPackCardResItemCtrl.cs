using UnityEngine;
using UnityEngine.UI;

public class SpecialGiftPackCardResItemCtrl : HotBehaviour
{
	public RawImage FaceImg;

	public static SpecialGiftPackCardResItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Shop/RecommendGoods/SpecialGiftPackCardResItem", -1, string.Empty).GetHotComponent<SpecialGiftPackCardResItemCtrl>();
	}

	public void Show(string cardId)
	{
		WMResourcesHelper.LoadTextureToRawImage(FaceImg, "Textures/CardFace/zqbd-tx/zqbd-tx-" + cardId + "_1.png");
	}
}
