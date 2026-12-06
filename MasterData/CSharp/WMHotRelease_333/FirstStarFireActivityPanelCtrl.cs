using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FirstStarFireActivityPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform ResParent;

	public Transform RedParent;

	public Text ActivityLastTime;

	private Coroutine _coroutine;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "FirstStarFire/ui-hd-zcdxh-bt.png");
	}

	private void OnEnable()
	{
		ActivityLastTime.transform.parent.gameObject.SetActive(value: false);
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicFirstPageConfig.get_Item(7);
		string[] array = readOnlyDictionary.get_Item("res_award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui-zcdxh-wp-bk");
		}
		Desc.text = readOnlyDictionary.get_Item("desc").ToString();
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 1f);
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.FirstStarFireActivityScene);
		}
	}
}
