using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SummerTrainingCampActivityPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform ResParent;

	public Transform RedParent;

	public Text Time;

	private Dictionary<int, bool> _redPoint;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "SummerTrainingCampActivity/ui-xrtxy-title.png");
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		_redPoint = activitySceneCtrl.ActivityRedDic;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(7 + "_" + 16);
		string[] array = readOnlyDictionary.get_Item("res_award").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui-hd-drtxy-bg2");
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
		string[] array2 = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("open_time").Split('-', ' ', ':');
		string[] array3 = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("close_time").Split('-', ' ', ':');
		Time.text = string.Format(HotBehaviour.LANG("2012"), array2[1], array2[2]) + " ~ " + string.Format(HotBehaviour.LANG("2065"), array3[1], array3[2], array3[3]);
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<int, bool> item in _redPoint)
		{
			dictionary.Add(item.Key.ToString(), item.Value);
		}
		WMSceneManager.inst.Forward(Scenes.SummerTrainingCamp, dictionary);
	}
}
