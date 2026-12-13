using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class EnchantingDescUIController : UIControllerBase
{
	private UIItemList<PropertyUICtrl> propCtrlPool = new UIItemList<PropertyUICtrl>();

	private bool m_isShow;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./DescGroup/4DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc4Text;

	[AutoBind("./DescGroup/2DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc2Text;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform propRoot;

	[AutoBind("./PropertyGroup/PropertyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject propertyCtrlProtype;

	[AutoBind("./EnchantingNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public void ShowView(int _1, ConfigDataEnchantmentScrollInfo _1)
	{
		if (!m_isShow)
		{
			m_panelState.SetToUIStateExtra("Show");
		}
		m_isShow = true;
		m_nameText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		m_desc2Text.GetComponent<CommonUIStateController>().SetToUIStateExtra("Active");
		m_desc2Text.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgButton.onClick.AddListener(CloseBtnCb);
		propCtrlPool.Create(propRoot.gameObject, propRoot.transform, propertyCtrlProtype, 5);
		m_desc4Text.SetActiveSafely(_1: false);
	}

	public void Close()
	{
		if (m_isShow)
		{
			CloseBtnCb();
		}
	}

	private void CloseBtnCb()
	{
		m_panelState.SetToUIStateExtra("Close");
		m_isShow = false;
	}
}
