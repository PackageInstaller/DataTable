using UnityEngine;
using UnityEngine.UI;

public class NoticeImgItemCtrl : HotBehaviour
{
	public RawImage Img;

	public Text Name;

	public static NoticeImgItemCtrl GetItem(Transform parent, int newName)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/NoticeImgItem.prefab", -1, newName.ToString()).GetHotComponent<NoticeImgItemCtrl>();
	}

	public void Show(string imgPath, string textStr, CallBackStringInt callBack)
	{
		WMClientLanguage.SetLanguageTexture(Img, "Textures/MainScene/" + imgPath + ".png");
	}
}
