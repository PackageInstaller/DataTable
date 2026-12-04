using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MailDetailPanel : UIBaseNode
{
	protected class UIB_UIN_MailDetailPanel
	{
		public ExText textTitle { get; protected set; }

		public ExButtonBack btnClose { get; protected set; }

		public ExHrefText textContent { get; protected set; }

		public ExText textSender { get; protected set; }

		public ExText textSendTime { get; protected set; }

		public ExLoopHorizontalScrollRect rewardLoopScrollRect { get; protected set; }

		public ExButton btnDel { get; protected set; }

		public ExButton btnGet { get; protected set; }

		public GameObject rewardItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTitle", out var value);
			textTitle = value;
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value2);
			btnClose = value2;
			__binding.TryGetVariableValue<ExHrefText>("textContent", out var value3);
			textContent = value3;
			__binding.TryGetVariableValue<ExText>("textSender", out var value4);
			textSender = value4;
			__binding.TryGetVariableValue<ExText>("textSendTime", out var value5);
			textSendTime = value5;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("rewardLoopScrollRect", out var value6);
			rewardLoopScrollRect = value6;
			__binding.TryGetVariableValue<ExButton>("btnDel", out var value7);
			btnDel = value7;
			__binding.TryGetVariableValue<ExButton>("btnGet", out var value8);
			btnGet = value8;
			__binding.TryGetVariableValue<GameObject>("rewardItem", out var value9);
			rewardItem = value9;
		}
	}

	private LoopScrollAdapter<UIN_OneItem> loopRewardList;

	private List<Match> _textLinks = new List<Match>();

	protected UIB_UIN_MailDetailPanel ui { get; set; }

	public MailSimplePOD mailSimplePOD { get; set; }

	public MailPOD mailPOD { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MailDetailPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		loopRewardList = InitLoopScroll<UIN_OneItem>(ui.rewardLoopScrollRect, OnRewardChanged);
		ui.textContent.AddHrefParser(HyperlinkParsing);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_textLinks.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.AddClickEvent(OnBtnClose_Clicked);
		ui.btnGet.AddClickEvent(OnBtnGet_Clicked);
		ui.btnDel.AddClickEvent(OnBtnDelete_Clicked);
		ui.textContent.AddClickListener(OnClickText);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ui.textContent.RemoveHrefParser(HyperlinkParsing);
		mailPOD = null;
		mailSimplePOD = null;
		loopRewardList = null;
	}

	public void Show(MailSimplePOD data)
	{
		mailSimplePOD = data;
		SendReadMail(mailSimplePOD).Forget();
	}

	private async UniTaskVoid SendReadMail(MailSimplePOD mailSimplePOD)
	{
		CNetMail.ReadMailResultData readMailResultData = await MailModule.NetCore.CS_readMail(mailSimplePOD.id);
		if (!readMailResultData.IsSuccess)
		{
			return;
		}
		UIMail uIMail = belongWindow as UIMail;
		if (!isDisposed && uIMail != null && uIMail.isActive && this.mailSimplePOD == mailSimplePOD)
		{
			mailPOD = readMailResultData.mail;
			CfgMail cfgMail = TableCenter.mail.Get(mailSimplePOD.cid);
			mailSimplePOD.isRead = mailPOD.isRead;
			ui.textSender.text = string.Format(cfgMail.Sender, mailPOD.sender);
			string text = string.Empty;
			try
			{
				string content = cfgMail.Content;
				object[] args = mailPOD.content.Split('|');
				text = string.Format(content, args);
			}
			catch (Exception)
			{
				LogGame.LogError($"[mail]邮件内容填充错误，cfgId = {cfgMail.Id} Content={cfgMail.Content} 参数：{mailPOD.content}");
			}
			ui.textContent.supportRichText = true;
			ui.textContent.text = text;
			ui.textTitle.text = string.Format(cfgMail.Title, mailPOD.title);
			ui.textSendTime.text = Singleton<GameServerModule>.Instance.GetDateTime(mailPOD.createTime).ToString("yyyy-MM-dd");
			RefreshPanel();
			uIMail.MailListPanel.Hide();
			Show();
		}
	}

	private void OnClickText(ExHrefText text, int arg2, string arg3, Vector2 screenPos)
	{
		if (arg2 == 1)
		{
			Application.OpenURL(arg3);
		}
	}

	private string HyperlinkParsing(string strContent, ExHrefText exHrefText)
	{
		MatchCollection matchCollection = new Regex("url\\(([^,]+),([^)]+)\\)").Matches(strContent);
		string text = strContent;
		foreach (Match item in matchCollection)
		{
			if (item.Success)
			{
				string arg = item.Groups.get_Item(1).Value.Trim();
				string arg2 = item.Groups.get_Item(2).Value.Trim();
				string newValue = string.Format(HrefParseUtil.parseText, 1, arg2, arg);
				text = text.Replace(item.Value, newValue);
			}
		}
		return text;
	}

	private void OnBtnClose_Clicked()
	{
		Hide();
		(belongWindow as UIMail).MailListPanel.Show(bIsFirstIn: false);
	}

	private void OnBtnGet_Clicked()
	{
		if (!mailSimplePOD.canGetItem)
		{
			return;
		}
		int num = 0;
		if (mailPOD.itemList != null && mailPOD.itemList.Count > 0)
		{
			foreach (ItemShowPOD item in mailPOD.itemList)
			{
				if (item.cid == 4)
				{
					num += item.num;
				}
			}
		}
		if (num > 0 && Singleton<ExchangeModule>.Instance.EneryIsReachStoragelimit(num))
		{
			NoticeModule.ShowNotice(20133, () =>
			{
				SendPickUp().Forget();
			});
		}
		else
		{
			SendPickUp().Forget();
		}
	}

	private void OnBtnDelete_Clicked()
	{
		if (!mailSimplePOD.canGetItem)
		{
			SendDeleteMail().Forget();
		}
	}

	private void RefreshPanel()
	{
		ui.rewardItem.SetActive(mailSimplePOD.itemList.Count > 0);
		ui.btnDel.SetActive(!mailSimplePOD.canGetItem);
		ui.btnGet.SetActive(mailSimplePOD.canGetItem);
		loopRewardList.RefillCells(mailPOD.itemList.Count);
	}

	private async UniTaskVoid SendPickUp()
	{
		List<long> list = ListPool<long>.Get();
		list.Clear();
		list.Add(mailPOD.id);
		CNetMail.PickUpResultData pickUpResultData = await MailModule.NetCore.CS_pickUp(list);
		ListPool<long>.Put(list);
		if (pickUpResultData.IsSuccess)
		{
			mailPOD.isGotItem = true;
			mailSimplePOD.canGetItem = false;
			NoticeModule.ShowUIItemGet(pickUpResultData.getItems);
			RefreshPanel();
		}
	}

	private async UniTaskVoid SendDeleteMail()
	{
		List<long> list = ListPool<long>.Get();
		list.Clear();
		list.Add(mailPOD.id);
		CNetMail.DeleteMailResultData deleteMailResultData = await MailModule.NetCore.CS_deleteMail(list);
		ListPool<long>.Put(list);
		if (deleteMailResultData.IsSuccess)
		{
			UIMail obj = belongWindow as UIMail;
			obj.MailListPanel.DeleteOne(mailPOD.id);
			Hide();
			obj.MailListPanel.Show(bIsFirstIn: false);
		}
	}

	private void OnRewardChanged(UIN_OneItem item, int index)
	{
		ItemShowPOD itemShowPOD = mailPOD.itemList.get_Item(index);
		item.Show(itemShowPOD.cid, itemShowPOD.num);
		item.SetGray(mailPOD.isGotItem);
	}
}
