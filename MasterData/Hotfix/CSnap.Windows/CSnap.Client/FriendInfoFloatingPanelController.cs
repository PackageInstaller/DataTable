using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class FriendInfoFloatingPanelController : APanelController
{
	private MonoFriendInfoFloatingPanelController monoData;

	private ModelFriend _modelFriend;

	private ModelRoom _modelRoom;

	private ModelConfig _modelConfig;

	private ModelBattleSeason _modelBattleSeason;

	private uint _data;

	private FriendBaseInfo _curInfo;

	private bool _isInvite;

	private bool _isJoin;

	private List<LobbyUserDecorationInfo> userDecorationInfos = new List<LobbyUserDecorationInfo>();

	private UserHeadItemView _userHeadItemView;

	private ComUserTitleItemView _userTitleItemView;

	private uint _intivetTimer;

	private Transform _itemTransform;

	public RectTransform targetTransform;

	public RectTransform tipsTransform;

	public float marginX = 50f;

	public float horizontalSpacing = 20f;

	protected override void OnOpen()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		_userHeadItemView = monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		_userTitleItemView = monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoFriendInfoFloatingPanelController>();
		}
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelRoom == null)
		{
			_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		}
		if (_modelConfig == null)
		{
			_modelConfig = ModelFacade4All.GetModel<ModelConfig>();
		}
		if (_modelBattleSeason == null)
		{
			_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
		}
		if (Data != null)
		{
			FriendUIData friendUIData = Data as FriendUIData;
			_itemTransform = friendUIData.targetCast;
			if (friendUIData == null)
			{
				return;
			}
			_curInfo = friendUIData.info;
			_isInvite = friendUIData.isInvited;
			_isJoin = friendUIData.isJoined;
		}
		else
		{
			_isInvite = false;
			_isJoin = false;
		}
		if (_curInfo == null)
		{
			return;
		}
		UpdateTooltipPosition();
		_data = _curInfo.BaseSimpleShow.UserId;
		EFriendType eFriendType = _modelFriend.CheckFriendType(_data);
		UIUtils.SetActive(monoData.goBtnGroup.gameObject, flag: false);
		switch (eFriendType)
		{
		case EFriendType.Friend:
			UIUtils.SetActive(monoData.btnAdd.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnChat.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnRemBlack.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnDel.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnBlackList.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnInvite.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnJoin.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnMore.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnReportBlack.gameObject, flag: false);
			RefreshInviteBtn(_isInvite);
			RefreshJoinBtn(_isJoin);
			break;
		case EFriendType.Black:
			UIUtils.SetActive(monoData.btnDel.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnChat.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnBlackList.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnAdd.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnRemBlack.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnReportBlack.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnInvite.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnJoin.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnMore.gameObject, flag: false);
			break;
		default:
			UIUtils.SetActive(monoData.btnDel.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnChat.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnRemBlack.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnReportBlack.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnAdd.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnBlackList.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnInvite.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnJoin.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnMore.gameObject, flag: true);
			break;
		}
		UIUtils.SetActive(monoData.btnReport.gameObject, flag: true);
		RefreshBtnMore();
		_ = PbConfigManager.GetTables().TbGameConst.Get(10000).IntData;
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		_userHeadItemView.Refresh(_curInfo.BaseSimpleShow.Head.HeadId, _curInfo.BaseSimpleShow.Head.FrameId, _curInfo.BaseSimpleShow.Level);
		_userTitleItemView.Refresh(_curInfo.BaseSimpleShow.Head.HonorificId);
		_userTitleItemView.ResetRectTransLeftMid();
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(_curInfo.BaseSimpleShow.Head.ProfileCardId);
		if (decorationConfig != null)
		{
			LobbyUserDecorationInfo item = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationConfig.Id, monoData.transFriendPopCard, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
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
			}
			UIUtils.SetActive(monoData.transFriendPopCard.gameObject, flag: true);
			userDecorationInfos.Add(item);
		}
		else
		{
			UIUtils.SetActive(monoData.transFriendPopCard.gameObject, flag: false);
		}
		monoData.ComUserNameItem.GetComponent<ComUserNameItem>()?.RefreshData(_curInfo.BaseSimpleShow);
		monoData.txtUserUid.text = _data.ToString();
		if (!string.IsNullOrEmpty(_curInfo.BaseSimpleShow.Signature))
		{
			UIUtils.SetActive(monoData.txtSignature.gameObject, flag: true);
			UIUtils.SetActive(monoData.goSignatureEmpty, flag: false);
			monoData.txtSignature.SetText(_curInfo.BaseSimpleShow.Signature);
		}
		else
		{
			UIUtils.SetActive(monoData.txtSignature.gameObject, flag: false);
			UIUtils.SetActive(monoData.goSignatureEmpty, flag: true);
		}
		LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get(_curInfo.BaseSimpleShow.Dan);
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
	}

	protected override void OnClose()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		if (_modelFriend.CheckFriendType(_curInfo.BaseSimpleShow.UserId) == EFriendType.Stranger)
		{
			_modelFriend.RemoveFeiendInfo(_curInfo.BaseSimpleShow.UserId);
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnBtnBackClick()
	{
		CloseUI();
	}

	private void OnBtnCopyuidClick()
	{
		GUIUtility.systemCopyBuffer = _data.ToString();
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7205uL);
		OnBtnBackClick();
	}

	private void OnBtnAddClick()
	{
		if (_data != 0)
		{
			_modelFriend.Req_ApplyFriend(_data);
			OnBtnBackClick();
		}
	}

	private void OnBtnDeleteClick()
	{
		if (_data == 0 || _curInfo == null)
		{
			return;
		}
		string message = string.Format(LocalizationManager.Instance.GetLanguage(374uL), UIUtils.ClientDisplayUserName(_curInfo.BaseSimpleShow.UserName));
		if (!PlayerPrefsManager.IsTodayNoTips("FriendMainWindow_DeleteFriend"))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, LocalizationManager.Instance.GetLanguage(711uL), 4, () =>
			{
				OnBtnBackClick();
				_modelFriend.Req_DelFriend(_data);
			}, null, null, (bool isOn) =>
			{
				if (isOn)
				{
					PlayerPrefsManager.SetTodayNoTips("FriendMainWindow_DeleteFriend");
				}
			});
		}
		else
		{
			OnBtnBackClick();
			_modelFriend.Req_DelFriend(_data);
		}
	}

	private void OnBtnReportClick()
	{
		if (_data != 0)
		{
			ReportPanelParam param = new ReportPanelParam
			{
				userId = _data,
				userName = UIUtils.ClientDisplayUserName(_curInfo.BaseSimpleShow.UserName),
				camp = 0,
				isAi = false,
				sourceId = eReportSource.Other,
				battleId = 0,
				modeId = 0u,
				mapId = 0u
			};
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ReportPanelController", param);
			OnBtnBackClick();
		}
	}

	private void OnBtnBlacklistClick()
	{
		if (_data != 0)
		{
			LocalizationManager.Instance.TryGetLanguage(375uL, out var value);
			value = string.Format(value, UIUtils.ClientDisplayUserName(_curInfo.BaseSimpleShow.UserName));
			LocalizationManager.Instance.TryGetLanguage(711uL, out var value2);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value, value2, 0, () =>
			{
				_modelFriend.Req_BlackFriend(_data);
				OnBtnBackClick();
			});
		}
	}

	private void OnBtnMoreClick()
	{
		if (_data != 0)
		{
			UIUtils.SetActive(monoData.goBtnGroup.gameObject, !monoData.goBtnGroup.gameObject.activeSelf);
			RefreshBtnMore();
		}
	}

	private void RefreshBtnMore()
	{
		int num = ((!monoData.goBtnGroup.gameObject.activeSelf) ? 180 : 0);
		monoData.imgMoreIcon.transform.localEulerAngles = new UnityEngine.Vector3(0f, 0f, num);
	}

	private void OnBtnRemoveClick()
	{
		if (_data == 0)
		{
			return;
		}
		string message = string.Format(LocalizationManager.Instance.GetLanguage(376uL), UIUtils.ClientDisplayUserName(_curInfo.BaseSimpleShow.UserName));
		if (!PlayerPrefsManager.IsTodayNoTips("FriendMainWindow_RemoveBlank"))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, LocalizationManager.Instance.GetLanguage(104uL), 4, () =>
			{
				OnBtnBackClick();
				_modelFriend.Req_DeleteBlackFriend(_data);
			}, null, null, (bool isOn) =>
			{
				if (isOn)
				{
					PlayerPrefsManager.SetTodayNoTips("FriendMainWindow_RemoveBlank");
				}
			});
		}
		else
		{
			OnBtnBackClick();
			_modelFriend.Req_DeleteBlackFriend(_data);
		}
	}

	private void OnBtnChatClick()
	{
		OnBtnBackClick();
		if (_modelFriend.CheckFriendType(_data) == EFriendType.Friend)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ChatPanelController"))
			{
				Signals.Get<ChatSelectFriendSignal>().Dispatch(_curInfo.BaseSimpleShow.UserId);
				return;
			}
			ChatPanelParam chatPanelParam = GenericPool<ChatPanelParam>.Get();
			chatPanelParam.ChatType = CHAT_CHANNEL_TYPE.Friend;
			chatPanelParam.iParam = _curInfo.BaseSimpleShow.UserId;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ChatPanelController", chatPanelParam);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(1251);
		}
	}

	private void OnBtnInviteClick()
	{
		if (!_modelFriend.TryGetFriendInfo(_data, out var info))
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(705);
			return;
		}
		if (_modelRoom.IsInBattleTeam(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7511uL);
		}
		else if (_modelRoom.IsInRoom(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7513uL);
		}
		else
		{
			DoFriendAction(info, applyJoin: false);
		}
		OnBtnBackClick();
	}

	private void OnBtnJoinClick()
	{
		if (!_modelFriend.TryGetFriendInfo(_data, out var info))
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(705);
			return;
		}
		if (_modelRoom.IsInBattleTeam(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7512uL);
		}
		else if (_modelRoom.IsInRoom(_data))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7514uL);
		}
		else
		{
			DoFriendAction(info, applyJoin: true);
		}
		OnBtnBackClick();
	}

	private void OnBtnHomeClick()
	{
		UIUserInfoParamData uIUserInfoParamData = new UIUserInfoParamData();
		uIUserInfoParamData.userBaseSimple = _curInfo.BaseSimpleShow;
		uIUserInfoParamData.tabIndex = 0;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoWindowController", uIUserInfoParamData);
		OnBtnBackClick();
	}

	private void DoFriendAction(FriendBaseInfo friendInfo, bool applyJoin)
	{
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_modelConfig.selectGameMode);
		if (gameModeLobby.SoloMatch)
		{
			return;
		}
		switch ((UserOnlineState)friendInfo.State)
		{
		case UserOnlineState.Online:
			if (_modelRoom.IsInBattleTeam() || _modelRoom.IsInRoom())
			{
				_modelRoom.CS_InviteFriendToTeam(friendInfo.BaseSimpleShow.UserId, applyJoin: false);
			}
			else
			{
				_modelRoom.TryCreateRoom((E_Battle_Room_Type)gameModeLobby.CombatType, showTips: true, friendInfo.BaseSimpleShow.UserId);
			}
			RefreshInviteBtn(_isInvite);
			break;
		case UserOnlineState.Offline:
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9137uL);
			break;
		case UserOnlineState.Matching:
		case UserOnlineState.InTeam:
			InviteOrJoin(friendInfo, applyJoin);
			break;
		case UserOnlineState.InRoom:
			InviteOrJoin(friendInfo, applyJoin);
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
			model.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin);
			RefreshJoinBtn(isJoinCD: true);
			return;
		}
		if (model.IsInBattleTeam() || model.IsInRoom())
		{
			model.CS_InviteFriendToTeam(info.BaseSimpleShow.UserId, applyJoin: false);
		}
		else
		{
			model.TryCreateRoom((E_Battle_Room_Type)gameModeLobby.CombatType, showTips: true, info.BaseSimpleShow.UserId);
		}
		RefreshInviteBtn(isCD: true);
	}

	private void RefreshInviteBtn(bool isCD)
	{
		bool flag = _curInfo.State == 1 || _curInfo.State == 4 || _curInfo.State == 5;
		UIUtils.SetActive(monoData.goInviteIcon, !isCD & flag);
		UIUtils.SetActive(monoData.goInviteFinish, isCD || !flag);
		monoData.btnInvite.interactable = !isCD & flag;
	}

	private void RefreshJoinBtn(bool isJoinCD)
	{
		bool flag = _curInfo.State == 4 || _curInfo.State == 5;
		UIUtils.SetActive(monoData.btnJoin.gameObject, flag);
		if (flag)
		{
			UIUtils.SetActive(monoData.goJoinIcon, !isJoinCD);
			UIUtils.SetActive(monoData.goJoinFinish, isJoinCD);
			monoData.btnJoin.interactable = !isJoinCD;
		}
	}

	private void UpdateTooltipPosition()
	{
		if (_itemTransform == null)
		{
			PositionTipsAtCenter();
			return;
		}
		targetTransform = _itemTransform.GetComponent<RectTransform>();
		tipsTransform = monoData.transMain.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(tipsTransform);
		UnityEngine.Vector3[] array = new UnityEngine.Vector3[4];
		targetTransform.GetWorldCorners(array);
		float x = Trans2ViewPort(array[0]).x;
		float x2 = Trans2ViewPort(array[2]).x;
		float y = Trans2ViewPort(array[0]).y;
		float y2 = Trans2ViewPort(array[1]).y;
		float width = tipsTransform.rect.width;
		float height = tipsTransform.rect.height;
		float pos = 0f;
		CalculateHorizontalPosition(x2, x, width, out pos);
		float pos2 = 0f;
		CalculateVerticalPosition(y2, y, height, out pos2);
		tipsTransform.anchorMin = new Vector2(0f, 0f);
		tipsTransform.anchorMax = new Vector2(0f, 0f);
		tipsTransform.pivot = new Vector2(0f, 1f);
		tipsTransform.anchoredPosition = new Vector2(pos, pos2);
	}

	private bool CalculateHorizontalPosition(float targetRight, float targetLeft, float tipsWidth, out float pos)
	{
		float num = targetRight + horizontalSpacing + tipsWidth;
		RectTransform component = transform.GetComponent<RectTransform>();
		if (num <= component.rect.width - marginX)
		{
			pos = targetRight + horizontalSpacing;
			return true;
		}
		float num2 = targetLeft - horizontalSpacing - tipsWidth;
		if (num2 >= marginX)
		{
			pos = num2;
			return false;
		}
		pos = component.rect.width - marginX - tipsWidth;
		return true;
	}

	private bool CalculateVerticalPosition(float targetTop, float targetBottom, float tipsHeight, out float pos)
	{
		RectTransform component = transform.GetComponent<RectTransform>();
		if (targetTop - tipsHeight >= marginX)
		{
			pos = targetTop;
			return true;
		}
		float num = targetBottom + tipsHeight;
		if (num <= component.rect.height - marginX)
		{
			pos = num;
			return false;
		}
		pos = marginX + tipsHeight;
		return false;
	}

	private void PositionTipsAtCenter()
	{
		RectTransform component = monoData.transMain.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0.5f, 0.5f);
		component.anchorMax = new Vector2(0.5f, 0.5f);
		component.pivot = new Vector2(0.5f, 0.5f);
		component.anchoredPosition = Vector2.zero;
	}

	private Vector2 Trans2ViewPort(UnityEngine.Vector3 oriPos)
	{
		UnityEngine.Vector3 vector = MonoSingleton<UIViewManager>.Instance.GetUICamera().WorldToScreenPoint(oriPos);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(monoData.rectTarget.GetComponent<RectTransform>(), vector, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
		return localPoint;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoFriendInfoFloatingPanelController>();
			UIUtils.SetActive(monoData.goGrade, flag: false);
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBack.onClick.AddListener(OnBtnBackClick);
		monoData.btnDel.onClick.AddListener(OnBtnDeleteClick);
		monoData.btnAdd.onClick.AddListener(OnBtnAddClick);
		monoData.btnReport.onClick.AddListener(OnBtnReportClick);
		monoData.btnBlackList.onClick.AddListener(OnBtnBlacklistClick);
		monoData.btnRemBlack.onClick.AddListener(OnBtnRemoveClick);
		monoData.btnUid.onClick.AddListener(OnBtnCopyuidClick);
		monoData.btnMore.onClick.AddListener(OnBtnMoreClick);
		monoData.btnChat.onClick.AddListener(OnBtnChatClick);
		monoData.btnInvite.onClick.AddListener(OnBtnInviteClick);
		monoData.btnJoin.onClick.AddListener(OnBtnJoinClick);
		monoData.btnHome.onClick.AddListener(OnBtnHomeClick);
		monoData.btnReportBlack.onClick.AddListener(OnBtnReportClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBack.onClick.RemoveListener(OnBtnBackClick);
		monoData.btnDel.onClick.RemoveListener(OnBtnDeleteClick);
		monoData.btnAdd.onClick.RemoveListener(OnBtnAddClick);
		monoData.btnReport.onClick.RemoveListener(OnBtnReportClick);
		monoData.btnBlackList.onClick.RemoveListener(OnBtnBlacklistClick);
		monoData.btnRemBlack.onClick.RemoveListener(OnBtnRemoveClick);
		monoData.btnUid.onClick.RemoveListener(OnBtnCopyuidClick);
		monoData.btnMore.onClick.RemoveListener(OnBtnMoreClick);
		monoData.btnChat.onClick.RemoveListener(OnBtnChatClick);
		monoData.btnInvite.onClick.RemoveListener(OnBtnInviteClick);
		monoData.btnJoin.onClick.RemoveListener(OnBtnJoinClick);
		monoData.btnHome.onClick.RemoveListener(OnBtnHomeClick);
		monoData.btnReportBlack.onClick.AddListener(OnBtnReportClick);
	}
}
