using System.Collections;
using CSnap.Core;
using Model;
using ProtoCsmsg;
using ProtoObject;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class ServerLaunchInviteAchieveItem : AUILoopCell
{
	private MonoServerLaunchInviteAchieveItem _monoData;

	private ModelFriend _modelFriend;

	private ModelRoom _modelRoom;

	private FriendBaseInfo _curInfo;

	private uint _inviteCharacterUid;

	private uint _intivetTimer;

	private bool _isInvite;

	private uint _joinTimer;

	private bool _isJoin;

	private BinderInfo itemData;

	protected override void OnOpen()
	{
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelRoom == null)
		{
			_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		}
		AddListeners();
	}

	public override void OnReleaseCell()
	{
		RemoveListener();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList != null && dataList.Count > index && dataList.get_Item(index) != null)
		{
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoServerLaunchInviteAchieveItem>();
			}
			itemData = (BinderInfo)dataList.get_Item(index);
			RefreshUI();
			StopInviteTimer();
			StopJoinTimer();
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
	}

	private void DrawFriendState()
	{
	}

	private void AddListeners()
	{
		_monoData.btnChat.onClick.AddListener(OnBtnChatClick);
		_monoData.btnInvite.onClick.AddListener(OnBtnInviteClick);
		_monoData.btnApply.onClick.AddListener(OnBtnJoinClick);
	}

	private void RemoveListener()
	{
		_monoData.btnChat.onClick.RemoveListener(OnBtnChatClick);
		_monoData.btnInvite.onClick.RemoveListener(OnBtnInviteClick);
		_monoData.btnApply.onClick.RemoveListener(OnBtnJoinClick);
	}

	private void OnBtnChatClick()
	{
		if (_modelFriend.CheckFriendType(_inviteCharacterUid) == EFriendType.Friend)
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
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		ModelConfig model2 = ModelFacade4All.GetModel<ModelConfig>();
		if (model.IsInBattleTeam(_curInfo.BaseSimpleShow.UserId))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7511uL);
			return;
		}
		if (model.IsInRoom(_curInfo.BaseSimpleShow.UserId))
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
		if (model.IsInBattleTeam(_curInfo.BaseSimpleShow.UserId))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7512uL);
		}
		else if (model.IsInRoom(_curInfo.BaseSimpleShow.UserId))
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
		if (!_modelFriend.TryGetFriendInfo(_curInfo.BaseSimpleShow.UserId, out var info))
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

	private void RefreshInviteBtn(bool isCD)
	{
		_isInvite = isCD;
		bool flag = _curInfo.State == 1 || _curInfo.State == 4 || _curInfo.State == 5;
		_monoData.btnInvite.interactable = !isCD & flag;
	}

	private void RefreshJoinBtn(bool isJoinCD)
	{
		_isJoin = isJoinCD;
		bool flag = _curInfo.State == 4 || _curInfo.State == 5;
		UIUtils.SetActive(_monoData.btnApply.gameObject, flag);
		if (flag)
		{
			_monoData.btnApply.interactable = !isJoinCD;
		}
	}
}
