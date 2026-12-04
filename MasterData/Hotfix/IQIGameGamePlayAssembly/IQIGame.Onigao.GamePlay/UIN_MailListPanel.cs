using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MailListPanel : UIBaseNode
{
	protected class UIB_UIN_MailLIstPanel
	{
		public GameObject tips { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public ExButton btnDel { get; protected set; }

		public ExButton btnGet { get; protected set; }

		public GameObject emptyTips { get; protected set; }

		public GameObject butList { get; protected set; }

		public ExText totalNum { get; protected set; }

		public ExText unreadNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("tips", out var value);
			tips = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value2);
			loopVerticalScrollRect = value2;
			__binding.TryGetVariableValue<ExButton>("btnDel", out var value3);
			btnDel = value3;
			__binding.TryGetVariableValue<ExButton>("btnGet", out var value4);
			btnGet = value4;
			__binding.TryGetVariableValue<GameObject>("emptyTips", out var value5);
			emptyTips = value5;
			__binding.TryGetVariableValue<GameObject>("butList", out var value6);
			butList = value6;
			__binding.TryGetVariableValue<ExText>("totalNum", out var value7);
			totalNum = value7;
			__binding.TryGetVariableValue<ExText>("unreadNum", out var value8);
			unreadNum = value8;
		}
	}

	private bool _isRequestingMail;

	private LoopScrollAdapter<UIN_MailCell> loopCells;

	private List<MailSimplePOD> mailDataList;

	private UIB_UIN_MailLIstPanel ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MailLIstPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		loopCells = InitLoopScroll<UIN_MailCell>(ui.loopVerticalScrollRect, OnMailCellChanged);
		loopCells.InitSelector(UnitSelectType.ByExButton, OnMailCellSelected);
		ui.btnDel.onClick.AddListener(OnBtnDelClicked);
		ui.btnGet.onClick.AddListener(OnBtnGetClicked);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_isRequestingMail = false;
	}

	protected override void OnDispose()
	{
		loopCells = null;
		mailDataList?.Clear();
		mailDataList = null;
	}

	public void Show(bool bIsFirstIn)
	{
		if (!_isRequestingMail)
		{
			SendMailGet(bIsFirstIn).Forget();
		}
	}

	private void RefreshPanel()
	{
		loopCells.RefillCells(mailDataList.Count, -1);
		if (mailDataList.Count == 0)
		{
			ui.emptyTips.SetActive(value: true);
			ui.butList.SetActive(value: false);
			ui.tips.SetActive(value: false);
		}
		else
		{
			ui.emptyTips.SetActive(value: false);
			ui.butList.SetActive(value: true);
			ui.tips.SetActive(value: true);
			ui.totalNum.text = $"{mailDataList.Count}/{TableCenter.global.MailNumLimit}";
			ui.unreadNum.text = CaculateUnreadNum().ToString();
		}
	}

	private async UniTaskVoid SendMailGet(bool bIsSendMailGet)
	{
		if (bIsSendMailGet)
		{
			try
			{
				_isRequestingMail = true;
				CNetMail.GetMailsResultData getMailsResultData = await MailModule.NetCore.CS_getMails(0);
				if (!getMailsResultData.IsSuccess)
				{
					return;
				}
				mailDataList = getMailsResultData.mailList;
				mailDataList.Sort((MailSimplePOD mail1, MailSimplePOD mail2) =>
				{
					int num = mail2.canGetItem.CompareTo(mail1.canGetItem);
					if (num == 0)
					{
						num = mail2.createTime.CompareTo(mail1.createTime);
					}
					return num;
				});
			}
			finally
			{
				_isRequestingMail = false;
			}
		}
		Show();
		RefreshPanel();
	}

	private int CaculateUnreadNum()
	{
		int num = 0;
		for (int i = 0; i < mailDataList.Count; i++)
		{
			if (!mailDataList.get_Item(i).isRead)
			{
				num++;
			}
		}
		return num;
	}

	private async UniTaskVoid SendMailDelete()
	{
		if (mailDataList.Count == 0)
		{
			return;
		}
		List<long> list = ListPool<long>.Get();
		foreach (MailSimplePOD mailData in mailDataList)
		{
			if (mailData.isRead && !mailData.canGetItem)
			{
				list.Add(mailData.id);
			}
		}
		if (list.Count == 0)
		{
			ListPool<long>.Put(list);
			NoticeModule.ShowNoticeNoCall(20001);
			return;
		}
		CNetMail.DeleteMailResultData deleteMailResultData = await MailModule.NetCore.CS_deleteMail(list);
		ListPool<long>.Put(list);
		if (!deleteMailResultData.IsSuccess)
		{
			return;
		}
		foreach (long deleted in deleteMailResultData.deletedList)
		{
			DeleteOne(deleted);
		}
		RefreshPanel();
	}

	private void SendMailPickUp()
	{
		if (mailDataList.Count == 0)
		{
			return;
		}
		int num = 0;
		List<long> list = ListPool<long>.Get();
		foreach (MailSimplePOD mailData in mailDataList)
		{
			if (!mailData.canGetItem)
			{
				continue;
			}
			list.Add(mailData.id);
			if (mailData.itemList == null || mailData.itemList.Count <= 0)
			{
				continue;
			}
			foreach (ItemShowPOD item in mailData.itemList)
			{
				if (item.cid == 4)
				{
					num += item.num;
				}
			}
		}
		if (list.Count == 0)
		{
			ListPool<long>.Put(list);
			NoticeModule.ShowNoticeNoCall(20002);
		}
		else if (num > 0 && Singleton<ExchangeModule>.Instance.EneryIsReachStoragelimit(num))
		{
			NoticeModule.ShowNotice(20133, () =>
			{
				PickAll(list).Forget();
			});
		}
		else
		{
			PickAll(list).Forget();
		}
	}

	private async UniTaskVoid PickAll(List<long> list)
	{
		CNetMail.PickUpResultData pickUpResultData = await MailModule.NetCore.CS_pickUp(list);
		ListPool<long>.Put(list);
		if (!pickUpResultData.IsSuccess)
		{
			return;
		}
		foreach (long picked in pickUpResultData.pickedList)
		{
			foreach (MailSimplePOD mailData in mailDataList)
			{
				if (mailData.id == picked)
				{
					mailData.isRead = true;
					mailData.canGetItem = false;
					break;
				}
			}
		}
		NoticeModule.ShowUIItemGet(pickUpResultData.getItems);
		RefreshPanel();
	}

	private void OnBtnDelClicked()
	{
		SendMailDelete().Forget();
	}

	private void OnBtnGetClicked()
	{
		SendMailPickUp();
	}

	private void OnMailCellChanged(UIN_MailCell item, int index)
	{
		item.Show(mailDataList.get_Item(index));
	}

	private void OnMailCellSelected(int index, UIN_MailCell item, bool isOn)
	{
		if (isOn)
		{
			ViewMailDetail(item.mailSimplePOD);
		}
	}

	private void ViewMailDetail(MailSimplePOD mailData)
	{
		(belongWindow as UIMail).MailDetailPanel.Show(mailData);
	}

	public void DeleteOne(long nMailUid)
	{
		foreach (MailSimplePOD mailData in mailDataList)
		{
			if (mailData.id == nMailUid)
			{
				mailDataList.Remove(mailData);
				break;
			}
		}
	}
}
