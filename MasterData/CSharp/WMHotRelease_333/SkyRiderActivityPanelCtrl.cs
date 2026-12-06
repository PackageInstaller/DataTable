using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkyRiderActivityPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform ResParent;

	public Transform RedParent;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "ActivityScene/ui_tkqs_zy_logo.png");
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicFirstPageConfig.get_Item(2);
		string[] array = readOnlyDictionary.get_Item("res_award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui_tkqs_hd_bg2");
		}
		Desc.text = readOnlyDictionary.get_Item("desc").ToString();
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 10f);
	}

	public void OnClick()
	{
		WMSceneManager.inst.Forward(Scenes.SkyRiderActivityScene);
	}
}
