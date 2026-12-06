using UnityEngine;
using UnityEngine.UI;

public class PointTipCtrl : HotBehaviour
{
	public Text tip;

	public RectTransform Rect;

	public static PointTipCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/PointTip", -1, string.Empty).GetHotComponent<PointTipCtrl>();
	}

	public void Show(string tipStr)
	{
		if (string.IsNullOrEmpty(tipStr))
		{
			tipStr = " ";
		}
		tip.text = tipStr;
		tip.rectTransform.sizeDelta = new Vector2(tip.rectTransform.sizeDelta.x, tip.preferredHeight + 1f);
		Rect.sizeDelta = new Vector2(Rect.sizeDelta.x, tip.preferredHeight + 1f);
	}
}
