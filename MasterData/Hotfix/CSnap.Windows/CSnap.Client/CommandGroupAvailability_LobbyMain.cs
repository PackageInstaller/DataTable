using Model;

namespace CSnap.Client;

public class CommandGroupAvailability_LobbyMain : CommandGroupAvailabilityBase
{
	private bool _lobbyActive;

	private bool _updateEnabled;

	public override bool IsAvailable
	{
		get
		{
			if (_lobbyActive)
			{
				return _updateEnabled;
			}
			return false;
		}
	}

	public override void OnAttach(CommandGroup group)
	{
		base.OnAttach(group);
		Signals.Get<BeginCommandUpdateSignal>().AddListener(OnBeginCommandUpdate);
		Signals.Get<ScreenBeginOpenSignal>().AddListener(OnOpenWindowOrPanel);
		Signals.Get<ScreenBeginCloseSignal>().AddListener(OnCloseWindowOrPanel);
	}

	public override void OnDetach()
	{
		base.OnDetach();
		Signals.Get<BeginCommandUpdateSignal>().RemoveListener(OnBeginCommandUpdate);
		Signals.Get<ScreenBeginOpenSignal>().RemoveListener(OnOpenWindowOrPanel);
		Signals.Get<ScreenBeginCloseSignal>().RemoveListener(OnCloseWindowOrPanel);
	}

	public override void OnRefresh()
	{
		base.OnRefresh();
		ModelLobby model = ModelFacade4Lobby.GetModel<ModelLobby>();
		if (model != null)
		{
			_updateEnabled = model.CanUpdateCommand;
		}
		else
		{
			_updateEnabled = false;
		}
	}

	private void OnBeginCommandUpdate(bool openUpdate)
	{
		_updateEnabled = openUpdate;
	}

	private void OnOpenWindowOrPanel(string screenId)
	{
		if (screenId == "LobbyMainWindowController")
		{
			_lobbyActive = true;
		}
	}

	private void OnCloseWindowOrPanel(string screenId)
	{
		if (screenId == "LobbyMainWindowController")
		{
			_lobbyActive = false;
		}
	}
}
