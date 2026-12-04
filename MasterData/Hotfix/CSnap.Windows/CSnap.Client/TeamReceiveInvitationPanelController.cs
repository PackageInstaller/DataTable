using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class TeamReceiveInvitationPanelController : APanelController
{
	private MonoTeamReceiveInvitationPanelController monoData;

	private const float _agreeTime = 15f;

	private ModelFriend _modelData;

	private ModelPlayer _modelPlayer;

	private ModelRoom _modelRoom;

	private CReceiveTeamInvitation _receiveData;

	private uint _timerAgreeId;

	private float DURATION_WAITING_AGREE = 15f;

	private float _deltaTime;

	protected override void OnOpen()
	{
		if (_modelData == null)
		{
			_modelData = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelRoom == null)
		{
			_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		}
		if (_modelPlayer == null)
		{
			_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		}
		Signals.Get<DealReceiveTeamInvitationSignal>().AddListener(On_DealReceiveTeamInvitation);
		Signals.Get<ReceiveTeamInvitationSignal>().AddListener(ReceiveTeamInvitation);
		Refresh();
	}

	protected override void OnClose()
	{
		Signals.Get<DealReceiveTeamInvitationSignal>().RemoveListener(On_DealReceiveTeamInvitation);
		Signals.Get<ReceiveTeamInvitationSignal>().RemoveListener(ReceiveTeamInvitation);
		ClearTimer();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		RefreshInviteData();
		ClearTimer();
		_timerAgreeId = MonoSingleton<TimerManager>.Instance.AddTimer(AgreeCountdown, 0f, -1);
	}

	public void RefreshInviteData()
	{
		_receiveData = _modelRoom.GetCReceiveTeamInvitation();
		Tables tables = PbConfigManager.GetTables();
		DecorationConfig decorationConfig = tables.TbDecoration.Get(_receiveData.userhead.headId);
		if (decorationConfig != null)
		{
			UIUtils.SetImageAsync(decorationConfig.Icon, monoData.imgHead);
		}
		DecorationConfig decorationConfig2 = tables.TbDecoration.Get(_receiveData.userhead.frameId);
		if (decorationConfig2 != null)
		{
			UIUtils.SetImageAsync(decorationConfig2.Icon, monoData.imgHeadFrame);
		}
		monoData.txtUserName.SetText(_receiveData.name);
		ulong num = (ulong)((_receiveData.inviteType == 0) ? 624 : 622);
		monoData.txtDec.SetText(_receiveData.applyJoin ? 29 : num, _receiveData.name);
		if (_receiveData.applyJoin)
		{
			monoData.txtGameMode.SetText(string.Empty);
			return;
		}
		GameModeLobby gameModeLobby = tables.TbGameModeLobby.Get(_receiveData.modeid);
		if (gameModeLobby != null)
		{
			monoData.txtGameMode.SetTBText(gameModeLobby.GameModeName);
		}
	}

	private void AgreeCountdown()
	{
		if (_deltaTime >= DURATION_WAITING_AGREE)
		{
			CloseUI();
			return;
		}
		int num = Mathf.CeilToInt(DURATION_WAITING_AGREE - _deltaTime);
		LocalizationManager.Instance.TryGetLanguage(623uL, out var value);
		monoData.txtCancel.SetText(value, num);
		_deltaTime += Time.deltaTime;
	}

	private void ClearTimer()
	{
		if (_timerAgreeId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerAgreeId);
			_timerAgreeId = 0u;
		}
		_deltaTime = 0f;
	}

	private void OnBtnCancelClick()
	{
		if (_modelRoom.IsInBattleTeam(_receiveData.fromUserid) || _modelRoom.IsInRoom(_receiveData.fromUserid) || _modelRoom.GetBattleTeam().teamState >= E_Battle_Team_State.MatchedBattleWaitingStart || _modelRoom.GetCurRoomData().state == E_Battle_Room_State.Fighting)
		{
			CloseUI();
			return;
		}
		_modelRoom.CS_DealReceiveTeamInvitation(_receiveData.fromUserid, _receiveData.inviteTo, agree: false, _receiveData.inviteType);
		ClearTimer();
		CloseUI();
	}

	private void OnBtnAgreeClick()
	{
		if (_modelRoom.IsInBattleTeam(_receiveData.fromUserid) || _modelRoom.IsInRoom(_receiveData.fromUserid) || _modelRoom.GetBattleTeam().teamState >= E_Battle_Team_State.MatchedBattleWaitingStart || _modelRoom.GetCurRoomData().state == E_Battle_Room_State.Fighting)
		{
			CloseUI();
			return;
		}
		_modelRoom.CS_DealReceiveTeamInvitation(_receiveData.fromUserid, _receiveData.inviteTo, agree: true, _receiveData.inviteType);
		ClearTimer();
		CloseUI();
	}

	private void On_DealReceiveTeamInvitation(int teamType, ulong teamId)
	{
	}

	private void ReceiveTeamInvitation()
	{
		Refresh();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTeamReceiveInvitationPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnAgree.onClick.AddListener(OnBtnAgreeClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnAgree.onClick.RemoveListener(OnBtnAgreeClick);
	}
}
