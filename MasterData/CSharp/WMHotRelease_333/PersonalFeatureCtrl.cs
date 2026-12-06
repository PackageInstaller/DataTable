using UnityEngine;
using UnityEngine.UI;

public class PersonalFeatureCtrl : HotBehaviour
{
	public Text FeatureText;

	public static PersonalFeatureCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardAttribute/PersonalFeature.prefab", -1, string.Empty).GetHotComponent<PersonalFeatureCtrl>();
	}

	public void Init(string featrueStr)
	{
		FeatureText.text = HotBehaviour.LANG(featrueStr);
	}
}
