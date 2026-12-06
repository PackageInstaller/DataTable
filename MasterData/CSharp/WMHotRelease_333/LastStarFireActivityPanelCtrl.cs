using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LastStarFireActivityPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform ResParent;

	public Transform RedParent;

	public Text Time;

	private Dictionary<int, bool> _redPoint;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "MainScene/ui-activity-name-26.png");
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicFirstPageConfig.get_Item(5);
		string[] array = readOnlyDictionary.get_Item("res_award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui-hd-zhdxh-bg2");
		}
		Desc.text = readOnlyDictionary.get_Item("desc").ToString();
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 1f);
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
		if (activitySceneCtrl.ActivityRedDic.ContainsKey(_activityId) && activitySceneCtrl.ActivityRedDic.get_Item(_activityId))
		{
			Cookie.SetPrivate("TigerActivityRedPoint", "true");
		}
		RedParent.gameObject.SetActive(bool.Parse(Cookie.GetPrivate("TigerActivityRedPoint", "false")));
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.LastStarPeopleActivityScene);
		}
	}
}
