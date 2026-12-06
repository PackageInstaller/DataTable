using TMPro;
using UnityEngine;

public class StarRetractCtrl : HotBehaviour
{
	public TextMeshProUGUI tip;

	public RectTransform Rect;

	public static StarRetractCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/StarRetractTip", -1, string.Empty).GetHotComponent<StarRetractCtrl>();
	}

	public void Show(string tipStr)
	{
		tip.text = tipStr;
		tip.rectTransform.sizeDelta = new Vector2(tip.rectTransform.sizeDelta.x, tip.preferredHeight + 1f);
		Rect.sizeDelta = new Vector2(Rect.sizeDelta.x, tip.preferredHeight + 1f);
	}
}
