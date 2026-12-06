using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReShaActivityPanel2Ctrl : ActivityBaseCtrl
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform ResParent;

	public Transform RedParent;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "Chapter/ui-zy-rshy-logo.png");
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicFirstPageConfig.get_Item(4);
		string[] array = readOnlyDictionary.get_Item("res_award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui-hd-es-bg2");
		}
		Desc.text = readOnlyDictionary.get_Item("desc").ToString();
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 10f);
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
		if (activitySceneCtrl.ActivityRedDic.ContainsKey(_activityId) && activitySceneCtrl.ActivityRedDic.get_Item(_activityId))
		{
			Cookie.SetPrivate("ReShaActivityRedPoint", "true");
		}
		RedParent.gameObject.SetActive(bool.Parse(Cookie.GetPrivate("ReShaActivityRedPoint", "false")));
	}

	public void OnClick()
	{
		WMSceneManager.inst.Forward(Scenes.ReShaActivityScene);
	}
}
