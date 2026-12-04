using Model;
using cfg.client;

namespace CSnap.Client;

public class NavigateActivity : NavigateModel
{
	protected override ModelBase _model => ModelFacade4Lobby.GetModel<ModelActivity>();

	public override bool DoNavigate(Navigate tbNavigate)
	{
		if (_model is ModelActivity)
		{
			return (_model as ModelActivity).CheckNavigateUI(tbNavigate.IParam1, tbNavigate.IParam2);
		}
		return false;
	}

	public override bool DoCustomNavigate(int param1, int param2)
	{
		if (_model is ModelActivity)
		{
			return (_model as ModelActivity).CheckNavigateUI(param1, param2);
		}
		return false;
	}
}
