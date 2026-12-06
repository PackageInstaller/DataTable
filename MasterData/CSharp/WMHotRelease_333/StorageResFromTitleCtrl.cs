using UnityEngine;
using UnityEngine.UI;

public class StorageResFromTitleCtrl : HotBehaviour
{
	public RectTransform TitleRect;

	public Text Title;

	public static StorageResFromTitleCtrl GetTitle(Transform parent, bool isStorage = true)
	{
		if (isStorage)
		{
			return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Storage/StorageResFromTitle", -1, string.Empty).GetHotComponent<StorageResFromTitleCtrl>();
		}
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ResInfoTip/ResFromTitle", -1, string.Empty).GetHotComponent<StorageResFromTitleCtrl>();
	}

	public void Init(string title)
	{
		Title.text = title;
	}
}
