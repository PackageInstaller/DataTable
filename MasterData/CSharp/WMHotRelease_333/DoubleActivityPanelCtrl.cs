using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DoubleActivityPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform[] ResParent;

	public Text DoubleTImes;

	public Text Time;

	private long _endTime;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "Activity/ui-hd-hscs-bt.png");
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId);
		_endTime = LogicUtils.DateTimeToUnixTimeStamp(readOnlyDictionary.get_Item("close_time"));
		string[] array = readOnlyDictionary.get_Item("custom_param").Split(';');
		for (int i = 3; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent[i - 3].gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui-hd-hscs-zs");
		}
		Desc.text = readOnlyDictionary.get_Item("desc").ToString();
		StartCoroutine(ShowCD());
		List<int> list = ActivitySceneCtrl.CheakDoubleActivityTimes(int.Parse(array[0]));
		DoubleTImes.text = HotBehaviour.LANG("2247") + $"({list.get_Item(0)}/{list.get_Item(1)})";
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
		}
		else if (!FeatureUnlockManager.FeatureLocked(FeatureType.GoodsChapter, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterScene, 5);
		}
	}

	protected IEnumerator ShowCD()
	{
		while (true)
		{
			int deltaS = (int)(_endTime - RpcClient.inst.ServerTime);
			Time.text = string.Format(HotBehaviour.LANG("1378"), (deltaS / 86400).ToString(), (deltaS % 86400 / 3600).ToString("00"));
			yield return new WaitForSeconds(1f);
		}
	}
}
