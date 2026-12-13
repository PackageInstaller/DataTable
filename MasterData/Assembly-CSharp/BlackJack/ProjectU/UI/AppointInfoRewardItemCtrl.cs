using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointInfoRewardItemCtrl : UIControllerBase
{
	public CommonItemIconUIController m_iconCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./DotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_dotImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_text;

	public void SetItemInfo(BagItem _1, bool _1 = true)
	{
		m_iconCtrl.SetItemInfo(_1, _1);
		m_text.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_iconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		m_iconCtrl.RegisterDefaultItemClick();
	}
}
