using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoBagItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public void ShowItem()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
			m_scrollItemCtrl.Init(this);
		}
	}
}
