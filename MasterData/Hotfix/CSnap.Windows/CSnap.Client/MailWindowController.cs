using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class MailWindowController : AWindowController
{
	private MonoMailWindowController _monoData;

	private ModelMail _modelMail;

	private List<MailData> _mailDataList;

	private MailData cur_mailData;

	private bool isBtnLock;

	private List<UIToggleEx> _tabToggleList;

	private uint _timerId;

	private UIBlurStatic _uiBlur;

	private string[] BtnBgPath = new string[3] { "com_btn_9.png", "com_btn_10.png", "com_btn_12.png" };

	private Color[] BtnTxtColor = new Color[2]
	{
		Color.black,
		Color.white
	};

	protected override void OnOpen()
	{
		_mailDataList = CollectionPool<List<MailData>, MailData>.Get();
		InitTabToggleList();
		_monoData.ComTitleBar.SetReturnCallBack(OnClickBtnBack);
		Signals.Get<MailDataRefreshSignal>().AddListener(OnMailDataRefresh);
		Signals.Get<UI_TMPLink_Clicked>().AddListener(TMPLinkClicked);
		if (_uiBlur == null)
		{
			_uiBlur = _monoData.transGaussianBlur.GetComponent<UIBlurStatic>();
		}
		if (_modelMail == null)
		{
			_modelMail = ModelFacade4Lobby.GetModel<ModelMail>();
		}
		if (_modelMail.GetCurCategory() == 0)
		{
			_modelMail.SetCurCategory(1);
			OnMailDataRefresh(forceRe: true, 1, new MailTreasureShowInfo(needShow: false, isGetAll: false));
		}
		else
		{
			OnMailDataRefresh(forceRe: true, 1, new MailTreasureShowInfo(needShow: false, isGetAll: false));
		}
	}

	protected override void OnClose()
	{
		_modelMail.GetCurMailId();
		Signals.Get<MailDataRefreshSignal>().RemoveListener(OnMailDataRefresh);
		Signals.Get<UI_TMPLink_Clicked>().RemoveListener(TMPLinkClicked);
		cur_mailData = null;
		if (_mailDataList != null)
		{
			CollectionPool<List<MailData>, MailData>.Release(_mailDataList);
			_mailDataList = null;
		}
		DestroyTreasuerTimer();
		CollectionPool<List<UIToggleEx>, UIToggleEx>.Release(_tabToggleList);
	}

	private void InitTabToggleList()
	{
		_tabToggleList = CollectionPool<List<UIToggleEx>, UIToggleEx>.Get();
		_tabToggleList.Add(_monoData.togSystem.GetComponent<UIToggleEx>());
		_tabToggleList.Add(_monoData.togTreasure.GetComponent<UIToggleEx>());
		for (int i = 0; i < _tabToggleList.Count; i++)
		{
			int index = i;
			_tabToggleList.get_Item(i).onValueChanged.AddListener((bool isOn) =>
			{
				OnToggleValueChanged(index, isOn);
			});
		}
		_monoData.togTreasure.GetChild(3).gameObject.SetActive(value: false);
	}

	private void RefreshTab()
	{
		int curCategory = _modelMail.GetCurCategory();
		for (int i = 0; i < _tabToggleList.Count; i++)
		{
			UIToggleEx uIToggleEx = _tabToggleList.get_Item(i);
			uIToggleEx.toggle.SetIsOnWithoutNotify(i == curCategory - 1);
			uIToggleEx.SetIsOnWithoutNotify(i == curCategory - 1);
		}
		RefreshTreasureTime();
	}

	private void OpenTreasureAnimWindow(MailTreasureShowInfo showInfo)
	{
		if (showInfo == null || !showInfo.needShow)
		{
			return;
		}
		if (showInfo.isGetAll)
		{
			Vector3 position = _monoData.btnOnekeyReceive.GetComponent<RectTransform>().position;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SideCRBoxPanelController", new SideCRBoxData(position));
			return;
		}
		AUILoopCell item = _monoData.scrollViewItem.GetItem(0);
		if (!(item == null))
		{
			Vector3 position2 = item.GetComponent<RectTransform>().position;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SideCRBoxPanelController", new SideCRBoxData(position2));
		}
	}

	private void RefreshMailList(bool force)
	{
		bool flag = _mailDataList.Count == 0;
		UIUtils.SetActive(_monoData.goEmpty, flag);
		UIUtils.SetActive(_monoData.scrollView.gameObject, !flag);
		if (!flag && force)
		{
			_monoData.scrollView.UpdateScrollView(_mailDataList, 0);
			_monoData.scrollView.SetSelectChangeCallback(MailSelectCb);
			_monoData.scrollView.ScrollTo(0);
		}
		RefreshMailDetail();
	}

	private void MailSelectCb(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_modelMail.SetCurMailId(0, _mailDataList.get_Item(newIndex).mailId, shouldNotify: false);
			RefreshMailDetail();
		}
	}

	private void RefreshMailDetail()
	{
		cur_mailData = _modelMail.GetCurMailData();
		_ = cur_mailData;
		_monoData.imgMailContent.gameObject.SetActive(cur_mailData != null);
		if (cur_mailData == null)
		{
			_monoData.txtMailTitle.text = string.Empty;
			_monoData.txtMailType.text = string.Empty;
			_monoData.txtMailTime.text = string.Empty;
			UIUtils.SetActive(_monoData.btnDelete.gameObject, flag: false);
			UIUtils.SetActive(_monoData.btnReceive.gameObject, flag: false);
			return;
		}
		if (!cur_mailData.isRead)
		{
			_modelMail.Req_Read_Mail(cur_mailData.mailId);
		}
		UIUtils.SetActive(_monoData.contentEmptyRightList.gameObject, flag: false);
		_monoData.txtMailTitle.text = cur_mailData.GetMailTitle();
		_monoData.txtMailType.text = cur_mailData.GetSenderName();
		DateTime dateTime = Util.TimeStamp2DateTimeLocal(cur_mailData.creatTime);
		_monoData.txtMailTime.text = dateTime.ToString("yyyy-MM-dd HH:mm");
		bool flag = cur_mailData.attachStatus != E_Mail_Attach_Stat.None;
		_monoData.txtMail.text = cur_mailData.GetMailContent();
		_monoData.scrollViewItem.gameObject.SetActive(flag);
		_monoData.scrollViewItem.Clear();
		if (flag && cur_mailData.rewardList.Count > 0)
		{
			cur_mailData.rewardList.Sort(SortReward);
			_monoData.scrollViewItem.UpdateScrollView(cur_mailData.rewardList);
			_monoData.scrollViewItem.ScrollTo(0);
		}
		switch (cur_mailData.attachStatus)
		{
		case E_Mail_Attach_Stat.None:
			UIUtils.SetActive(_monoData.btnDelete.gameObject, flag: true);
			UIUtils.SetActive(_monoData.btnReceive.gameObject, flag: false);
			break;
		case E_Mail_Attach_Stat.NotGet:
			UIUtils.SetActive(_monoData.btnDelete.gameObject, flag: false);
			UIUtils.SetActive(_monoData.btnReceive.gameObject, flag: true);
			break;
		case E_Mail_Attach_Stat.Completed:
			UIUtils.SetActive(_monoData.btnDelete.gameObject, flag: true);
			UIUtils.SetActive(_monoData.btnReceive.gameObject, flag: false);
			break;
		case E_Mail_Attach_Stat.ShowOnly:
			UIUtils.SetActive(_monoData.btnDelete.gameObject, flag: true);
			UIUtils.SetActive(_monoData.btnReceive.gameObject, flag: false);
			break;
		}
		bool flag2 = cur_mailData.IsVIPMail();
		UIUtils.SetActive(_monoData.goPicture, flag2);
		UIUtils.SetActive(_monoData.btnNavigate.gameObject, cur_mailData.IsVIPMail());
		if (flag2)
		{
			UIUtils.SetImageAsync(cur_mailData.mailConfig.Iconid, _monoData.imgPic);
			_monoData.imgPic.SetNativeSize();
		}
	}

	private int SortReward(RewardData a, RewardData b)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)a.id);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get((int)b.id);
		if (itemsBase == null || itemsBase2 == null)
		{
			return (int)(a.id - b.id);
		}
		if (itemsBase.Quality == itemsBase2.Quality)
		{
			return (int)(a.id - b.id);
		}
		return itemsBase2.Quality - itemsBase.Quality;
	}

	private int MailCompare(MailData x, MailData y)
	{
		if (x.order != y.order)
		{
			return x.order - y.order;
		}
		if (x.creatTime != y.creatTime)
		{
			return (int)(y.creatTime - x.creatTime);
		}
		return (int)(y.mailId - x.mailId);
	}

	private void OnToggleValueChanged(int index, bool isOn)
	{
		int curCategory = _modelMail.GetCurCategory();
		if (!isOn || curCategory == index + 1)
		{
			return;
		}
		for (int i = 0; i < _tabToggleList.Count; i++)
		{
			if (index != i)
			{
				_tabToggleList.get_Item(i).SetIsOn(isOn: false);
				_tabToggleList.get_Item(i).toggle.SetIsOnWithoutNotify(value: false);
			}
		}
		_modelMail.SetCurCategory(index + 1);
		_modelMail.SetCurMailId(0, 0uL, shouldNotify: false);
		_modelMail.Req_Pull_Mail(index + 1);
	}

	private void RefreshTreasureTime()
	{
		DestroyTreasuerTimer();
		if (GetLatestTreasureMail() != null)
		{
			RefreshTreasureTimeContent();
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTreasureTimeContent, 0f, -1, 1f);
		}
		else
		{
			_monoData.togTreasure.GetChild(3).gameObject.SetActive(value: false);
		}
	}

	private void DestroyTreasuerTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private MailData GetLatestTreasureMail()
	{
		List<MailData> inputList = CollectionPool<List<MailData>, MailData>.Get();
		_modelMail.GetMailDataList(ref inputList, 2);
		if (inputList.Count <= 0)
		{
			return null;
		}
		long num = long.MaxValue;
		MailData result = null;
		foreach (MailData item in inputList)
		{
			if (!item.isCollect && item.expiredTime < num && item.attachStatus == E_Mail_Attach_Stat.NotGet)
			{
				num = item.expiredTime;
				result = item;
			}
		}
		CollectionPool<List<MailData>, MailData>.Release(inputList);
		return result;
	}

	private void RefreshTreasureTimeContent()
	{
		MailData latestTreasureMail = GetLatestTreasureMail();
		Transform child = _monoData.togTreasure.GetChild(3);
		if (latestTreasureMail == null)
		{
			DestroyTreasuerTimer();
			child.gameObject.SetActive(value: false);
			return;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(latestTreasureMail.expiredTime - serverTimeStampMs);
		bool flag = latestTreasureMail != null && timeSpan.Days <= PbConfigManager.GetTables().TbGameConst.Get(10024).IntData;
		child.gameObject.SetActive(flag);
		if (flag)
		{
			string text = UIUtils.TimeSpan2String(timeSpan);
			child.GetChild(3).GetComponent<UITextMeshPro>()?.SetText(text);
		}
	}

	private void OnMailDataRefresh(bool forceRe, int category, MailTreasureShowInfo showInfo)
	{
		if (_modelMail == null)
		{
			_modelMail = ModelFacade4Lobby.GetModel<ModelMail>();
		}
		isBtnLock = false;
		int curCategory = _modelMail.GetCurCategory();
		if (curCategory == 0)
		{
			_modelMail.SetCurCategory(1);
		}
		OpenTreasureAnimWindow(showInfo);
		if (curCategory == category)
		{
			if (forceRe)
			{
				_modelMail.GetMailDataList(ref _mailDataList, curCategory);
				_mailDataList.Sort(MailCompare);
			}
			if ((_modelMail.GetCurMailId() == 0L || _modelMail.GetCurMailData() == null) && _mailDataList != null && _mailDataList.Count > 0)
			{
				_modelMail.SetCurMailId(_mailDataList.get_Item(0).category, _mailDataList.get_Item(0).mailId, shouldNotify: false);
			}
			RefreshMailList(forceRe);
			RefreshBtn();
			RefreshTab();
		}
	}

	private void RefreshBtn()
	{
		_monoData.btnOnekeyReceive.gameObject.SetActive(_mailDataList.Count > 0);
		_monoData.btnDeleteRead.gameObject.SetActive(_mailDataList.Count > 0);
	}

	private bool CheckBtnGetAll(bool showTip = false)
	{
		foreach (MailData mailData in _mailDataList)
		{
			if (mailData.attachStatus == E_Mail_Attach_Stat.NotGet)
			{
				return true;
			}
		}
		if (showTip)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9151uL);
		}
		return false;
	}

	private bool CheckBtnDeleteAll(bool showTip = false)
	{
		foreach (MailData mailData in _mailDataList)
		{
			if (mailData.isRead && (mailData.attachStatus == E_Mail_Attach_Stat.Completed || mailData.attachStatus == E_Mail_Attach_Stat.None))
			{
				return true;
			}
		}
		if (showTip)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9150uL);
		}
		return false;
	}

	private void SetBtnGetAllGrey(bool isGrey)
	{
		_monoData.btnOnekeyReceive.isGrey = isGrey;
	}

	private void SetBtnDeleteAllGrey(bool isGrey)
	{
	}

	private void OnClickBtnBack()
	{
		_modelMail.SetCurCategory(0);
		_modelMail.SetCurMailId(0, 0uL, shouldNotify: false);
		_modelMail.ClearMailDicData();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("MailWindowController");
	}

	private void OnClickBtnGetAll()
	{
		if (CheckBtnGetAll(showTip: true))
		{
			_modelMail.Req_Get_AllReward(_modelMail.GetCurCategory());
		}
	}

	private void OnClickBtnDeleteAll()
	{
		if (CheckBtnDeleteAll(showTip: true))
		{
			_modelMail.Req_DeleteAll_Mail(_modelMail.GetCurCategory());
		}
	}

	private void OnClickBtnGet()
	{
		if (!isBtnLock)
		{
			isBtnLock = true;
			_modelMail.Req_Get_Reward(_modelMail.GetCurCategory(), _modelMail.GetCurMailId());
			MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				isBtnLock = false;
			}, 1f);
		}
	}

	private void OnClickNavigate()
	{
		if (cur_mailData.IsVIPMail())
		{
			cur_mailData.NavigateTo();
		}
	}

	private void OnClickBtnDelete()
	{
		if (!isBtnLock)
		{
			isBtnLock = true;
			_modelMail.Req_Delete_Mail(_modelMail.GetCurMailId());
			MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				isBtnLock = false;
			}, 1f);
		}
	}

	private void TMPLinkClicked(string linkId)
	{
		if (linkId != null && !(linkId == ""))
		{
			ModelFacade4All.GetModel<ModelPlayer>();
			string mailLink = cur_mailData.GetMailLink();
			Signals.Get<OpenURLInGame>().Dispatch(mailLink);
		}
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoMailWindowController>();
		}
	}

	protected override void AddListeners()
	{
		_monoData.btnOnekeyReceive.onClick.AddListener(OnClickBtnGetAll);
		_monoData.btnDeleteRead.onClick.AddListener(OnClickBtnDeleteAll);
		_monoData.btnReceive.onClick.AddListener(OnClickBtnGet);
		_monoData.btnDelete.onClick.AddListener(OnClickBtnDelete);
		_monoData.btnNavigate.onClick.AddListener(OnClickNavigate);
	}

	protected override void RemoveListeners()
	{
		_monoData.btnOnekeyReceive.onClick.RemoveListener(OnClickBtnGetAll);
		_monoData.btnDeleteRead.onClick.RemoveListener(OnClickBtnDeleteAll);
		_monoData.btnReceive.onClick.RemoveListener(OnClickBtnGet);
		_monoData.btnDelete.onClick.RemoveListener(OnClickBtnDelete);
		_monoData.btnNavigate.onClick.RemoveListener(OnClickNavigate);
	}
}
