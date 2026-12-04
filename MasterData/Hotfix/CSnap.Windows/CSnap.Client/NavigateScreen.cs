using CSnap.Core;
using Model;
using cfg.client;

namespace CSnap.Client;

public class NavigateScreen : NavigateBase
{
	public override bool DoNavigate(int navId)
	{
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(navId);
		if (navigate != null)
		{
			return DoNavigate(navigate);
		}
		return false;
	}

	public override bool DoNavigate(Navigate tbNavigate)
	{
		if (tbNavigate.SParam1 == "LobbyMainWindowController")
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen(tbNavigate.SParam1);
		Signals.Get<ScreenTopTabChangeSignal>().Dispatch(tbNavigate.SParam1, tbNavigate.IParam1);
		return true;
	}
}
