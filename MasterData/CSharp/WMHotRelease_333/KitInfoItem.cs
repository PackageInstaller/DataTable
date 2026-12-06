using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KitInfoItem : HotBehaviour
{
	public Text Name;

	public Text Desc;

	public static KitInfoItem Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardKit/KitInfoItem", -1, string.Empty).GetHotComponent<KitInfoItem>();
	}

	public void Init(int kitId)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicKitConfig.get_Item(kitId);
		Name.text = readOnlyDictionary.get_Item("name");
		Desc.text = readOnlyDictionary.get_Item("desc");
		FontAreaChanges(Desc);
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
		FatherAreaChanges(text);
	}

	private void FatherAreaChanges(Text text)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + 35f);
	}
}
