using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoReclaimItemUIController : UIControllerBase
{
	public FaBaoSlotIconUIController m_commonIconCtrl;

	private BagItem m_bagItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
		m_commonIconCtrl = null;
	}

	public void Init(FaBaoSlotIconUIController p1)
	{
		m_commonIconCtrl = p1;
		p1.Init();
		p1.RegisterItemClickEvent(OnIconClick);
	}

	public void Refresh(BagItem p1)
	{
		m_bagItem = p1;
		if (m_commonIconCtrl != null)
		{
			if (p1 != null)
			{
				m_commonIconCtrl.ShowItem(p1.m_itemId);
			}
			else
			{
				m_commonIconCtrl.ShowNorState();
			}
		}
	}

	private void OnIconClick(UIControllerBase p1)
	{
		if (m_bagItem != null)
		{
			FaBaoLingBaoTipUITask.StartTask(null, m_bagItem.m_itemId, p1.gameObject);
		}
	}
}
