using Model;

namespace CSnap.Client;

public class NavigateRoom : NavigateModel
{
	protected override ModelBase _model => ModelFacade4Lobby.GetModel<ModelRoom>();
}
