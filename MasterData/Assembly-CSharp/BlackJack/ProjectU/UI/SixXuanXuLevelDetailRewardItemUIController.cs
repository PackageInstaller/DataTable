using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelDetailRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemIconCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy;

	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleObj;

	[AutoBind("./Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy, null);
		m_itemIconCtrl.RegisterDefaultItemClick();
	}

	public void UpdateView(BagItem p1, string p2, bool p3)
	{
		if (p1 == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		m_titleObj.SetActiveSafely(!string.IsNullOrEmpty(p2));
		m_itemIconCtrl.SetItemInfo(p1);
		if (p3)
		{
			m_itemIconCtrl.ShowCompleteState();
		}
		m_titleText.SetTextSafely(p2);
	}
}
