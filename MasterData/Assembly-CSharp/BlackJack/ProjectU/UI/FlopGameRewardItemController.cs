using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameRewardItemController : UIControllerBase
{
	public CommonItemIconUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void ShowItem(BagItem p1)
	{
		m_itemCtrl.SetItemInfo(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
	}
}
