using UnityEngine;
using UnityEngine.UI;

public class WeatherInfoItemCtrl : HotBehaviour
{
	public Image TypeImage;

	public Text Name;

	public Text Info;

	private float _size;

	public static WeatherInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterStoryLine/WeatherInfoItem.prefab", -1, string.Empty).GetHotComponent<WeatherInfoItemCtrl>();
	}

	public void Init(string imageName, string name, string desc)
	{
		gameObject.SetActive(value: true);
		WMResourcesHelper.LoadSpriteToImage(TypeImage, "WeatherType", imageName);
		Name.text = name;
		Info.text = desc;
		FontAreaChanges(Info);
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
		RectTransform component2 = transform.GetComponent<RectTransform>();
		component2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component2.rect.size.x);
		component2.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + 60f);
		_size = text.preferredHeight + 60f;
	}

	public float GetSize()
	{
		return _size;
	}
}
