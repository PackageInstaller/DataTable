using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameMissionDetailRewardUICtrl : UIControllerBase
{
	private CommonItemIconUIController m_itemIconCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null, p3: true, p4: true);
	}

	public void FillInfo(BagItem p1, bool p2 = false)
	{
		m_itemIconCtrl?.SetItemInfo(p1);
		if (p2)
		{
			m_itemIconCtrl?.ShowTakenState();
		}
	}
}
