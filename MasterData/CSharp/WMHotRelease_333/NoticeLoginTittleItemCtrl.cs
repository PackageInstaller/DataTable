using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoticeLoginTittleItemCtrl : HotBehaviour
{
	public GameObject LightBG;

	public Text LightText;

	public GameObject HideBG;

	public Text HideText;

	public GameObject Light;

	private CallBackDicStringString _callback;

	private bool _isRead;

	private string _id;

	private string _tittle;

	private bool _isOnBefore;

	private Dictionary<string, string> dic = new Dictionary<string, string>();

	public static NoticeLoginTittleItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Notice/NoticeLoginTittleItem", -1, string.Empty).GetHotComponent<NoticeLoginTittleItemCtrl>();
	}

	public void Init(Dictionary<string, object> item, CallBackDicStringString callback)
	{
		_callback = callback;
		string text = ChangeTime(item.get_Item("startTime").ToString());
		LightText.text = text + " " + item.get_Item("short_title").ToString();
		HideText.text = text + " " + item.get_Item("short_title").ToString();
		_id = item.get_Item("id").ToString();
		_tittle = item.get_Item("title").ToString();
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
		Light.SetActive(!_isRead);
	}

	private string ChangeTime(string time)
	{
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds(double.Parse(time)).ToString("dd-MM");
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
			dic.set_Item("tittle", _tittle);
			_callback(dic);
		}
	}
}
