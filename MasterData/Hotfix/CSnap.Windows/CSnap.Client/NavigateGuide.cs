using Model;

namespace CSnap.Client;

public class NavigateGuide : NavigateModel
{
	protected override ModelBase _model => ModelFacade4All.GetModel<ModelGuide>();
}
