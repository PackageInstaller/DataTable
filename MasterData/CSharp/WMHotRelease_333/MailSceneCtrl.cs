using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MailSceneCtrl : WMBaseDialog
{
	public RawImage Mask;

	public GameObject Scroll;

	public GameObject Group;

	public GameObject NoMails;

	public GameObject Info;

	public GameObject MailsNum;

	public Text MailsNumText;

	public GameObject Bottom;

	public Text NoMailsNumText;

	private bool _canGet;

	private bool _canDes;

	private string _nowMailId = string.Empty;

	private List<MailItemCtrl> _mailItems = new List<MailItemCtrl>();

	private int _nowChoseMail;

	private CallbackVoid _callbackHide;

	public static MailSceneCtrl Show(CallbackVoid callbackHide)
	{
		MailSceneCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Mails/MailScene", -1, string.Empty, isSetSizeZero: true).GetHotComponent<MailSceneCtrl>();
		hotComponent.Init(callbackHide);
		return hotComponent;
	}

	private void Init(CallbackVoid callbackHide)
	{
		_dialogLogName = "邮件界面";
		_callbackHide = callbackHide;
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		RequestMailInfo();
	}

	private void RequestMailInfo()
	{
		NoMails.SetActive(value: false);
		Group.transform.DestroyAllChildren();
		Info.transform.DestroyAllChildren();
		RpcClient.inst.RpcWait("main.logic_mail.on_getMailList", null, (object rst) =>
		{
			Dictionary<string, object> dic = rst as Dictionary<string, object>;
			AnalyzeAndRenderUI(dic);
		}, (string err) =>
		{
			Debug.LogError(err);
		});
	}

	private void AnalyzeAndRenderUI(Dictionary<string, object> dic)
	{
		_mailItems.Clear();
		object obj = dic.get_Item("mailMaxCount");
		List<object> list = dic.get_Item("mailDatas") as List<object>;
		if (list.Count == 0)
		{
			NoMails.SetActive(value: true);
			MailsNum.SetActive(value: false);
			Bottom.SetActive(value: false);
			NoMailsNumText.text = "<color=#ea6d08>" + list.Count + "</color>/" + obj;
			_canGet = false;
			_canDes = false;
			return;
		}
		MailsNumText.text = list.Count + "/" + obj;
		MailsNum.SetActive(value: true);
		Bottom.SetActive(value: true);
		for (int i = 0; i < list.Count; i++)
		{
			Dictionary<string, object> dictionary = list.get_Item(i) as Dictionary<string, object>;
			bool flag = bool.Parse(dictionary.get_Item("isGet").ToString());
			bool flag2 = bool.Parse(dictionary.get_Item("isRead").ToString());
			string text = dictionary.get_Item("type").ToString();
			if (!flag2)
			{
			}
			if (flag && !_canDes)
			{
				_canDes = true;
			}
			if (!flag && !_canGet && text != "question")
			{
				_canGet = true;
			}
			MailItemCtrl mailItemCtrl = MailItemCtrl.Show(Group);
			mailItemCtrl.Init(Group, dictionary, i, (Dictionary<string, object> back) =>
			{
				if (_nowMailId != back.get_Item("mailId").ToString())
				{
					_nowMailId = back.get_Item("mailId").ToString();
					_nowChoseMail = int.Parse(back.get_Item("index").ToString());
					OnClickShowMail(int.Parse(back.get_Item("sendTime").ToString()), back.get_Item("mailId").ToString(), bool.Parse(back.get_Item("isGet").ToString()), int.Parse(back.get_Item("remainDays").ToString()));
				}
				if (bool.Parse(back.get_Item("canDes").ToString()))
				{
					_canDes = true;
				}
			});
			_mailItems.Add(mailItemCtrl);
		}
		_mailItems.get_Item(_nowChoseMail).ItemToggle.isOn = true;
	}

	public void OnClickShowMail(int sendTime, string mailId, bool isGet, int remainDays)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("mailId", (object)mailId);
		RpcClient.inst.RpcWait("main.logic_mail.on_getMailContent", dictionary, (object rst) =>
		{
			Info.transform.DestroyAllChildren();
			Dictionary<string, object> dic = rst as Dictionary<string, object>;
			MailInfoCtrl mailInfoCtrl = MailInfoCtrl.Show(Info, sendTime, mailId, isGet, remainDays, dic, () =>
			{
				_nowMailId = string.Empty;
				RequestMailInfo();
			});
		}, (string err) =>
		{
			Debug.LogError(err);
		});
	}

	public void DeleteReadMails()
	{
		if (_canDes)
		{
			_canDes = false;
			RpcClient.inst.RpcWait("main.logic_mail.on_deleteAllReadedMail", null, (object data) =>
			{
				_nowMailId = string.Empty;
				_nowChoseMail = 0;
				RequestMailInfo();
			}, (string err) =>
			{
				Debug.LogError("当前删除邮件失败");
			});
		}
	}

	public void GetAllMails()
	{
		if (!_canGet)
		{
			return;
		}
		_canGet = false;
		RpcClient.inst.RpcWait("main.logic_mail.on_getAllMailAward", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			ResFinalData resFinalData = new ResFinalData();
			if (!string.IsNullOrEmpty(dictionary.get_Item("awardsForShow").ToString()))
			{
				resFinalData.ResList = dictionary.get_Item("awardsForShow") as List<object>;
				if (resFinalData.ResList.Count > 0)
				{
					CommonResSceneCtrl.inst.ShowAll(resFinalData, null, isDrawCard: false);
				}
				_nowMailId = string.Empty;
				RequestMailInfo();
			}
		}, (string err) =>
		{
			Debug.LogError(err);
		});
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_mail_2);
	}

	public void OnReturn()
	{
		HideDialog();
		if (_callbackHide != null)
		{
			_callbackHide();
		}
	}
}
