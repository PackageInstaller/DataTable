using Model;

namespace CSnap.Client;

public class NavigateRole : NavigateModel
{
	protected override ModelBase _model => ModelFacade4All.GetModel<ModelRole>();
}
