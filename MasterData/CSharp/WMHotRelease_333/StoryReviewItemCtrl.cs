using TMPro;
using UnityEngine;

public class StoryReviewItemCtrl : HotBehaviour
{
	public TextMeshProUGUI Name;

	public TextMeshProUGUI Page;

	public GameObject Target;

	public GameObject Tage;

	public TextMeshProUGUI NoTalker;

	public static StoryReviewItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Story/StoryReviewItem", -1, string.Empty).GetHotComponent<StoryReviewItemCtrl>();
	}

	public void Init(string name, string page)
	{
		if (string.IsNullOrEmpty(name))
		{
			NoTalker.gameObject.SetActive(value: true);
			NoTalker.text = "<line-height=100%><voffset=1em>" + page;
			Tage.SetActive(value: false);
			FontAreaChanges(NoTalker);
		}
		else
		{
			Name.text = name;
			Page.text = "<line-height=100%><voffset=1em>" + page;
			FontAreaChanges(Page);
		}
	}

	public void ShowTarget()
	{
		Target.SetActive(value: true);
	}

	private void FontAreaChanges(TextMeshProUGUI text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
		FatherAreaChanges(text);
	}

	private void FatherAreaChanges(TextMeshProUGUI text)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + size.y * 0.5f);
	}
}
