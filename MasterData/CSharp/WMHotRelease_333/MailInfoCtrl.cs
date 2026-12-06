using System;
using System.Collections.Generic;
using Html2UnityRich;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MailInfoCtrl : HotBehaviour
{
	public Text Title;

	public TextMeshProUGUI ContentText;

	public Text Footer;

	public Text SendTimeText;

	public Text RemainTimeText;

	public GameObject ResAnchor;

	public GameObject GetButton;

	public GameObject IsGot;

	public GameObject Attachment;

	public GameObject Question;

	public RectTransform Scroll;

	public Text GetBtnText;

	private string _mailId;

	private string _res;

	private string _type;

	private string _isFinish;

	private CallbackVoid _callback;

	private bool isChange;

	private string _otherParam;

	public static MailInfoCtrl Show(GameObject parent, int sendTime, string mailId, bool isGet, int remainDays, Dictionary<string, object> dic, CallbackVoid callback)
	{
		MailInfoCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Mails/MailInfo", -1, string.Empty).GetHotComponent<MailInfoCtrl>();
		hotComponent.Init(sendTime, mailId, isGet, remainDays, dic, callback);
		return hotComponent;
	}

	public void Init(int sendTime, string mailId, bool isGet, int remainDays, Dictionary<string, object> dic, CallbackVoid callback)
	{
		_mailId = mailId;
		_callback = callback;
		if (dic.ContainsKey("_isFinish"))
		{
			_isFinish = dic.get_Item("_isFinish").ToString();
			if (!WMUtilPlatform.IsEditor)
			{
				Debug.LogError("_isFinish的值为:" + _isFinish);
			}
		}
		else if (!WMUtilPlatform.IsEditor)
		{
			Debug.LogError("没有_isFinish这个字段");
		}
		Title.text = dic.get_Item("content_head").ToString();
		Footer.text = dic.get_Item("content_footer").ToString();
		_otherParam = dic.get_Item("other_param").ToString();
		RemainTimeText.text = remainDays + HotBehaviour.LANG("556");
		HtmlNode htmlNode = Html2UnityRichMgr.CreateHtmlRootNode(dic.get_Item("content_body").ToString()).ToPropNode().ToUnityRichNode();
		string text = htmlNode.ToTextProRichText();
		if (string.IsNullOrEmpty(text))
		{
			ContentText.text = dic.get_Item("content_body").ToString();
		}
		else
		{
			ContentText.text = text;
		}
		RichTextClick.Init(ContentText).DisposeRichText();
		ContentText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, ContentText.preferredHeight);
		SendTimeText.text = SpecifiedTimeMan(sendTime);
		SendTimeText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SendTimeText.preferredWidth);
		string text2 = dic.get_Item("content_footer").ToString();
		_res = dic.get_Item("awards").ToString();
		_type = dic.get_Item("type").ToString();
		GetBtnText.text = HotBehaviour.LANG((!(_type == "monthCard")) ? "549" : "2018");
		if (_type == "question")
		{
			if (_isFinish == "0")
			{
				IsGot.SetActive(isGet);
				Question.SetActive(!isGet);
				GetButton.SetActive(value: false);
			}
			else if (_isFinish == "1")
			{
				IsGot.SetActive(isGet);
				GetButton.SetActive(!isGet);
				Question.SetActive(value: false);
			}
		}
		else if (_type == "monthCard")
		{
			GetButton.SetActive(value: true);
			IsGot.SetActive(value: false);
			Question.SetActive(value: false);
		}
		if (string.IsNullOrEmpty(_res))
		{
			Attachment.SetActive(value: false);
			Scroll.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 740f);
		}
		else
		{
			Attachment.SetActive(value: true);
			if (_type != "question")
			{
				IsGot.SetActive(isGet);
				GetButton.SetActive(!isGet);
			}
			string[] array = _res.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResAnchor, null);
					string[] array2 = array[i].Split('-');
					string resId = array2[1];
					string resNum = array2[2];
					item.CommonShowRes(resId, resNum);
					if (isGet)
					{
						item.ShowCommonHaveGotMask();
					}
				}
			}
			RectTransform component = ResAnchor.GetComponent<RectTransform>();
			GridLayoutGroup component2 = ResAnchor.GetComponent<GridLayoutGroup>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(component);
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component2.preferredWidth + (float)component2.padding.left);
		}
		RpcClient.inst.On("MAIL_AWARDS", (object rst) =>
		{
			Debug.Log("收到调查问卷推送");
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			OnClickGet();
			if (!string.IsNullOrEmpty(LoginNeteaseHelper.questionUUID))
			{
				AlertManager.HideLoading(LoginNeteaseHelper.questionUUID);
				LoginNeteaseHelper.questionUUID = string.Empty;
			}
		}, this);
	}

	public static string SpecifiedTimeMan(int sendTime)
	{
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds(sendTime).ToString("yyyy/MM/dd HH:mm");
	}

	public void OnClickGet()
	{
		if (_type == "monthCard")
		{
			WMSceneManager.inst.Forward(Scenes.ShopMainScene, 0 + "_1");
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("mailId", (object)_mailId);
		dictionary.set_Item("operateType", (object)1);
		RpcClient.inst.RpcWait("main.logic_mail.on_operateMail", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (bool.Parse(dictionary2.get_Item("isGetAward").ToString()))
			{
				GetRes(new ResFinalData
				{
					ResList = (dictionary2.get_Item("resItem") as List<object>)
				});
			}
		}, (string err) =>
		{
			Debug.LogError(err);
		});
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_mail_1);
	}

	public void OnClickQuestion()
	{
		string text = "&uid=" + LocalPlayer.inst.model.userID + "&mail_id=" + _mailId + "&sever=" + LoginBase.inst.lastLoginRst.groupId;
		Application.OpenURL(_otherParam + text);
	}

	private void GetRes(ResFinalData data)
	{
		CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false);
		IsGot.SetActive(value: true);
		GetButton.SetActive(value: false);
		Question.SetActive(value: false);
		isChange = true;
		if (_callback != null && isChange)
		{
			_callback();
		}
	}

	private void OnDisable()
	{
		RpcClient.inst.RemoveOn("MAIL_AWARDS", this);
	}
}
