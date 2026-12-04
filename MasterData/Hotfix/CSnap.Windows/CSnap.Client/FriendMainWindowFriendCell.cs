using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using ProtoObject;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class FriendMainWindowFriendCell : AUILoopCell
{
	private MonofriendListItem monoData;

	private List<LobbyUserDecorationInfo> userDecorationInfos = new List<LobbyUserDecorationInfo>();

	private ModelFriend _modelFriend;

	private ModelBattleSeason _modelBattleSeason;

	private FriendCellData _data;

	private FriendBaseInfo _info;

	private UserHeadItemView _userHeadItemView;

	private ComUserTitleItemView _userTitleItemView;

	private ComUserNameItem _userNameItemView;

	private uint _intivetTimer;

	private bool _isInvite;

	private uint _joinTimer;

	private bool _isJoin;

	private void AddListeners()
	{
		_userHeadItemView.button.onClick.AddListener(OnClickHeadBtn);
		monoData.btnAdd.onClick.AddListener(OnClickAddBtn);
		monoData.btnDelete.onClick.AddListener(OnClickDeleteBtn);
		monoData.btnRemove.onClick.AddListener(OnClickRemoveBtn);
		monoData.btnAgree.onClick.AddListener(OnClickAgreeBtn);
		monoData.btnRefuse.onClick.AddListener(OnClickRefuseBtn);
		monoData.btnLike.onClick.AddListener(OnClickBtnLike);
		monoData.btnChat.onClick.AddListener(OnBtnChatClick);
		monoData.btnInvite.onClick.AddListener(OnBtnInviteClick);
		monoData.btnJoin.onClick.AddListener(OnBtnJoinClick);
	}

	private void RemoveListener()
	{
		_userHeadItemView.button.onClick.RemoveListener(OnClickHeadBtn);
		monoData.btnAdd.onClick.RemoveListener(OnClickAddBtn);
		monoData.btnDelete.onClick.RemoveListener(OnClickDeleteBtn);
		monoData.btnRemove.onClick.RemoveListener(OnClickRemoveBtn);
		monoData.btnAgree.onClick.RemoveListener(OnClickAgreeBtn);
		monoData.btnRefuse.onClick.RemoveListener(OnClickRefuseBtn);
		monoData.btnLike.onClick.RemoveListener(OnClickBtnLike);
		monoData.btnChat.onClick.RemoveListener(OnBtnChatClick);
		monoData.btnInvite.onClick.RemoveListener(OnBtnInviteClick);
		monoData.btnJoin.onClick.RemoveListener(OnBtnJoinClick);
	}

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonofriendListItem>();
		}
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelBattleSeason == null)
		{
			_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
		}
		if (_userHeadItemView == null)
		{
			_userHeadItemView = monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		}
		if (_userNameItemView == null)
		{
			_userNameItemView = monoData.ComUserNameItem.GetComponent<ComUserNameItem>();
		}
		if (_userTitleItemView == null)
		{
			_userTitleItemView = monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>();
		}
		AddListeners();
		Signals.Get<FriendApplyRefresh>().AddListener(OnFriendApplyRefresh);
		Signals.Get<UpdateFriendCellBtn>().AddListener(RefreshBtn);
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		UIUtils.SetActive(monoData.goGrade, flag: false);
		UIUtils.SetActive(monoData.btnLike.gameObject, flag: false);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		_info = null;
		RemoveListener();
		Signals.Get<FriendApplyRefresh>().RemoveListener(OnFriendApplyRefresh);
		Signals.Get<UpdateFriendCellBtn>().RemoveListener(RefreshBtn);
		_modelFriend = null;
		_modelBattleSeason = null;
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index && dataList.get_Item(index) != null)
		{
			StopInviteTimer();
			StopJoinTimer();
			_data = (FriendCellData)dataList.get_Item(index);
			RefreshUI();
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		StopInviteTimer();
		StopJoinTimer();
	}

	private void RefreshUI()
	{
		if (!_modelFriend.TryGetFriendInfo(_data.friendUID, out _info))
		{
			return;
		}
		_userHeadItemView.Refresh(_info.BaseSimpleShow.Head.HeadId, _info.BaseSimpleShow.Head.FrameId, _info.BaseSimpleShow.Level);
		_userTitleItemView.Refresh(_info.BaseSimpleShow.Head.HonorificId);
		_userTitleItemView.ResetRectTransLeftMid();
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(_info.BaseSimpleShow.Head.ProfileCardId);
		if (decorationConfig != null)
		{
			LobbyUserDecorationInfo item = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationConfig.Id, monoData.transFriendListCardMask, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
			if (item.gObj != null)
			{
				RectTransform rectTransform = item.gObj.transform as RectTransform;
				if (rectTransform != null)
				{
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
				}
				userDecorationInfos.Add(item);
			}
			UIUtils.SetActive(monoData.transFriendListCardMask.gameObject, flag: true);
			UIUtils.SetActive(monoData.goOffBgCardMask, _info.BaseSimpleShow.Head.ProfileCardId != 30001 && _info.State == 0);
		}
		else
		{
			UIUtils.SetActive(monoData.transFriendListCardMask.gameObject, flag: false);
			UIUtils.SetActive(monoData.goOffBgCardMask, flag: false);
		}
		_userNameItemView.RefreshData(_info.BaseSimpleShow);
		_userNameItemView.Resize();
		if (_modelFriend.CheckFriendType(_data.friendUID) == EFriendType.Black)
		{
			UIUtils.SetActive(monoData.btnLike.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtState.gameObject, flag: true);
			DrawFriendState();
			UIUtils.SetActive(monoData.goBg, flag: true);
		}
		else
		{
			UIUtils.SetActive(monoData.txtState.gameObject, flag: true);
			DrawFriendState();
			monoData.txtGoodNum.text = IntToStringCache.ToStringCached(_info.LikedCount);
		}
		LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get(_info.BaseSimpleShow.Dan);
		TierRes tbTierRes = ladderTier.GetTbTierRes();
		if (ladderTier != null && tbTierRes != null)
		{
			UIUtils.SetActive(monoData.goRank, flag: true);
			UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.imgRankIcon, small: true);
			monoData.txtRankName.SetTBText(ladderTier.TierName);
		}
		else
		{
			UIUtils.SetActive(monoData.goRank, flag: false);
		}
		RefreshBtn();
	}

	private void RefreshBtn()
	{
		UIUtils.SetActive(monoData.btnAdd.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnRemove.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnRefuse.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnAgree.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnChat.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnDelete.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnInvite.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnJoin.gameObject, flag: false);
		UIUtils.SetActive(monoData.goAddApplied, flag: false);
		UIUtils.SetActive(monoData.goAction.gameObject, flag: false);
		_modelFriend.CheckFriendType(_data.friendUID);
		switch (_data.viewType)
		{
		case FRIEND_VIEW_TYPE.ViewFriend:
			UIUtils.SetActive(monoData.goAction.gameObject, flag: true);
			if (_modelFriend.IsControlMode)
			{
				UIUtils.SetActive(monoData.btnDelete.gameObject, flag: true);
				break;
			}
			UIUtils.SetActive(monoData.btnChat.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnInvite.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnJoin.gameObject, flag: true);
			RefreshInviteBtn(isCD: false);
			RefreshJoinBtn(isJoinCD: false);
			break;
		case FRIEND_VIEW_TYPE.ViewBlack:
			UIUtils.SetActive(monoData.goAction.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnRemove.gameObject, flag: true);
			break;
		case FRIEND_VIEW_TYPE.ViewRecommend:
			UIUtils.SetActive(monoData.goAction.gameObject, flag: true);
			RefreshAddBtn();
			break;
		case FRIEND_VIEW_TYPE.ViewApply:
			UIUtils.SetActive(monoData.goAction.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnRefuse.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnAgree.gameObject, flag: true);
			break;
		case FRIEND_VIEW_TYPE.ViewRecentBattle:
			UIUtils.SetActive(monoData.goAction.gameObject, flag: true);
			RefreshAddBtn();
			break;
		}
	}

	private void DrawFriendState()
	{
		UIUtils.SetActive(monoData.goBg, _info.State != 0);
		UIUtils.SetActive(monoData.goOffBg, _info.State == 0);
		_modelFriend.SetTextFriendState(monoData.txtState, _data.friendUID);
	}

	private void OnFriendApplyRefresh()
	{
		RefreshUI();
	}

	private void OnClickHeadBtn()
	{
		if (_data.friendUID != 0)
		{
			_modelFriend.OpenFriendInfoWindow(_data.friendUID, _userHeadItemView.button.transform, _isInvite, _isJoin);
		}
	}

	private void OnClickDeleteBtn()
	{
		if (_data.friendUID == 0 || _info == null)
		{
			return;
		}
		bool localIsOn = false;
		string message = string.Format(LocalizationManager.Instance.GetLanguage(374uL), UIUtils.ClientDisplayUserName(_info.BaseSimpleShow.UserName));
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, LocalizationManager.Instance.GetLanguage(711uL), 4, () =>
		{
			if (!localIsOn)
			{
				_modelFriend.Req_DelFriend(_data.friendUID);
			}
			if (localIsOn)
			{
				_modelFriend.Req_BlackFriend(_data.friendUID);
			}
		}, null, null, (bool isOn) =>
		{
			localIsOn = isOn;
		}, LocalizationManager.Instance.GetLanguage(988uL));
	}

	private void OnClickRefuseBtn()
	{
		if (_data.friendUID != 0)
		{
			_modelFriend.Req_DealFriendApplication(_data.friendUID, agree: false);
		}
	}

	private void OnClickAgreeBtn()
	{
		if (_data.friendUID != 0)
		{
			_modelFriend.Req_DealFriendApplication(_data.friendUID, agree: true);
		}
	}

	private void OnClickAddBtn()
	{
		if (_data.friendUID != 0)
		{
			_modelFriend.Req_ApplyFriend(_data.friendUID);
			RefreshAddBtn();
		}
	}

	private void OnClickRemoveBtn()
	{
		if (_data.friendUID == 0 || _info == null)
		{
			return;
		}
		if (PlayerPrefsManager.IsTodayNoTips("FriendMainWindow_RemoveBlank"))
		{
			_modelFriend.Req_DeleteBlackFriend(_data.friendUID);
			return;
		}
		string message = string.Format(LocalizationManager.Instance.GetLanguage(376uL), UIUtils.ClientDisplayUserName(_info.BaseSimpleShow.UserName));
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, LocalizationManager.Instance.GetLanguage(104uL), 4, () =>
		{
			_modelFriend.Req_DeleteBlackFriend(_data.friendUID);
		}, null, null, (bool isOn) =>
		{
			if (isOn)
			{
				PlayerPrefsManager.SetTodayNoTips("FriendMainWindow_RemoveBlank");
			}
		});
	}

	private void OnClickBtnLike()
	{
	}

	private void OnBtnChatClick()
	{
		ChatPanelParam chatPanelParam = GenericPool<ChatPanelParam>.Get();
		chatPanelParam.ChatType = CHAT_CHANNEL_TYPE.Friend;
		chatPanelParam.iParam = _info.BaseSimpleShow.UserId;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ChatPanelController", chatPanelParam);
	}

	private void OnBtnInviteClick()
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		ModelConfig model2 = ModelFacade4All.GetModel<ModelConfig>();
		if (model.IsInBattleTeam(_data.friendUID))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7511uL);
			return;
		}
		if (model.IsInRoom(_data.friendUID))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7513uL);
			return;
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(model2.selectGameMode);
		if (gameModeLobby == null || gameModeLobby.CombatType != 1 || model.IsPVEAssetPrepared(showTips: true))
		{
			DoFriendAction(applyJoin: false);
		}
	}

	private void OnBtnJoinClick()
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		ModelFacade4All.GetModel<ModelConfig>();
		if (model.IsInBattleTeam(_data.friendUID))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7512uL);
		}
		else if (model.IsInRoom(_data.friendUID))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7514uL);
		}
		else
		{
			DoFriendAction(applyJoin: true);
		}
	}

	private void DoFriendAction(bool applyJoin)
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (!_modelFriend.TryGetFriendInfo(_data.friendUID, out var info))
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		ModelConfig model2 = ModelFacade4All.GetModel<ModelConfig>();
		GameModeLobby gameModeLobby = tables.TbGameModeLobby.Get(model2.selectGameMode);
		if (gameModeLobby.SoloMatch)
		{
			return;
		}
		switch ((UserOnlineState)info.State)
		{
		case UserOnlineState.Online:
			if (_intivetTimer == 0)
			{
				if (model.IsInBattleTeam() || model.IsInRoom())
				{
					model.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin: false);
				}
				else
				{
					model.TryCreateRoom((E_Battle_Room_Type)gameModeLobby.CombatType, showTips: true, info.BaseSimpleShow.UserId);
				}
				RefreshInviteBtn(isCD: true);
				_intivetTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnJoinTimerCallBack, 15f, 1, 15f);
			}
			break;
		case UserOnlineState.Offline:
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9137uL);
			break;
		case UserOnlineState.Matching:
		case UserOnlineState.InTeam:
			InviteOrJoin(info, applyJoin);
			break;
		case UserOnlineState.InRoom:
			InviteOrJoin(info, applyJoin);
			break;
		case UserOnlineState.InBattle:
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9138uL);
			break;
		}
	}

	private void InviteOrJoin(FriendBaseInfo info, bool applyJoin)
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		ModelConfig model2 = ModelFacade4All.GetModel<ModelConfig>();
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(model2.selectGameMode);
		if (applyJoin)
		{
			if (_joinTimer == 0)
			{
				model.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin);
				RefreshJoinBtn(isJoinCD: true);
				_joinTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnJoinTimerCallBack, 15f, 1, 15f);
			}
		}
		else if (_intivetTimer == 0)
		{
			if (model.IsInBattleTeam() || model.IsInRoom())
			{
				model.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin: false);
			}
			else
			{
				model.TryCreateRoom((E_Battle_Room_Type)gameModeLobby.CombatType, showTips: true, info.BaseSimpleShow.UserId);
			}
			RefreshInviteBtn(isCD: true);
			_intivetTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnInviteTimerCallBack, 15f, 1, 15f);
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
		RefreshInviteBtn(isCD: false);
	}

	private void StopJoinTimer()
	{
		if (_joinTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_joinTimer);
			_joinTimer = 0u;
		}
	}

	private void OnJoinTimerCallBack()
	{
		StopJoinTimer();
		RefreshJoinBtn(isJoinCD: false);
	}

	private void RefreshAddBtn()
	{
		bool flag = _modelFriend.CheckFriendType(_info.BaseSimpleShow.UserId) == EFriendType.ApplyTo;
		UIUtils.SetActive(monoData.btnAdd.gameObject, !flag);
		UIUtils.SetActive(monoData.goAddApplied, flag);
	}

	private void RefreshInviteBtn(bool isCD)
	{
		_isInvite = isCD;
		bool flag = _info.State == 1 || _info.State == 4 || _info.State == 5;
		UIUtils.SetActive(monoData.goInviteNml, !isCD & flag);
		UIUtils.SetActive(monoData.goInviteGrey, isCD || !flag);
		UIUtils.SetActive(monoData.goInviteFinish, flag: false);
		monoData.btnInvite.interactable = !isCD & flag;
	}

	private void RefreshJoinBtn(bool isJoinCD)
	{
		_isJoin = isJoinCD;
		bool flag = _info.State == 4 || _info.State == 5;
		UIUtils.SetActive(monoData.btnJoin.gameObject, flag);
		if (flag)
		{
			UIUtils.SetActive(monoData.goJoinNml, !isJoinCD);
			UIUtils.SetActive(monoData.goJoinGrey, isJoinCD);
			UIUtils.SetActive(monoData.goJoinFinish, flag: false);
			monoData.btnJoin.interactable = !isJoinCD;
		}
	}
}
