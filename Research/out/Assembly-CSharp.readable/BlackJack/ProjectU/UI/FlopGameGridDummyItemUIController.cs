using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FlopGameGridDummyItemUIController : UIControllerBase
{
	public TearlessGateGridInfo m_gridInfo;

	public void ShowView(TearlessGateGridInfo p1)
	{
		m_gridInfo = p1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
