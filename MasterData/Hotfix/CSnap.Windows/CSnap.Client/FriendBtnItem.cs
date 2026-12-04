using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class FriendBtnItem : AUISelectLoopCell
{
	private MonoFriendBtnItem _monoData;

	private UIButton btn_self;

	private UserHeadItemView headItem;

	private ModelRoom _modelRoom;

	private ModelFriend _modelFriend;

	private ModelConfig _modelConfig;

	private uint _intivetTimer;

	private uint _data;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoFriendBtnItem>();
		}
		if (_modelRoom == null)
		{
			_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		}
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelConfig == null)
		{
			_modelConfig = ModelFacade4All.GetModel<ModelConfig>();
		}
		btn_self = GetComponent<UIButton>();
		if (btn_self != null)
		{
			btn_self.onClick.AddListener(OnClick);
		}
		Signals.Get<UpdateFriendInfoRefresh>().AddListener(OnFriendPanelRefresh);
	}

	public override void OnReleaseCell()
	{
		if (btn_self != null)
		{
			btn_self.onClick.RemoveListener(OnClick);
		}
		Signals.Get<UpdateFriendInfoRefresh>().RemoveListener(OnFriendPanelRefresh);
		StopInviteTimer();
	}

	protected override void OnClose()
	{
		StopInviteTimer();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		uint num = (uint)dataList.get_Item(index);
		if (num != _data)
		{
			StopInviteTimer();
		}
		_data = num;
		RefreshUI();
		OnSelected(IsSelect);
	}

	private void RefreshUI()
	{
		if (_modelFriend.TryGetFriendInfo(_data, out var info))
		{
			headItem = _monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
			UserBaseSimpleShow baseSimpleShow = info.BaseSimpleShow;
			headItem.Refresh(baseSimpleShow.Head.HeadId, baseSimpleShow.Head.FrameId, baseSimpleShow.Level);
			_monoData.txtUserName.SetText(UIUtils.ClientDisplayUserName(baseSimpleShow.UserName));
			LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get(baseSimpleShow.Dan);
			TierRes tbTierRes = ladderTier.GetTbTierRes();
			if (ladderTier != null && tbTierRes != null)
			{
				UIUtils.SetActive(_monoData.goRank, flag: true);
				UIUtils.SetImageAsync(tbTierRes.TierIcon, _monoData.imgRankIcon, small: true);
				_monoData.txtRankName.SetTBText(ladderTier.TierName);
			}
			else
			{
				UIUtils.SetActive(_monoData.goRank, flag: false);
			}
			DrawFriendState();
		}
	}

	private void DoFriendAction(bool applyJoin)
	{
		if (!_modelFriend.TryGetFriendInfo(_data, out var info))
		{
			return;
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_modelConfig.selectGameMode);
		if (gameModeLobby.SoloMatch)
		{
			return;
		}
		switch ((UserOnlineState)info.State)
		{
		case UserOnlineState.Online:
			if (_modelRoom.IsInBattleTeam() || _modelRoom.IsInRoom())
			{
				_modelRoom.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin: false);
			}
			else
			{
				_modelRoom.TryCreateRoom((E_Battle_Room_Type)gameModeLobby.CombatType, showTips: true, info.BaseSimpleShow.UserId);
			}
			StopInviteTimer();
			_intivetTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnInviteTimerCallBack, 10f, 1, 10f);
			DrawFriendState();
			break;
		case UserOnlineState.Offline:
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9137uL);
			break;
		case UserOnlineState.Matching:
		case UserOnlineState.InTeam:
		case UserOnlineState.InRoom:
			if (applyJoin)
			{
				_modelRoom.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin);
			}
			else if (_modelRoom.IsInBattleTeam() || _modelRoom.IsInRoom())
			{
				_modelRoom.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin: false);
			}
			else
			{
				_modelRoom.TryCreateRoom((E_Battle_Room_Type)gameModeLobby.CombatType, showTips: true, info.BaseSimpleShow.UserId);
			}
			StopInviteTimer();
			_intivetTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnInviteTimerCallBack, 10f, 1, 10f);
			DrawFriendState();
			break;
		case UserOnlineState.InBattle:
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9138uL);
			break;
		}
	}

	private void DrawFriendState()
	{
		if (_modelFriend.TryGetFriendInfo(_data, out var info))
		{
			if (info.State == 4)
			{
				_ = 1;
			}
			else
				_ = info.State == 5;
			_monoData.Root.GetComponent<CanvasGroup>().alpha = ((info.State == 0) ? 0.5f : 1f);
			_modelFriend.SetTextFriendState(_monoData.txtState, _data);
		}
	}

	private void OnFriendPanelRefresh(uint userId)
	{
		if (_data == userId)
		{
			DrawFriendState();
		}
	}

	private void StopInviteTimer()
	{
		if (_intivetTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_intivetTimer);
			_intivetTimer = 0u;
		}
	}

	private void OnInviteTimerCallBack()
	{
		StopInviteTimer();
		DrawFriendState();
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(_monoData.goSelect, isSelect);
		if (isSelect)
		{
			SetRedDotResult(0);
		}
	}

	public void SetRedDotResult(int num)
	{
		if (num > 0)
		{
			num = math.min(num, 99);
			UIUtils.SetActive(_monoData.goRedDot, flag: true);
			_monoData.txtNum.SetText(IntToStringCache.ToStringCached(num));
		}
		else
		{
			UIUtils.SetActive(_monoData.goRedDot, flag: false);
		}
	}

	private void OnClickHeadBtn()
	{
		if (_data != 0)
		{
			_modelFriend.OpenFriendInfoWindow(_data, headItem.transform);
		}
	}
}
