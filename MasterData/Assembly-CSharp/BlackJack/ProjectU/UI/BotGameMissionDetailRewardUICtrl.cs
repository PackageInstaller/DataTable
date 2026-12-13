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
		m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null, true, true);
	}

	public void FillInfo(BagItem _1, bool _1 = false)
	{
		m_itemIconCtrl?.SetItemInfo(_1);
		if (_1)
		{
			m_itemIconCtrl?.ShowTakenState();
		}
	}
}
