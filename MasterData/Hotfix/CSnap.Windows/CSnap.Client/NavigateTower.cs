using Model;

namespace CSnap.Client;

public class NavigateTower : NavigateModel
{
	protected override ModelBase _model => ModelFacade4Lobby.GetModel<ModelTower>();
}
