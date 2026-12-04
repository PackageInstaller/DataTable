using CSnap.Core;
using Model;
using cfg.client;

namespace CSnap.Client;

public class NavigateGameModeLobby : NavigateScreen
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
		DoCustomNavigate(tbNavigate.IParam1, 0);
		return true;
	}

	public override bool DoCustomNavigate(int param1, int param2)
	{
		MonoSingleton<UIViewManager>.Instance.ClearWindowStack();
		ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		bool flag = true;
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyMainWindowController"))
		{
			if (model.IsInRoom())
			{
				flag = false;
			}
			else if (model.IsInBattleTeam() && (!model.IsSingleBattleTeam() || model.GetBattleTeam().teamState >= E_Battle_Team_State.MatchedBattleWaitingStart))
			{
				flag = false;
			}
		}
		if (flag)
		{
			UILobbyGameModeParamData uILobbyGameModeParamData = new UILobbyGameModeParamData();
			uILobbyGameModeParamData.gameMode = param1;
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyGameModePanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LobbyGameModePanelController", uILobbyGameModeParamData, "LobbyMainWindowController");
			}
		}
		return true;
	}
}
