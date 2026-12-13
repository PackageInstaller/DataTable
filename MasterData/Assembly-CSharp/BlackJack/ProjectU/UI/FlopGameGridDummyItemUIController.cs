using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FlopGameGridDummyItemUIController : UIControllerBase
{
	public TearlessGateGridInfo m_gridInfo;

	public void ShowView(TearlessGateGridInfo _1)
	{
		m_gridInfo = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
