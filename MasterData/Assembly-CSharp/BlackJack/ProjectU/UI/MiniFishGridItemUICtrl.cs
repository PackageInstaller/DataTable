using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGridItemUICtrl : UIControllerBase
{
	public int m_index;

	public void ShowView(int p1)
	{
		m_index = p1;
	}
}
