using UnityEngine;
using UnityEngine.UI;

public class SpecialEnvironmentItemCtrl : HotBehaviour
{
	public Text Name;

	public Text Desc;

	public static void Show(Transform parent, string name, string desc)
	{
		SpecialEnvironmentItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Battle/Others/SpecialEnvironmentItem.prefab", -1, string.Empty).GetHotComponent<SpecialEnvironmentItemCtrl>();
		hotComponent.Init(name, desc);
	}

	public void Init(string name, string desc)
	{
		Name.text = name;
		Desc.text = desc;
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 1f);
		GetComponent<RectTransform>().sizeDelta = new Vector2(GetComponent<RectTransform>().sizeDelta.x, Desc.rectTransform.sizeDelta.y + 85f);
	}
}
