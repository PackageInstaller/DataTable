using Model;
using cfg.client;

namespace CSnap.Client;

public class NavigateShop : NavigateModel
{
	protected override ModelBase _model => ModelFacade4Lobby.GetModel<ModelShop>();

	public override bool DoNavigate(Navigate tbNavigate)
	{
		if (_model != null)
		{
			return _model.OnCheckNavigateUI(tbNavigate.Id);
		}
		return false;
	}

	public override bool DoCustomNavigate(int param, int param2)
	{
		(_model as ModelShop).ShowStoreWindow(param, param2);
		return true;
	}
}
