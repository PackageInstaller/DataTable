using UnityEngine;
using UnityEngine.UI;

public class NoticeImgItem2Ctrl : HotBehaviour
{
	public RawImage Img;

	private CallBackString _callBack;

	public static NoticeImgItem2Ctrl GetItem(Transform parent, int newName)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/NoticeImgItem2.prefab", -1, newName.ToString()).GetHotComponent<NoticeImgItem2Ctrl>();
	}

	public void Show(string imgPath, CallBackString callBack, bool needLanguageImg)
	{
		_callBack = callBack;
		if (needLanguageImg)
		{
			WMClientLanguage.SetLanguageTexture(Img, "Textures/MainScene/" + imgPath + ".png");
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(Img, "Textures/MainScene/" + imgPath + ".png");
		}
		gameObject.GetComponent<WmCommonButton>().onClick.AddListener(OnClick);
	}

	public void OnClick()
	{
		string name = gameObject.name;
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_img);
		if (_callBack != null)
		{
			_callBack(name);
		}
	}
}
