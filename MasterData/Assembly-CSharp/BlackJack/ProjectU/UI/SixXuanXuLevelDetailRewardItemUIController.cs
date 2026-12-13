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

	public void UpdateView(BagItem _1, string _1, bool _1)
	{
		if (_1 == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		m_titleObj.SetActiveSafely(!string.IsNullOrEmpty(_1));
		m_itemIconCtrl.SetItemInfo(_1);
		if (_1)
		{
			m_itemIconCtrl.ShowCompleteState();
		}
		m_titleText.SetTextSafely(_1);
	}
}
