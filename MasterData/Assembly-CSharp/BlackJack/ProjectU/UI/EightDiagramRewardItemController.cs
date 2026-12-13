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

	public void FillInfo(BagItem _1, bool _1, bool _1)
	{
		CommonItemIconUIController commonItemIconUIController = m_itemDummy.transform.GetComponentInChildren<CommonItemIconUIController>();
		if (commonItemIconUIController == null)
		{
			commonItemIconUIController = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, true, false);
		}
		commonItemIconUIController.SetItemInfo(_1, _1.m_count > 0);
		commonItemIconUIController.RegisterDefaultItemClick();
		if (_1)
		{
			m_difficultyState.SetToUIStateExtra("Got");
		}
		else
		{
			m_difficultyState.SetToUIStateExtra(_1 ? "Normal" : "Hard");
		}
	}
}
