using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MidAutumnFestivalSignPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleImage;

	public RawImage ResImage;

	public Text ResName;

	public Text ResNumber;

	public GameObject GetResButton;

	public GameObject AlreadGetResButton;

	public Text Time;

	private string _res;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImage, "Textures/Activity/ui-hd-zq-logo.png");
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		string text = LogicCache.DicCommonConfig.get_Item("midAutumn_festival_res").get_Item("value");
		_res = text.ToString();
		_activityId = activityId;
		string[] array = _res.Split('-');
		WMResourcesHelper.LoadTextureToRawImage(ResImage, "ResTexture/Res168/" + array[1] + ".png");
		ResNumber.text = array[2];
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(int.Parse(array[1]));
		ResName.text = readOnlyDictionary.get_Item("name");
		Time.text = HotBehaviour.LANG("2131") + HotHelper.TimeMan(WMUtilTime.GetTimeZone(), LocalPlayer.inst.model.activation_activity_ids.get_Item(_activityId), HotBehaviour.LANG("2132")) + "-" + HotHelper.TimeMan(WMUtilTime.GetTimeZone(), LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId), HotBehaviour.LANG("2132"));
		RpcClient.inst.RpcWait("main.logic_activity.on_one_day_sign_in", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("signIds") as Dictionary<string, object>;
			if (dictionary2.ContainsKey(activityId.ToString()) && bool.Parse(dictionary2.get_Item(activityId.ToString()).ToString()))
			{
				AlreadGetResButton.gameObject.SetActive(value: true);
				GetResButton.gameObject.SetActive(value: false);
			}
			else
			{
				AlreadGetResButton.gameObject.SetActive(value: false);
				GetResButton.gameObject.SetActive(value: true);
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("res", (object)_res);
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_activity.on_one_day_sign_in_get_awards", dictionary, (object rst) =>
		{
			CommonResSceneCtrl.inst.ShowItems(_res, (bool close) =>
			{
				AlreadGetResButton.gameObject.SetActive(value: true);
				GetResButton.gameObject.SetActive(value: false);
			}, isDrawCard: false);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}
}
