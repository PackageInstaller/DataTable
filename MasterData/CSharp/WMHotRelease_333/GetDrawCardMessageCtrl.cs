using UnityEngine;
using UnityEngine.UI;

public class GetDrawCardMessageCtrl : HotBehaviour
{
	public Text Id;

	public Text Source;

	public Text Time;

	public Image Bg;

	public static GetDrawCardMessageCtrl Show(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/GetDrawCardMessage", -1, string.Empty).GetHotComponent<GetDrawCardMessageCtrl>();
	}

	public void Init(string id, string source, string time, string color, int stars)
	{
		Source.text = source;
		Time.text = time;
		if (color == "title")
		{
			Bg.color = new Color32(186, 91, 40, 51);
		}
		else if (color == "white")
		{
			Bg.color = new Color32(0, 0, 0, 0);
		}
		else
		{
			Bg.color = new Color32(0, 0, 0, 13);
		}
		switch (stars)
		{
		case 5:
			Id.text = "<color=#dc9321>" + id + "</color>";
			break;
		case 4:
			Id.text = "<color=#7421dc>" + id + "</color>";
			break;
		default:
			Id.text = "<color=#504e4a>" + id + "</color>";
			break;
		}
	}
}
