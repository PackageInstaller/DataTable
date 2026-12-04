using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ThreeDaysRewardNewItem : AUIItemView
{
	private MonoThreeDaysRewardNewItem monoData;

	private int _signId;

	private Dictionary<int, int> _rewardDic;

	private ModelActivitySign _modelActivitySign;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoThreeDaysRewardNewItem>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		monoData.btnReceiveReward.onClick.AddListener(OnReceiveReward);
	}

	protected override void OnClose()
	{
		base.OnClose();
		monoData.btnReceiveReward.onClick.RemoveListener(OnReceiveReward);
	}

	public void InitItemList(Dictionary<int, int> rewardDic, int signID)
	{
		_signId = signID;
		_rewardDic = rewardDic;
	}

	public void RefreshSignInReward()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signId);
		if (signIn != null && _modelActivitySign.TryGetSignInfo(signIn.Activity, out var info))
		{
			int todayDayNum = _modelActivitySign.GetTodayDayNum(signIn.Activity);
			bool flag = signIn.Days <= todayDayNum;
			if (info.RewardSignDays.Contains(signIn.Days))
			{
				UpdateRewardStatus(ThreeDaysRewardItemStatus.Received);
			}
			else if (flag)
			{
				UpdateRewardStatus(ThreeDaysRewardItemStatus.CanReceive);
			}
			else if (todayDayNum + 1 == signIn.Days)
			{
				UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitTomorrowReceive);
			}
			else
			{
				UpdateRewardStatus(ThreeDaysRewardItemStatus.WaitReceive);
			}
		}
	}

	public void UpdateRewardStatus(ThreeDaysRewardItemStatus status)
	{
		monoData.imgReceivedMask.gameObject.SetActive(value: false);
		switch (status)
		{
		case ThreeDaysRewardItemStatus.NotRecharge:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			SetScrollRewardState(ComItem.ItemState.Normal);
			monoData.txtItemStatus.text = UIUtils.GetLanguageText(8170);
			break;
		case ThreeDaysRewardItemStatus.CanReceive:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: false);
			SetScrollRewardState(ComItem.ItemState.CanReceive);
			monoData.txtItemBtn.text = UIUtils.GetLanguageText(18);
			break;
		case ThreeDaysRewardItemStatus.WaitTomorrowReceive:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			SetScrollRewardState(ComItem.ItemState.Normal);
			monoData.txtItemStatus.text = UIUtils.SetColorText(UIUtils.GetLanguageText(476), "00FFD8");
			break;
		case ThreeDaysRewardItemStatus.WaitReceive:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			SetScrollRewardState(ComItem.ItemState.Normal);
			monoData.txtItemStatus.text = UIUtils.GetLanguageText(8171);
			break;
		case ThreeDaysRewardItemStatus.Received:
			UIUtils.SetActive(monoData.btnReceiveReward.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtItemStatus.gameObject, flag: true);
			SetScrollRewardState(ComItem.ItemState.Received);
			monoData.txtItemStatus.text = UIUtils.GetLanguageText(8172);
			monoData.imgReceivedMask.gameObject.SetActive(value: true);
			break;
		}
	}

	public void SetScrollRewardState(ComItem.ItemState state)
	{
		List<RewardData> list = new List<RewardData>();
		foreach (KeyValuePair<int, int> item2 in _rewardDic)
		{
			RewardData item = new RewardData((uint)item2.Key, item2.Value);
			item.itemState = (int)state;
			list.Add(item);
		}
		monoData.scrollReward.UpdateScrollView(list);
	}

	private void RefreshItemState()
	{
		SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signId);
		if (signIn != null && _modelActivitySign.TryGetSignInfo(signIn.Activity, out var info))
		{
			_ = ModelFacade4All.GetModel<ModelLogin>().CumulativeLoginDays;
			_ = info.InitCumulativeLoginDays;
		}
	}

	private void OnReceiveReward()
	{
		_modelActivitySign.Rep_CS_GetSignInfo(_signId);
	}
}
