using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhineTigerExtendItemCtrl : HotBehaviour
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform ResParent;

	public Transform RedParent;

	private CallBackInt _callBackInt;

	private int _chapterId;

	private int _activityId;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "Chapter/ui-lezh-logo.png");
	}

	public static RhineTigerExtendItemCtrl GetPanel(Transform parent)
	{
		RhineTigerExtendItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/RhineTigerExtendPanel", -1, string.Empty).GetHotComponent<RhineTigerExtendItemCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(int chapterId, CallBackInt callBackInt)
	{
		_chapterId = chapterId;
		_activityId = int.Parse(LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + chapterId).get_Item("activityId"));
		_callBackInt = callBackInt;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicFirstPageConfig.get_Item(3);
		string[] array = readOnlyDictionary.get_Item("res_award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui-lezh-bg2");
		}
		Desc.text = readOnlyDictionary.get_Item("desc").ToString();
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 1f);
	}

	public void ChangeRed(Dictionary<int, bool> redDic)
	{
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
		if (redDic.ContainsKey(_activityId) && redDic.get_Item(_activityId))
		{
			Cookie.SetPrivate("TigerActivityRedPoint", "true");
		}
		RedParent.gameObject.SetActive(bool.Parse(Cookie.GetPrivate("TigerActivityRedPoint", "false")));
	}

	public void OnClick()
	{
		if (_callBackInt != null)
		{
			_callBackInt(_chapterId);
		}
		WMSceneManager.inst.Forward(Scenes.RhineTigerActivityScene);
	}
}
