using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoomUserItemView : AUIItemView
{
	private enum LanguageID
	{
		AITitle = 567,
		StageTitle,
		Stage
	}

	private MonoRoomUserItem monoData;

	private E_Battle_Room_Type _type;

	private bool _isOwner;

	private bool _isSelf;

	private bool _isAi;

	private int _posIndex;

	private E_ROOMUSER_STATE _state;

	private RoomUserData _roomUserData;

	private const string COLOR_SELFNAME = "#b5ff47";

	private const string COLOR_OTHERNAME = "#ffffff";

	private const string COLOR_AINAME = "#d4d4d4";

	private int exchangeStartTime;

	private E_Battle_Room_State _roomState;

	private RoomWindowController _roomWindow;

	private ComUserNameItem _comUserNameItem;

	private bool _disallowEnter;

	protected override void OnInit()
	{
		base.OnInit();
		monoData = GetComponent<MonoRoomUserItem>();
		_comUserNameItem = monoData.goTitleName.GetComponent<ComUserNameItem>();
		monoData.btnMore.onClick.AddListener(OnClickItemBtn);
		monoData.btnReturn.onClick.AddListener(OnClickReturnBtn);
		monoData.btnUserInfo.onClick.AddListener(OnClickUserInfoBtn);
		monoData.btnChange.onClick.AddListener(OnClickChangePosBtn);
		monoData.btnOut.onClick.AddListener(OnClickKickOutBtn);
		monoData.btnAdd.onClick.AddListener(OnClickAddBtn);
		monoData.btnAddAI.onClick.AddListener(OnClickAddAiBtn);
		monoData.btnRemoveAI.onClick.AddListener(OnClickKickOutBtn);
		monoData.btnChangeRole.onClick.AddListener(OnClickChangeRoleBtn);
		Signals.Get<OnGMEPlayerAudioStatusChanged>().AddListener(OnGMEAudioStateChanged);
	}

	public void Init(int pos, E_Battle_Room_State state, bool playAnim)
	{
		_roomWindow = (RoomWindowController)_window;
		_posIndex = pos;
		_roomState = state;
		if (state >= E_Battle_Room_State.Fighting)
		{
			UIUtils.SetActive(monoData.goBtnMenu, flag: false);
			UIUtils.SetActive(monoData.btnMore.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnChangeRole.gameObject, flag: false);
		}
		else
		{
			HideMenuTrans();
		}
		if (playAnim)
		{
			Anim?.Play();
		}
	}

	internal void ResetType(E_Battle_Room_Type type)
	{
		_type = type;
	}

	public void RefreshUser(RoomUserData userData)
	{
		_roomUserData = userData;
		_isSelf = _roomWindow.GetUserId() == _roomUserData.userId;
		_isAi = userData.isAi;
		bool flag = _roomWindow.IsOwner();
		bool flag2 = _type == E_Battle_Room_Type.PvP;
		UIUtils.SetActive(monoData.goBtnMenu.gameObject, flag: false);
		UIUtils.SetActive(monoData.transDrag.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgPVEBg.gameObject, !flag2);
		UIUtils.SetActive(monoData.imgPVPBg.gameObject, flag2);
		if (_roomUserData.Equals(default(RoomUserData)))
		{
			UIUtils.SetActive(monoData.goEmpty, flag: true);
			monoData.txtTitle.SetText(28uL);
			UIUtils.SetActive(monoData.goInfo, flag: false);
			UIUtils.SetActive(monoData.btnMore.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnChangeRole.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnUserInfo.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnOut.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnChange.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnChangeSent.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnAdd.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnAddAI.gameObject, flag2 & flag);
			UIUtils.SetActive(monoData.btnRemoveAI.gameObject, flag: false);
			UIUtils.SetActive(monoData.goVoice, flag: false);
			_state = E_ROOMUSER_STATE.Open;
			return;
		}
		UIUtils.SetActive(monoData.goEmpty, flag: false);
		UIUtils.SetActive(monoData.goInfo, flag: true);
		UIUtils.SetActive(monoData.btnMore.gameObject, !_isSelf && _roomState < E_Battle_Room_State.Fighting);
		UIUtils.SetActive(monoData.btnChangeRole.gameObject, (userData.isOwner || userData.userState != E_User_Room_State.Prepare) && _isSelf && _roomState < E_Battle_Room_State.Fighting);
		UIUtils.SetActive(monoData.btnUserInfo.gameObject, !_isAi);
		bool flag3 = CheckExchangeTime();
		UIUtils.SetActive(monoData.btnChange.gameObject, !_isSelf & flag3);
		UIUtils.SetActive(monoData.btnChangeSent.gameObject, !_isSelf && !flag3);
		UIUtils.SetActive(monoData.btnOut.gameObject, (!_isAi && !_isSelf) & flag);
		UIUtils.SetActive(monoData.btnAdd.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnAddAI.gameObject, (flag2 && _isAi) & flag);
		UIUtils.SetActive(monoData.btnRemoveAI.gameObject, (flag2 && _isAi) & flag);
		UIUtils.SetActive(monoData.txtRoleName.gameObject, flag: true);
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		UIUtils.SetActive(monoData.goVoice, model.GetRoomMemberSpeaking((uint)_roomUserData.userId));
		_isOwner = userData.isOwner;
		UIUtils.SetActive(monoData.imgRoomOwner.gameObject, _isOwner);
		if (_isAi)
		{
			_comUserNameItem.Clear();
		}
		UIUtils.SetActive(monoData.txtAIName.gameObject, _isAi);
		UIUtils.SetActive(monoData.goTitleName, !_isAi);
		int id = userData.userTroop.aryTroopInfo[0].id;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(id);
		monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
		if (userData.userTroop.aryTroopInfo.Length != 0)
		{
			int id2 = userData.userTroop.aryTroopInfo[0].id;
			RoleBaseConfig roleBaseConfig2 = PbConfigManager.GetTables().TbRoleBase.Get(id2);
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig2.AvatarId).SIcon, monoData.imgIcon);
		}
		if (_isAi)
		{
			AITeamConfig aITeamConfig = PbConfigManager.GetTables().TbAITeamConfig.Get(userData.userTroop.aiId);
			int? num = ((userData.userTroop.aiId == 0 || aITeamConfig == null) ? new int?(567) : aITeamConfig.Name);
			LocalizationManager.Instance.TryGetLanguage((ulong)num.Value, out var value);
			monoData.txtAIName.SetText("<color=#d4d4d4>" + value + "</color>");
			UIUtils.SetActive(monoData.imgPrepare.gameObject, flag: true);
			_state = E_ROOMUSER_STATE.AI;
		}
		else
		{
			string arg = (_isSelf ? "#b5ff47" : "#ffffff");
			string userName = $"<color={arg}>{userData.userName}</color>";
			_comUserNameItem.RefreshData(userName, userData.vipIcon);
			LocalizationManager.Instance.TryGetLanguage(568uL, out var _);
			LocalizationManager.Instance.TryGetLanguage(569uL, out var _);
			UIUtils.SetActive(monoData.imgPrepare.gameObject, userData.userState == E_User_Room_State.Prepare && !userData.isOwner);
			_state = ((userData.userState == E_User_Room_State.Prepare) ? E_ROOMUSER_STATE.Prepare : E_ROOMUSER_STATE.Unprepare);
		}
	}

	public void ResetStatus()
	{
		_state = E_ROOMUSER_STATE.Close;
		UIUtils.SetActive(monoData.goEmpty, flag: true);
		monoData.txtTitle.SetText(60uL);
		UIUtils.SetActive(monoData.btnMore.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnChangeRole.gameObject, flag: false);
		UIUtils.SetActive(monoData.goInfo, flag: false);
		UIUtils.SetActive(monoData.imgPVPBg.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgPVEBg.gameObject, flag: false);
		UIUtils.SetActive(monoData.goBtnMenu.gameObject, flag: false);
		UIUtils.SetActive(monoData.transDrag.gameObject, flag: false);
		UIUtils.SetActive(monoData.goVoice, flag: false);
	}

	public void SetFaction()
	{
		E_Battle_Room_Type type = _type;
		if (type != E_Battle_Room_Type.PvE)
		{
			_ = 2;
		}
	}

	protected override void OnClear()
	{
		monoData.btnMore.onClick.RemoveListener(OnClickItemBtn);
		monoData.btnReturn.onClick.RemoveListener(OnClickReturnBtn);
		monoData.btnUserInfo.onClick.RemoveListener(OnClickUserInfoBtn);
		monoData.btnChange.onClick.RemoveListener(OnClickChangePosBtn);
		monoData.btnOut.onClick.RemoveListener(OnClickKickOutBtn);
		monoData.btnAdd.onClick.RemoveListener(OnClickAddBtn);
		monoData.btnAddAI.onClick.RemoveListener(OnClickAddAiBtn);
		monoData.btnRemoveAI.onClick.RemoveListener(OnClickKickOutBtn);
		monoData.btnChangeRole.onClick.RemoveListener(OnClickChangeRoleBtn);
		Signals.Get<OnGMEPlayerAudioStatusChanged>().RemoveListener(OnGMEAudioStateChanged);
	}

	public void ShowMenuTrans()
	{
		UIUtils.SetActive(monoData.goBtnMenu, flag: true);
		UpdateChangeStatus();
		UIUtils.SetActive(monoData.btnMore.gameObject, flag: false);
		if (monoData.goBtnMenu.TryGetComponent<Animation>(out var component))
		{
			component.Play();
		}
		_roomWindow.SelectUserItem(this);
	}

	private void UpdateChangeStatus()
	{
		bool flag = CheckExchangeTime();
		UIUtils.SetActive(monoData.btnChange.gameObject, !_isSelf & flag);
		UIUtils.SetActive(monoData.btnChangeSent.gameObject, !_isSelf && !flag);
	}

	public void HideMenuTrans()
	{
		UIUtils.SetActive(monoData.goBtnMenu, flag: false);
		UIUtils.SetActive(monoData.btnMore.gameObject, flag: true);
		_roomWindow.UnselectUserItem();
	}

	private void OnClickItemBtn()
	{
		ShowMenuTrans();
	}

	private void OnClickReturnBtn()
	{
		HideMenuTrans();
	}

	private void OnClickUserInfoBtn()
	{
		HideMenuTrans();
		UserBaseSimpleShow userBaseSimpleShow = new UserBaseSimpleShow();
		userBaseSimpleShow.UserId = (uint)_roomUserData.userId;
		userBaseSimpleShow.Head = new ProtoObject.UserHead();
		userBaseSimpleShow.Head.HeadId = _roomUserData.head.headId;
		userBaseSimpleShow.Head.FrameId = _roomUserData.head.frameId;
		userBaseSimpleShow.Head.ProfileCardId = _roomUserData.head.cardId;
		userBaseSimpleShow.Head.ChatBubbleId = _roomUserData.head.bubbleId;
		userBaseSimpleShow.Head.HonorificId = _roomUserData.head.honorificId;
		userBaseSimpleShow.Head.NameplateId = _roomUserData.head.nameplateId;
		userBaseSimpleShow.Head.LoadingBorderId = _roomUserData.head.loadingBorderId;
		userBaseSimpleShow.Level = _roomUserData.level;
		userBaseSimpleShow.Dan = _roomUserData.dan;
		userBaseSimpleShow.UserName = _roomUserData.userName;
		if (_roomUserData.vipIcon)
		{
			userBaseSimpleShow.ShowUserParams.Add(2);
		}
		ModelFacade4All.GetModel<ModelFriend>().OpenFriendInfoWindow(userBaseSimpleShow, _comUserNameItem.transform);
	}

	private void OnClickChangePosBtn()
	{
		if (_roomWindow.IsWatcher && _isAi)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110094uL);
			return;
		}
		HideMenuTrans();
		_roomWindow.GetModelRoom().CS_ExchangeRoomPos(_posIndex);
	}

	private void OnClickKickOutBtn()
	{
		HideMenuTrans();
		if (_isAi)
		{
			_roomWindow.GetModelRoom().CS_RemoveAllotRobot(_posIndex);
			return;
		}
		LocalizationManager.Instance.TryGetLanguage(110096uL, out var value);
		LocalizationManager.Instance.TryGetLanguage(110098uL, out var value2);
		LocalizationManager.Instance.TryGetLanguage(110097uL, out var value3);
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(string.Format(value, _roomUserData.userName, value2), "", 1, OnTickRoomMember, null, null, OnDisallowEnter, value3);
	}

	private void OnTickRoomMember()
	{
		_roomWindow.GetModelRoom().CS_TickRoomMember(_roomUserData.userId, _disallowEnter);
	}

	private void OnDisallowEnter(bool value)
	{
		_disallowEnter = value;
	}

	private void OnClickChangeRoleBtn()
	{
		ModelFacade4All.GetModel<ModelRole>().ShowRoleListWindow();
	}

	private void OnClickAddBtn()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("TeamInviteFriendPanelController", _roomWindow.ScreenId);
		HideMenuTrans();
	}

	private void OnClickAddAiBtn()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SelectAiPanelController", new SelectAiParam(_posIndex, _roomUserData.userTroop.aiId), _roomWindow.ScreenId);
		HideMenuTrans();
	}

	private bool CheckExchangeTime()
	{
		int num = PbConfigManager.GetTables().TbGameConst.Get(10036)?.IntData ?? 20;
		long exchangeTime = ModelFacade4Lobby.GetModel<ModelRoom>().GetExchangeTime(_roomUserData.userId);
		return Util.GetServerTimeStampMs() > exchangeTime + num * 1000;
	}

	private void OnGMEAudioStateChanged(bool open, uint playerUid)
	{
		if (playerUid == _roomUserData.userId)
		{
			UIUtils.SetActive(monoData.goVoice, open);
		}
	}
}
