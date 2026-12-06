using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoticeTittleItemCtrl : HotBehaviour
{
	public GameObject LightBG;

	public Text LightDateMonth;

	public Text LightDateDay;

	public Text LightTitle;

	public GameObject HideBG;

	public Text HideDateMonth;

	public Text HideDateDay;

	public Text HideTitle;

	public GameObject Light;

	private CallBackDicStringString _callback;

	public bool _isRead;

	private string _id;

	private bool _isOnBefore;

	private Dictionary<string, string> dic = new Dictionary<string, string>();

	public static NoticeTittleItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Notice/NoticeTittleItem", -1, string.Empty).GetHotComponent<NoticeTittleItemCtrl>();
	}

	public void Init(Dictionary<string, object> item, CallBackDicStringString callback)
	{
		_callback = callback;
		string text = ChangeTime(item.get_Item("startTime").ToString());
		string[] array = text.Split('/');
		LightDateMonth.text = array[0];
		LightDateDay.text = array[1];
		string text2 = item.get_Item("short_title").ToString();
		LightTitle.text = text2;
		HideDateMonth.text = array[0];
		HideDateDay.text = array[1];
		HideTitle.text = text2;
		_id = item.get_Item("id").ToString();
		gameObject.GetComponent<Toggle>().onValueChanged.AddListener(OnClickUse);
		if (Cookie.GetPublic("NoticeId_" + _id, "-1") == "-1")
		{
			_isRead = false;
		}
		else
		{
			_isRead = true;
		}
		OnClickUse(gameObject.GetComponent<Toggle>().isOn);
		RedPoint.Show(Light.transform);
		Light.SetActive(!_isRead);
	}

	private string ChangeTime(string time)
	{
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds(double.Parse(time)).ToString("MM/dd");
	}

	private void OnClickUse(bool isOn)
	{
		if (isOn && isOn != _isOnBefore)
		{
			HideBG.SetActive(value: false);
			LightBG.SetActive(value: true);
			Light.SetActive(value: false);
			_isOnBefore = isOn;
			Cookie.SetPublic("NoticeId_" + _id, RpcClient.inst.ServerTime.ToString());
			CallBack();
		}
		else if (!isOn)
		{
			HideBG.SetActive(value: true);
			LightBG.SetActive(value: false);
			_isOnBefore = isOn;
		}
	}

	private void CallBack()
	{
		if (_callback != null)
		{
			dic.Clear();
			dic.set_Item("id", _id);
			_callback(dic);
		}
	}
}
