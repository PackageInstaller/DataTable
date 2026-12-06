using UnityEngine;
using UnityEngine.UI;

public class GuideImageCtrl : HotBehaviour
{
	public RawImage GuideImage;

	public static GuideImageCtrl GetItem(Transform parent, string img)
	{
		GuideImageCtrl guideImageCtrl = LogicUtils.AddChild<GuideImageCtrl>(parent, "ScenePrefabs/Guide/GuideImage.prefab", -1, string.Empty, isSetSizeZero: false);
		guideImageCtrl.Show(img);
		return guideImageCtrl;
	}

	public void Show(string img)
	{
		WMClientLanguage.SetLanguageTexture(GuideImage, "Textures/GuidePanel/" + img + ".png");
	}
}
