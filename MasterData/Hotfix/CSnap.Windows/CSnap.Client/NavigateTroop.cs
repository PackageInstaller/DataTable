using Model;

namespace CSnap.Client;

public class NavigateTroop : NavigateModel
{
	protected override ModelBase _model => ModelFacade4All.GetModel<ModelTroop>();
}
