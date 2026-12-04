using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class MatchReturnLobbyPanelController : APanelController
{
	private MonoMatchReturnLobbyPanelController monoData;

	private ModelPlayer _modelPlayer;

	private ModelRoom _modelRoom;

	private ModelLobby _modelLobby;

	private ModelBanPick _modelBanPick;

	private CGameBattleTeamData _battleTeamData;

	private uint _timerPrepareid;

	protected override void OnOpen()
	{
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_modelLobby = ModelFacade4Lobby.GetModel<ModelLobby>();
		_modelBanPick = ModelFacade4Lobby.GetModel<ModelBanPick>();
		Signals.Get<RefreshMatchReturnLobbySignal>().AddListener(OnShowMatchReturnLobbySignal);
		Signals.Get<UpdateMatchTeamSignal>().AddListener(OnUpdateMatchTeam);
		Signals.Get<CancelMatchSignal>().AddListener(OnCancelMatchSignal);
		Signals.Get<CustomShowScreenSignal>().AddListener(OnCustomShowScreenSignal);
		Signals.Get<AddMatchTeamUserSignal>().AddListener(OnAddMatchTeamUserSignal);
		Signals.Get<RemoveMatchTeamUserSignal>().AddListener(OnRemoveMatchTeamUserSignal);
		Signals.Get<TickTeamMember>().AddListener(OnTickTeamMember);
		Signals.Get<LeaveMatchTeamSignal>().AddListener(OnLeaveMatchTeamSignal);
		Signals.Get<MatchRoomWindowSignal>().AddListener(OnMatchRoomWindowSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<RefreshMatchReturnLobbySignal>().RemoveListener(OnShowMatchReturnLobbySignal);
		Signals.Get<UpdateMatchTeamSignal>().RemoveListener(OnUpdateMatchTeam);
		Signals.Get<CancelMatchSignal>().RemoveListener(OnCancelMatchSignal);
		Signals.Get<CustomShowScreenSignal>().RemoveListener(OnCustomShowScreenSignal);
		Signals.Get<AddMatchTeamUserSignal>().RemoveListener(OnAddMatchTeamUserSignal);
		Signals.Get<RemoveMatchTeamUserSignal>().RemoveListener(OnRemoveMatchTeamUserSignal);
		Signals.Get<TickTeamMember>().RemoveListener(OnTickTeamMember);
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(OnLeaveMatchTeamSignal);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(OnMatchRoomWindowSignal);
		RemovePrepareTimer();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		if (!ShouldShow())
		{
			MonoSingleton<UIViewManager>.Instance.HideScreen("MatchReturnLobbyPanelController");
		}
		else
		{
			OnUpdateMatchTeam();
		}
	}

	private bool ShouldShow()
	{
		if (_modelBanPick.IsInBattleBanPick)
		{
			return false;
		}
		if (_modelRoom.IsInBattleTeam())
		{
			return true;
		}
		return false;
	}

	private void MatchPrepareTime()
	{
		if (_battleTeamData.teamState == E_Battle_Team_State.MatchedBattleWaitingStart && _battleTeamData.startMatchTime > 0)
		{
			monoData.txtTime.SetText(_modelRoom.GetMatchingTimeForamt());
		}
		else
		{
			RemovePrepareTimer();
		}
	}

	private void RemovePrepareTimer()
	{
		if (_timerPrepareid != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerPrepareid);
			_timerPrepareid = 0u;
			monoData.txtTime.SetText("00:00");
		}
	}

	private void RefreshListTeam()
	{
		monoData.listTeam.IdleAll();
		CUserMatchBattleInfo[] allUsers = _modelRoom.GetBattleTeam().allUsers;
		if (allUsers == null)
		{
			return;
		}
		for (int i = 0; i < allUsers.Length; i++)
		{
			LobbyMatchDotItemView component = monoData.listTeam.AddListItem().GetComponent<LobbyMatchDotItemView>();
			if (component != null)
			{
				component.goDot.SetActive(allUsers[i].user_base.userId != 0);
			}
		}
	}

	private void OnUpdateMatchTeam()
	{
		if (_modelRoom.IsInBattleTeam())
		{
			_battleTeamData = _modelRoom.GetSortBattleTeam();
			RemovePrepareTimer();
			switch (_battleTeamData.teamState)
			{
			case E_Battle_Team_State.WaitingMatch:
			case E_Battle_Team_State.BattleMatching:
				monoData.listTeam.gameObject.SetActive(value: true);
				RefreshListTeam();
				monoData.txtTime.gameObject.SetActive(value: false);
				break;
			case E_Battle_Team_State.MatchedBattleWaitingStart:
				monoData.listTeam.gameObject.SetActive(value: false);
				monoData.txtTime.gameObject.SetActive(value: true);
				_timerPrepareid = MonoSingleton<TimerManager>.Instance.AddTimer(MatchPrepareTime, 0f, -1, 1f);
				break;
			case E_Battle_Team_State.MatchedBattleFighting:
				break;
			}
		}
	}

	private void OnCancelMatchSignal()
	{
		RemovePrepareTimer();
	}

	private void OnShowMatchReturnLobbySignal(bool isLobbyOpen)
	{
		if (ShouldShow())
		{
			MonoSingleton<UIViewManager>.Instance.ShowScreen("MatchReturnLobbyPanelController");
			OnUpdateMatchTeam();
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.HideScreen("MatchReturnLobbyPanelController");
		}
	}

	private void OnCustomShowScreenSignal(string screenId, bool bValue)
	{
		if (screenId == "MatchRoomPanelController")
		{
			monoData.btnReturnLobby.gameObject.SetActive(bValue);
			monoData.btnReturnTeam.gameObject.SetActive(!bValue);
		}
	}

	private void OnAddMatchTeamUserSignal()
	{
		RefreshListTeam();
	}

	private void OnRemoveMatchTeamUserSignal(uint userId)
	{
		RefreshListTeam();
	}

	private void OnTickTeamMember(uint userId)
	{
		if (userId == _modelPlayer.UserData.userId)
		{
			MonoSingleton<UIViewManager>.Instance.HideScreen("MatchReturnLobbyPanelController");
		}
		else
		{
			RefreshListTeam();
		}
	}

	private void OnLeaveMatchTeamSignal()
	{
		MonoSingleton<UIViewManager>.Instance.HideScreen("MatchReturnLobbyPanelController");
	}

	private void OnMatchRoomWindowSignal()
	{
		OnShowMatchReturnLobbySignal(isLobbyOpen: true);
	}

	private void OnBtnReturnLobbyClick()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyMainWindowController"))
		{
			MonoSingleton<UIViewManager>.Instance.ReturnToLobbyMain(clearChildPanel: true);
		}
		Signals.Get<CustomShowScreenSignal>().Dispatch("LobbyMainWindowController", arg2: true);
	}

	private void OnButtonReturnTeamClick()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyMainWindowController"))
		{
			MonoSingleton<UIViewManager>.Instance.ReturnToLobbyMain(clearChildPanel: true);
		}
		Signals.Get<CustomShowScreenSignal>().Dispatch("LobbyMainWindowController", arg2: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMatchReturnLobbyPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnReturnLobby.onClick.AddListener(OnBtnReturnLobbyClick);
		monoData.btnReturnTeam.onClick.AddListener(OnButtonReturnTeamClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnReturnLobby.onClick.RemoveListener(OnBtnReturnLobbyClick);
		monoData.btnReturnTeam.onClick.RemoveListener(OnButtonReturnTeamClick);
	}
}
