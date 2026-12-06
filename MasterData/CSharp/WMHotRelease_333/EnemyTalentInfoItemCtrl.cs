using UnityEngine;
using UnityEngine.UI;

public class EnemyTalentInfoItemCtrl : HotBehaviour
{
	public Text Name;

	public Text Desc;

	public static EnemyTalentInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/FileScene/EnemyTalentInfoItem", -1, string.Empty).GetHotComponent<EnemyTalentInfoItemCtrl>();
	}

	public void Init(string name, string desc)
	{
		Name.text = name;
		Desc.text = desc;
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
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight - 40f + size.y);
	}
}
