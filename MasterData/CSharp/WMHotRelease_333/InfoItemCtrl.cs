using UnityEngine;
using UnityEngine.UI;

public class InfoItemCtrl : HotBehaviour
{
	public Text Info;

	public static InfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Shop/InfoItem", -1, string.Empty).GetHotComponent<InfoItemCtrl>();
	}

	public void Init(string info)
	{
		Info.text = info;
	}
}
