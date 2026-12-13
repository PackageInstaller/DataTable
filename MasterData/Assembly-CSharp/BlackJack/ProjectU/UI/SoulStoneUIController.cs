using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulStoneUIController : CommonItemIconUIController
{
	private SoulItemInfo m_soulStoneInfo;

	[AutoBindWithParent("../", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_slotStateCtrl;

	public SoulItemInfo SoulStoneInfo => m_soulStoneInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemOrSoulStateCtrl.SetToUIStateExtra("Soul");
		m_stateCtrl.SetToUIStateExtra("SoulEquiped", true);
	}

	public void UpdateSoulStoneInfo(SoulItemInfo _1)
	{
		m_soulLevelGroup.SetActiveSafely(_1: true);
		m_soulStoneInfo = _1;
		if (_1 == null)
		{
			m_slotStateCtrl.SetToUIStateExtra("Pattern");
			return;
		}
		m_slotStateCtrl.SetToUIStateExtra("Slot");
		SetItemInfo(_1, BattleHelper._0024xUb(), _1: false);
	}
}
