using UnityEngine;
using UnityEngine.UI;

public class ProbabilityCardItemCtrl : HotBehaviour
{
	public RawImage CardImg;

	public GameObject UP;

	public GameObject Star5Base;

	public static ProbabilityCardItemCtrl Show(GameObject parent, int cardId, bool isUp, int star)
	{
		ProbabilityCardItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/DrawCard/ProbabilityCardItem", -1, string.Empty).GetHotComponent<ProbabilityCardItemCtrl>();
		hotComponent.Init(cardId, isUp, star);
		return hotComponent;
	}

	private void Init(int cardId, bool isUp, int star)
	{
		WMResourcesHelper.LoadTextureToRawImage(CardImg, $"CardFace/zqbd-tx/zqbd-tx-{cardId}_1.png", (Texture tex) =>
		{
			CardImg.SetNativeSize();
		});
		Star5Base.SetActive(star == 5);
		UP.SetActive(isUp);
	}
}
