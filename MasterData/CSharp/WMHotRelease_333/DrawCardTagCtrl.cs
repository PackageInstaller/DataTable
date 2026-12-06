using UnityEngine;
using UnityEngine.UI;

public class DrawCardTagCtrl : HotBehaviour
{
	public Image TagBase;

	public Text TagName;

	public static DrawCardTagCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/DrawCardTag.prefab", -1, string.Empty).GetHotComponent<DrawCardTagCtrl>();
	}

	public void Show(string baseColor, string tagName, int width = 0, int height = 0)
	{
		Color color = default;
		ColorUtility.TryParseHtmlString(baseColor, out color);
		TagBase.color = color;
		TagName.text = tagName;
		if (width != 0 && height != 0)
		{
			TagBase.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);
		}
		float num = TagName.preferredWidth - TagBase.rectTransform.sizeDelta.x;
		TagBase.rectTransform.sizeDelta = new Vector2(TagBase.rectTransform.sizeDelta.x + num + 70f, TagBase.rectTransform.sizeDelta.y);
	}
}
