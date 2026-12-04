using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityTowerRankPlayerScoreShowItem : AUIItemView
{
	private MonoActivityTowerRankPlayerScoreShowItem _monoData;

	private ActivityRankReward _actRewardData;

	private bool isInit;

	private UserHeadItemView _userHeadComp;

	private ComUserTitleItemView _userTitleItemView;

	private RankData _rankData;

	protected override void OnInit()
	{
		base.OnInit();
		isInit = true;
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityTowerRankPlayerScoreShowItem>();
		}
		_userHeadComp = _monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		_userTitleItemView = _monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>();
	}

	protected override void OnClear()
	{
		base.OnClear();
		_monoData.btnReward.onClick.RemoveAllListeners();
		_userHeadComp.button.onClick.RemoveAllListeners();
	}

	public void SetData(bool isEmpty, ActivityRankReward rewardData = null, RankData rankData = null)
	{
		if (!isInit)
		{
			OnInit();
		}
		_monoData.goPlayerData.SetActive(!isEmpty);
		_monoData.goEmpty.SetActive(isEmpty);
		_rankData = rankData;
		if (!isEmpty)
		{
			RefreshPlayerData(rankData);
		}
		else
		{
			_monoData.txtPlayerScore.SetText("-");
		}
		_monoData.btnReward.gameObject.SetActive(rewardData != null);
		if (rewardData != null)
		{
			_actRewardData = rewardData;
			RefreshReward();
		}
	}

	private void RefreshPlayerData(RankData rankData)
	{
		bool flag = _userHeadComp != null && rankData.DataEntity != null && rankData.DataEntity.UserData != null && rankData.DataEntity.UserData.BaseInfo != null;
		UIUtils.SetActive(_monoData.goPlayerData, flag);
		UIUtils.SetActive(_monoData.goWinNum, flag);
		if (flag)
		{
			ProtoObject.UserHead head = rankData.DataEntity.UserData.BaseInfo.Head;
			_userHeadComp.Refresh(head.HeadId, head.FrameId, rankData.DataEntity.UserData.BaseInfo.Level);
			_monoData.txtPlayerName.SetText(UIUtils.ClientDisplayUserName(rankData.DataEntity.UserData.BaseInfo.UserName));
			_monoData.txtPlayerScore.SetText(rankData.Score.ToString());
			_userHeadComp.button.onClick.AddListener(OnClickHeadBtn);
			_userTitleItemView.Refresh(head.HonorificId);
			_userTitleItemView.ResetRectTransLeftMid();
		}
	}

	private void RefreshReward()
	{
		bool flag = _actRewardData.RewardShow.Count > 1;
		UIUtils.SetActive(_monoData.btnReward.gameObject, flag);
		if (flag)
		{
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbItemsBase.Get(_actRewardData.RewardShow.get_Item(0)).Icon, _monoData.imgRewardIcon);
			_monoData.txtRewardNum.SetText($"+{_actRewardData.RewardShow.get_Item(1)}");
			_monoData.btnReward.onClick.AddListener(OnRewardClick);
		}
	}

	private void OnRewardClick()
	{
		using Dictionary<int, int>.Enumerator enumerator = _actRewardData.Reward.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, int> current = enumerator.Current;
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(current.Key, current.Value, _monoData.imgRewardIcon.transform);
		}
	}

	private void OnClickHeadBtn()
	{
		if (_rankData != null && ModelFacade4All.GetModel<ModelPlayer>().RoleId != _rankData.DataEntity.UserData.UserId)
		{
			ModelFacade4All.GetModel<ModelFriend>().OpenFriendInfoWindow(_rankData.DataEntity.UserData.BaseInfo, _userHeadComp.button.transform);
		}
	}
}
