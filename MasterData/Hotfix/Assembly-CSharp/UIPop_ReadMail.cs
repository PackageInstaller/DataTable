using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_ReadMail : UIBase
{
	public static readonly string URL_TOKEN_START = "[url]";

	private static readonly string _URL_TOKEN_END = "[-]";

	private static readonly string _URL_SPLIT = "|";

	private static readonly string _URL_COLOR = "[20f020]";

	private static readonly string _URL_POSTFIX = "?openid=";

	[Header("基础信息")]
	public UILabel label_sendName;

	public UILabel label_sendTime;

	public UILabel label_endTime;

	public UILabel lable_title;

	public UILabel label_name;

	[Header("没有道具")]
	public Transform trans_NoItemPanel;

	public UILabel label_NoItemContent;

	[Header("有道具")]
	public Transform trans_HaveItemPanel;

	public UILabel label_HaveItemContent;

	public Transform trans_itemList_Left;

	public Transform trans_Getted;

	public Transform trans_Get;

	public UIScrollView scrollView;

	[Header("URL")]
	public BoxCollider uiCollider_url_HaveItem;

	public BoxCollider uiCollider_url_NoItem;

	private string _url = "";

	private ProtoData_Mail_BaseInfo _mail_BaseInfo;

	private List<GameObject> itemObjList = new List<GameObject>();

	private UIComponent_mail _mail;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_ReadMail_InitPanel>(InitPanel);
	}

	public override void Term()
	{
		base.Term();
		ReleaseItems();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_ReadMail_InitPanel>(InitPanel);
	}

	public void InitPanel(ProtoData_Mail_BaseInfo mailbase, UIComponent_mail compMail)
	{
		_mail_BaseInfo = mailbase;
		_mail = compMail;
		if (_mail_BaseInfo == null)
		{
			CB_BottomBack();
			return;
		}
		RefreshBaseInfo();
		if (mailbase._itemList != null && mailbase._itemList.Length != 0)
		{
			RefreshHaveItemPanel();
			GLMisc.SetActive(trans_NoItemPanel, in_enable: false);
			GLMisc.SetActive(trans_HaveItemPanel, in_enable: true);
		}
		else
		{
			SetMailReaded();
			GLMisc.SetActive(trans_HaveItemPanel, in_enable: false);
			GLMisc.SetActive(trans_NoItemPanel, in_enable: true);
		}
	}

	public void RefreshBaseInfo()
	{
		if (_mail_BaseInfo != null)
		{
			GLMisc.SetText(lable_title, Localization.Get("CS_AutoExportText147"));
			GLMisc.SetText(label_name, _mail_BaseInfo.title);
			string timeDateType = GLMisc.GetTimeDateType1(_mail_BaseInfo.created_at);
			GLMisc.SetText(label_sendTime, timeDateType);
			GLMisc.SetText(label_sendName, _mail_BaseInfo.senderName);
			GLMisc.SetText(label_endTime, GetRemainDay(_mail_BaseInfo.created_at));
			string mailContent = GetMailContent(_mail_BaseInfo.content);
			GLMisc.SetText(label_HaveItemContent, GetMailUrlContent(mailContent, out _url));
			GLMisc.SetText(label_NoItemContent, GetMailUrlContent(mailContent, out _url));
			SetUrl(_url);
		}
	}

	private void SetUrl(string _url)
	{
		uiCollider_url_HaveItem.enabled = false;
		uiCollider_url_NoItem.enabled = false;
		if (!_url.IsNullOrEmpty())
		{
			uiCollider_url_HaveItem.enabled = true;
			uiCollider_url_NoItem.enabled = true;
		}
	}

	public void RefreshHaveItemPanel()
	{
		ReleaseItems();
		int num = _mail_BaseInfo._itemList.Length;
		for (int i = 0; i < num; i++)
		{
			ProtoData_Mail_Item protoData_Mail_Item = _mail_BaseInfo._itemList[i];
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_itemList_Left);
			if (uIComponent != null)
			{
				GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Mail_Item.cItemId);
				uIComponent.RefreshData(itemData, protoData_Mail_Item.itemNum, () =>
				{
					CommonUI.ShowCommonItemTips(itemData);
				});
			}
		}
		if (_mail_BaseInfo.status == 1)
		{
			GLMisc.SetActive(trans_Get, in_enable: true);
			GLMisc.SetActive(trans_Getted, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_Get, in_enable: false);
			GLMisc.SetActive(trans_Getted, in_enable: true);
		}
	}

	private void SetMailReaded()
	{
		if (_mail_BaseInfo.status != 2)
		{
			Singleton<MailManager>.Get().Receive(_mail_BaseInfo.id, _mail_BaseInfo.type, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_Mail_RefreshList>()(null);
			});
		}
	}

	public void Click_Sure()
	{
		if (_mail_BaseInfo.status != 2)
		{
			Singleton<MailManager>.Get().Receive(_mail_BaseInfo.id, _mail_BaseInfo.type, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_Mail_RefreshList>()(null);
				CB_BottomBack();
			});
		}
	}

	public void Click_Url()
	{
		if (!_url.IsNullOrEmpty() && Singleton<PlayerManager>.Get().Master != null)
		{
			string text = Singleton<PlayerManager>.Get().Master.UserID.ToString();
			ChannelSDKBridge.OpenURL(_url + _URL_POSTFIX + text + "@" + Misc.GenerateChecksum(text, "VRG"));
		}
	}

	private string GetMailContent(string mailContent)
	{
		string input = string.Empty;
		if (!mailContent.IsNullOrEmpty())
		{
			int num = mailContent.IndexOf("$$");
			int num2 = mailContent.LastIndexOf("$$");
			if (num != -1 && num2 != -1)
			{
				mailContent = mailContent.Remove(num, num2 - num + 2);
			}
			input = mailContent;
		}
		return Regex.Replace(input, "\\\\n", "\n");
	}

	private string GetMailUrlContent(string mailContent, out string out_url)
	{
		string text = "";
		out_url = "";
		if (!mailContent.IsNullOrEmpty())
		{
			text = mailContent;
			int num = text.IndexOf(URL_TOKEN_START);
			int num2 = text.IndexOf(_URL_SPLIT);
			int num3 = text.IndexOf(_URL_TOKEN_END);
			if (num >= 0 && num3 >= 0 && num2 >= 0 && num2 > num + URL_TOKEN_START.Length && num3 > num2 + _URL_SPLIT.Length)
			{
				out_url = text.Substring(num, num2 - num).Replace(URL_TOKEN_START, "");
				string text2 = text.Substring(num2 + 1, num3 - num2 - 1);
				string oldValue = text.Substring(num, num3 - num + _URL_TOKEN_END.Length);
				text = text.Replace(oldValue, _URL_COLOR + text2 + "[-]");
			}
		}
		return text;
	}

	public string GetRemainDay(long create_time)
	{
		string empty = string.Empty;
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_MAIL_EX_TIME);
		DateTime dateTime = Misc.Timestamp2DateTime(create_time / 1000).AddDays(num);
		TimeSpan timeSpan = dateTime - DateTime.Now;
		if (timeSpan.Days > 0)
		{
			return Localization.Get("CS_AutoExportText141") + timeSpan.Days + Localization.Get("CS_AutoExportText142");
		}
		if (timeSpan.Hours > 0)
		{
			return Localization.Get("CS_AutoExportText141") + timeSpan.Hours + Localization.Get("CS_AutoExportText144");
		}
		int num2 = Math.Max(timeSpan.Minutes, 1);
		return Localization.Get("CS_AutoExportText141") + num2 + Localization.Get("CS_AutoExportText146");
	}

	private void ReleaseItems()
	{
		for (int i = 0; i < itemObjList.Count; i++)
		{
			GLMisc.ReleaseItem(itemObjList.get_Item(i));
		}
		itemObjList.Clear();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
