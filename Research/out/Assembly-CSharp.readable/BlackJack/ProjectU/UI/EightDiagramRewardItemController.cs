using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EightDiagramRewardItemController : UIControllerBase
{
	[AutoBind("./Difficulty", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyState;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	public void FillInfo(BagItem p1, bool p2, bool p3)
	{
		CommonItemIconUIController commonItemIconUIController = m_itemDummy.transform.GetComponentInChildren<CommonItemIconUIController>();
		if (commonItemIconUIController == null)
		{
			commonItemIconUIController = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, p2: true, p3: false);
		}
		commonItemIconUIController.SetItemInfo(p1, p1.m_count > 0);
		commonItemIconUIController.RegisterDefaultItemClick();
		if (p3)
		{
			m_difficultyState.SetToUIStateExtra("Got");
		}
		else
		{
			m_difficultyState.SetToUIStateExtra(p2 ? "Normal" : "Hard");
		}
	}
}
