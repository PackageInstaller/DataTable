using System;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ThreeDaysRewardItem : AUIItemView
{
	private MonoThreeDaysRewardItem monoData;

	private int _signId;

	private ModelActivitySign _modelActivitySign;

	protected override void OnInit()
	{
		base.OnInit();
		monoData = GetComponent<MonoThreeDaysRewardItem>();
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		monoData.btnReceiveReward.onClick.AddListener(OnReceiveReward);
	}

	protected override void OnClear()
	{
		monoData.btnReceiveReward.onClick.RemoveListener(OnReceiveReward);
	}

	public void UpdateRewardStatus(ThreeDaysRewardItemStatus status)
	{
		ComItem component = monoData.goComItem.gameObject.GetComponent<ComItem>();
		monoData.imgReceivedMask.gameObject.SetActive(value: false);
		switch (status)
		{
		case ThreeDaysRewardItemStatus.NotRecharge:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			component.SetState(ComItem.ItemState.Normal);
			monoData.txtItemStatus.text = UIUtils.GetLanguageText(8170);
			break;
		case ThreeDaysRewardItemStatus.CanReceive:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: false);
			component.SetState(ComItem.ItemState.CanReceive);
			monoData.txtItemBtn.text = UIUtils.GetLanguageText(18);
			break;
		case ThreeDaysRewardItemStatus.WaitTomorrowReceive:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			component.SetState(ComItem.ItemState.Normal);
			monoData.txtItemStatus.text = UIUtils.SetColorText(UIUtils.GetLanguageText(476), "00FFD8");
			break;
		case ThreeDaysRewardItemStatus.WaitReceive:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			component.SetState(ComItem.ItemState.Normal);
			monoData.txtItemStatus.text = UIUtils.GetLanguageText(8171);
			break;
		case ThreeDaysRewardItemStatus.Received:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			component.SetState(ComItem.ItemState.Received);
			monoData.txtItemStatus.text = UIUtils.GetLanguageText(8172);
			monoData.imgReceivedMask.gameObject.SetActive(value: true);
			break;
		default:
			throw new ArgumentOutOfRangeException("status", status, null);
		}
	}

	public void InitItem(int itemId, long count, int signId)
	{
		_signId = signId;
		monoData.goComItem.gameObject.GetComponent<ComItem>().ShowItemView(itemId, count);
		monoData.txtItemName.text = UIUtils.GetLanguageText(PbConfigManager.GetTables().TbItemsBase.Get(itemId).Name) ?? "";
	}

	private void RefreshItemState()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signId);
		if (signIn != null && _modelActivitySign.TryGetSignInfo(signIn.Activity, out var info))
		{
			Debug.Log($"Anii _signId : {_signId} 初始累计天数(系统累计登录天数-1的值) : {info.InitCumulativeLoginDays}");
			int cumulativeLoginDays = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
			Debug.Log($"Anii _signId : {_signId} signDayNum 累计登陆时长{cumulativeLoginDays}");
			int num = cumulativeLoginDays - info.InitCumulativeLoginDays;
			Debug.Log($"Anii _signId : {_signId} curDay 当前登录天数{num}");
		}
	}

	private void OnReceiveReward()
	{
		_modelActivitySign.Rep_CS_GetSignInfo(_signId);
	}
}
