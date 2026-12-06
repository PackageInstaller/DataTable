using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;
using UnityEngine.Networking;

namespace GameLogic.UI;

public class UIComponent_mail : UIComponentBase
{
	private static readonly Color _REMAIN_DAY_COLOR = new Color(252f / 255f, 222f / 255f, 110f / 255f, 1f);

	[Header("通用部分")]
	public UILabel uiLabel_Title;

	public UILabel uiLabel_Sender;

	public UILabel uiLabel_RemainDays;

	[Header("物品组件")]
	public Transform trans_item;

	public Transform trans_defalut;

	[Header("是否接受模块")]
	public GameObject uiObj_Received;

	public GameObject uiObj_NotReceive;

	public Transform trans_receiveBtn;

	[Header("是否阅读模块")]
	public Transform uiTrans_Common;

	[Header("道具预览")]
	public UIComponent_RewardItem uiCom_reward;

	[HideInInspector]
	public ProtoData_Mail_BaseInfo _baseinfo;

	private bool _isOpen;

	private Ctrl_Mail _ctrlMail;

	private string _url;

	public int MailID => _baseinfo?.id ?? (-1);

	public bool IsOpen => _isOpen;

	public override void Reset()
	{
	}

	public void Init(ProtoData_Mail_BaseInfo mailbase)
	{
		_isOpen = false;
		_ctrlMail = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Mail>();
		_baseinfo = mailbase;
		if (_baseinfo != null)
		{
			InitData(_baseinfo);
			RefreshReceiveBg();
			SetMailIcon();
			SetRemainDay();
			RefreshMailRed();
		}
	}

	private void InitData(ProtoData_Mail_BaseInfo baseinfo)
	{
		SetMailTitle(baseinfo.title, 440);
		uiLabel_Sender.text = baseinfo.senderName;
		string content = baseinfo.content;
		int num = content.IndexOf("$$");
		int num2 = content.LastIndexOf("$$");
		if (num != -1 && num2 != -1)
		{
			content = content.Remove(num, num2 - num + 2);
		}
	}

	public override void DoClick()
	{
		if (_baseinfo == null)
		{
			return;
		}
		if (_ctrlMail.IsExpired(_baseinfo.id))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UIComponent_Mail_Expired"));
		}
		else if (!_ctrlMail.onTween)
		{
			base.DoClick();
			if (_baseinfo.status == 0)
			{
				Singleton<MailManager>.Get().ReadMail(_baseinfo.id);
				_baseinfo.status = 1;
			}
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ReadMail });
			Singleton<SignalManager>.Get().Find<Signal_UIPop_ReadMail_InitPanel>()?.Invoke(_baseinfo, this);
		}
	}

	public void CB_Receive()
	{
		if (_baseinfo != null)
		{
			Singleton<MailManager>.Get().Receive(_baseinfo.id, _baseinfo.type, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_Mail_RefreshList>()(null);
			});
		}
	}

	public void SetRemainDay(bool expired = false)
	{
		if (expired)
		{
			uiLabel_RemainDays.text = GLMisc.StringText("UI_MailText2");
			return;
		}
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_MAIL_EX_TIME);
		DateTime dateTime = Misc.Timestamp2DateTime(_baseinfo.created_at / 1000).AddDays(num);
		TimeSpan timeSpan = dateTime - DateTime.Now;
		if (timeSpan.Days > 0)
		{
			uiLabel_RemainDays.text = Localization.Get("CS_AutoExportText141") + timeSpan.Days + Localization.Get("CS_AutoExportText142");
			return;
		}
		if (timeSpan.Hours > 0)
		{
			uiLabel_RemainDays.text = Localization.Get("CS_AutoExportText141") + timeSpan.Hours + Localization.Get("CS_AutoExportText144");
			return;
		}
		int num2 = Math.Max(timeSpan.Minutes, 1);
		uiLabel_RemainDays.text = Localization.Get("CS_AutoExportText141") + num2 + Localization.Get("CS_AutoExportText146");
	}

	private void SetUrl()
	{
		if (_baseinfo.content != null)
		{
			_baseinfo.content.IndexOf("$$", StringComparison.Ordinal);
			_baseinfo.content.LastIndexOf("$$", StringComparison.Ordinal);
		}
	}

	private void SetMailIcon()
	{
		if (_baseinfo._itemList == null || _baseinfo._itemList.Length == 0)
		{
			GLMisc.SetActive(trans_item, in_enable: false);
			GLMisc.SetActive(trans_defalut, in_enable: true);
			return;
		}
		GLMisc.SetActive(trans_item, in_enable: true);
		GLMisc.SetActive(trans_defalut, in_enable: false);
		ProtoData_Mail_Item protoData_Mail_Item = _baseinfo.itemList[0];
		GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Mail_Item.cItemId);
		uiCom_reward.RefreshData(itemData, protoData_Mail_Item.itemNum, () =>
		{
			CommonUI.ShowCommonItemTips(itemData);
		});
	}

	public void RefreshReceiveBg()
	{
		if (_baseinfo._itemList != null && _baseinfo._itemList.Length != 0)
		{
			if (_baseinfo.status == 2)
			{
				GLMisc.SetActive(uiObj_Received, in_enable: true);
				GLMisc.SetActive(uiObj_NotReceive, in_enable: false);
				GLMisc.SetActive(trans_receiveBtn, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_Received, in_enable: false);
				GLMisc.SetActive(uiObj_NotReceive, in_enable: true);
				GLMisc.SetActive(trans_receiveBtn, in_enable: true);
			}
		}
		else if (_baseinfo.status != 0)
		{
			GLMisc.SetActive(uiObj_Received, in_enable: true);
			GLMisc.SetActive(trans_receiveBtn, in_enable: false);
			GLMisc.SetActive(uiObj_NotReceive, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_Received, in_enable: false);
			GLMisc.SetActive(trans_receiveBtn, in_enable: false);
			GLMisc.SetActive(uiObj_NotReceive, in_enable: true);
		}
	}

	private void SetMail(int type, int status)
	{
		RefreshReceiveBg();
	}

	private void SetMailTitle(string title, int inMAXLength)
	{
		if (string.IsNullOrEmpty(title))
		{
			return;
		}
		if (inMAXLength < 0)
		{
			uiLabel_Title.text = title;
			return;
		}
		string text = string.Empty;
		for (int i = 0; i < title.Length; i++)
		{
			text += title.get_Chars(i);
			if (GLMisc.GetStringWidthByFont(uiLabel_Title.trueTypeFont, text, 44) > inMAXLength)
			{
				text += "...";
				break;
			}
		}
		uiLabel_Title.text = text;
	}

	public void RefreshMailRed()
	{
		bool active = Singleton<RedManager>.Get().CheckMailIsExistRed(_baseinfo.id);
		GLMisc.SetRedPoint(uiTrans_Common, active, 490, 145);
	}

	public void MailExpired()
	{
		SetRemainDay(expired: true);
	}

	private void Open()
	{
	}

	public void Close()
	{
	}

	public void OpenUrl()
	{
		if (_url != null)
		{
			ChannelSDKBridge.OpenURL(new UnityWebRequest(_url).url);
		}
	}

	public void ReceiveEvent()
	{
		_baseinfo.status = 2;
		RefreshReceiveBg();
		RefreshMailRed();
	}

	public void CallBackReceive()
	{
		_baseinfo.status = 2;
		SetMail(2, 2);
	}
}
