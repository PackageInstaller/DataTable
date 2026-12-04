using Model;

namespace CSnap.Client;

public class NavigateModel : NavigateBase
{
	protected virtual ModelBase _model { get; }

	public override bool DoNavigate(int navId)
	{
		if (_model != null)
		{
			return _model.OnCheckNavigateUI(navId);
		}
		return false;
	}
}
