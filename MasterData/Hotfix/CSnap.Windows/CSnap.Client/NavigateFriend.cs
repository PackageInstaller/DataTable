using Model;

namespace CSnap.Client;

public class NavigateFriend : NavigateModel
{
	protected override ModelBase _model => ModelFacade4All.GetModel<ModelFriend>();
}
