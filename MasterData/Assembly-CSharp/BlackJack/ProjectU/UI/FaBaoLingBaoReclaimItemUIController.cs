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

	public void Init(FaBaoSlotIconUIController _1)
	{
		m_commonIconCtrl = _1;
		_1.Init();
		_1.RegisterItemClickEvent(OnIconClick);
	}

	public void Refresh(BagItem _1)
	{
		m_bagItem = _1;
		if (m_commonIconCtrl != null)
		{
			if (_1 != null)
			{
				m_commonIconCtrl.ShowItem(_1.m_itemId);
			}
			else
			{
				m_commonIconCtrl.ShowNorState();
			}
		}
	}

	private void OnIconClick(UIControllerBase _1)
	{
		if (m_bagItem != null)
		{
			FaBaoLingBaoTipUITask.StartTask(null, m_bagItem.m_itemId, _1.gameObject);
		}
	}
}
