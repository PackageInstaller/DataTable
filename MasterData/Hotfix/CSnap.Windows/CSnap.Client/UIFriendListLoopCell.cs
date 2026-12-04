using System.Collections;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UIFriendListLoopCell : AUILoopCell
{
	private MonoTeamInviteFriendIListtem _monoData;

	private ComUserNameItem userNameItem;

	private ModelRoom _modelRoom;

	private ModelFriend _modelFriend;

	private ModelConfig _modelConfig;

	private uint _intivetTimer;

	private uint _data;

	private LobbyUserDecorationInfo _currentDecorationInfoObj;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoTeamInviteFriendIListtem>();
			userNameItem = _monoData.ComUserNameItem.GetComponent<ComUserNameItem>();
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
		_monoData.btnAdd.onClick.AddListener(On_Add_Team);
		_monoData.btnArrow.onClick.AddListener(OnButtonArrowClick);
		_monoData.btnInvite.onClick.AddListener(OnButtonInviteClick);
		_monoData.btnApplyFor.onClick.AddListener(OnButtonApplyForClick);
		Signals.Get<UpdateFriendInfoRefresh>().AddListener(OnFriendPanelRefresh);
	}

	public override void OnReleaseCell()
	{
		Signals.Get<UpdateFriendInfoRefresh>().RemoveListener(OnFriendPanelRefresh);
		StopInviteTimer();
		RecycleCard();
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
		Canvas component = _monoData.goInvite.GetComponent<Canvas>();
		if (component != null && _window != null)
		{
			component.sortingLayerName = "UI";
			component.sortingOrder = _window.SortingOrder + 10;
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		UIUtils.SetActive(_monoData.goCard, flag: false);
	}

	private void RefreshUI()
	{
		if (_modelFriend.TryGetFriendInfo(_data, out var info))
		{
			UserHeadItemView component = _monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
			UserBaseSimpleShow baseSimpleShow = info.BaseSimpleShow;
			component.Refresh(baseSimpleShow.Head.HeadId, baseSimpleShow.Head.FrameId, baseSimpleShow.Level);
			userNameItem.RefreshData(baseSimpleShow);
			LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get(baseSimpleShow.Dan);
			if (ladderTier != null)
			{
				TierRes tbTierRes = ladderTier.GetTbTierRes();
				UIUtils.SetActive(_monoData.grpRank.gameObject, flag: true);
				UIUtils.SetImageAsync(tbTierRes.TierIcon, _monoData.imgRankIcon);
				_monoData.txtRankName.SetTBText(ladderTier.TierName);
			}
			else
			{
				UIUtils.SetActive(_monoData.grpRank.gameObject, flag: false);
			}
			DrawFriendState();
			LoadCard(baseSimpleShow.Head.ProfileCardId);
		}
	}

	private void LoadCard(int ProfileCardId)
	{
		if (_currentDecorationInfoObj.id == ProfileCardId)
		{
			return;
		}
		if (_currentDecorationInfoObj.id != 0)
		{
			RecycleCard();
		}
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(ProfileCardId);
		if (decorationConfig != null)
		{
			_currentDecorationInfoObj = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationConfig.Id, _monoData.transCard, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
			if (_currentDecorationInfoObj.gObj != null)
			{
				RectTransform rectTransform = _currentDecorationInfoObj.gObj.transform as RectTransform;
				if (rectTransform != null)
				{
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
				}
			}
		}
		UIUtils.SetActive(_monoData.goCard, ProfileCardId != 0);
	}

	private void RecycleCard()
	{
		if (_currentDecorationInfoObj.gObj != null)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_currentDecorationInfoObj);
		}
		_currentDecorationInfoObj = default;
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
			_monoData.txtInvite.gameObject.SetActive(value: true);
			_monoData.txtApplay.gameObject.SetActive(value: false);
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
			_monoData.txtInvite.gameObject.SetActive(!applyJoin);
			_monoData.txtApplay.gameObject.SetActive(applyJoin);
			DrawFriendState();
			break;
		case UserOnlineState.InBattle:
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9138uL);
			break;
		}
	}

	public void On_Add_Team()
	{
		if (_modelRoom.IsInBattleTeam(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7511uL);
			return;
		}
		if (_modelRoom.IsInRoom(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7513uL);
			return;
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_modelConfig.selectGameMode);
		if (gameModeLobby == null || gameModeLobby.CombatType != 1 || _modelRoom.IsPVEAssetPrepared(showTips: true))
		{
			DoFriendAction(applyJoin: false);
		}
	}

	private void OnButtonInviteClick()
	{
		if (_modelRoom.IsInBattleTeam(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7511uL);
			return;
		}
		if (_modelRoom.IsInRoom(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7513uL);
			return;
		}
		if (_modelFriend.TryGetFriendStateInfo(_data, out var info))
		{
			GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(info.modeId);
			if (gameModeLobby != null && gameModeLobby.CombatType == 1 && !_modelRoom.IsPVEAssetPrepared(showTips: true))
			{
				return;
			}
		}
		DoFriendAction(applyJoin: false);
	}

	private void OnButtonApplyForClick()
	{
		if (_modelRoom.IsInBattleTeam(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7512uL);
			return;
		}
		if (_modelRoom.IsInRoom(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7514uL);
			return;
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_modelConfig.selectGameMode);
		if (gameModeLobby == null || gameModeLobby.CombatType != 1 || _modelRoom.IsPVEAssetPrepared(showTips: true))
		{
			DoFriendAction(applyJoin: true);
		}
	}

	private void OnButtonArrowClick()
	{
		bool activeSelf = _monoData.goInvite.activeSelf;
		_monoData.goInvite.SetActive(!activeSelf);
	}

	private void DrawFriendState()
	{
		if (_modelFriend.TryGetFriendInfo(_data, out var info))
		{
			bool flag = info.State == 4 || info.State == 5;
			_monoData.canvasGroupContent.alpha = ((info.State == 0) ? 0.5f : 1f);
			_monoData.goAction.SetActive(info.State != 0 && info.State != 2 && info.State != 3);
			_monoData.btnAdd.gameObject.SetActive(_intivetTimer == 0);
			_monoData.btnArrow.gameObject.SetActive(flag && _intivetTimer == 0);
			_monoData.goInvite.gameObject.SetActive(value: false);
			_monoData.transWait.gameObject.SetActive(_intivetTimer != 0);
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
}
